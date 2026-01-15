using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TaxiManagementMVC.Models;
using TaxiManagementMVC.Services;
using TBS.API;

namespace TaxiManagementMVC.Controllers
{
    public class RidesController : Controller
    {
        private readonly ITbsApiClient _apiClient;
        private readonly ILogger<RidesController> _logger;

        public RidesController(ITbsApiClient apiClient, ILogger<RidesController> logger)
        {
            _apiClient = apiClient;
            _logger = logger;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrWhiteSpace(token))
            {
                context.Result = RedirectToAction("Login", "Account");
                return;
            }
            base.OnActionExecuting(context);
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var role = HttpContext.Session.GetString("Role") ?? string.Empty;
            var model = new RidesPageViewModel { Role = role };

            try
            {
                if (string.Equals(role, "Customer", StringComparison.OrdinalIgnoreCase))
                {
                    var history = await _apiClient.GetAsync<RideHistoryResponse>("RideCustomer/RideHistory");
                    var status = await _apiClient.GetAsync<RideStatusResponse>("RideCustomer/RideStatus");

                    model.CustomerHistory = history?.RideHistory ?? new List<RideHistory>();
                    model.CurrentStatus = status;
                    model.Message = history?.ResponseMsg;
                }
                else if (string.Equals(role, "Driver", StringComparison.OrdinalIgnoreCase))
                {
                    var requests = await _apiClient.GetAsync<RequestDetailResponse>("RideDriver/RideRequest");
                    model.DriverRequests = requests?.RequestDetailsList ?? new List<RequestDetail>();
                    model.Message = requests?.ResponseMsg;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load ride data");
                TempData["Error"] = "Unable to load rides right now.";
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Book()
        {
            var role = HttpContext.Session.GetString("Role");
            if (!string.Equals(role, "Customer", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Index");
            }

            return View(new RideRequest());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(RideRequest request)
        {
            var role = HttpContext.Session.GetString("Role");
            if (!string.Equals(role, "Customer", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Index");
            }

            if (!ModelState.IsValid)
            {
                return View(request);
            }

            try
            {
                var response = await _apiClient.PostAsync<RideResponse>("RideCustomer/BookRide", request);
                if (response != null && response.ResponseResult == ResponseResultEnum.Success)
                {
                    TempData["Success"] = response.ResponseMsg ?? "Ride booked successfully.";
                    return RedirectToAction("Index");
                }

                ModelState.AddModelError(string.Empty, response?.ResponseMsg ?? "Unable to book ride.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to book ride");
                ModelState.AddModelError(string.Empty, "Unexpected error while booking ride.");
            }

            return View(request);
        }

        [HttpPost]
        public async Task<IActionResult> Confirm(int id)
        {
            await CallDriverAction($"RideDriver/ConfirmRideRequest?id={id}", "Ride accepted.");
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Decline(int id)
        {
            await CallDriverAction($"RideDriver/DeclineRide?id={id}", "Ride declined.");
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> StartRide()
        {
            await CallDriverAction("RideDriver/RideStart", "Ride started.");
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> CompleteRide()
        {
            await CallDriverAction("RideDriver/RideEnd", "Ride completed.");
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(CancelRideViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please provide a valid reason.";
                return RedirectToAction("Index");
            }

            try
            {
                var response = await _apiClient.PostAsync<RideResponse>($"RideCustomer/CancelRide?RideId={model.RideId}", new CancellationRequest { Reason = model.Reason });
                TempData[response?.ResponseResult == ResponseResultEnum.Success ? "Success" : "Error"] =
                    response?.ResponseMsg ?? "Unable to cancel ride.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to cancel ride");
                TempData["Error"] = "Unexpected error while cancelling ride.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddWallet(WalletViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please enter a valid amount.";
                return RedirectToAction("Index");
            }

            try
            {
                var response = await _apiClient.PostAsync<RideResponse>("RidePayment/AddWallet", new AddMoneyRequest { Amount = model.Amount });
                TempData[response?.ResponseResult == ResponseResultEnum.Success ? "Success" : "Error"] =
                    response?.ResponseMsg ?? "Unable to add money right now.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to add wallet amount");
                TempData["Error"] = "Unexpected error while adding money.";
            }

            return RedirectToAction("Index");
        }

        private async Task CallDriverAction(string url, string successMessage)
        {
            try
            {
                var response = await _apiClient.PostAsync<RideResponse>(url);
                if (response?.ResponseResult == ResponseResultEnum.Success)
                {
                    TempData["Success"] = response.ResponseMsg ?? successMessage;
                }
                else
                {
                    TempData["Error"] = response?.ResponseMsg ?? "Request failed.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Driver action failed for {Url}", url);
                TempData["Error"] = "Unexpected error. Please try again.";
            }
        }
    }
}

