using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TaxiManagementMVC.Models;
using TaxiManagementMVC.Services;
using TBS.API;

namespace TaxiManagementMVC.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ITbsApiClient _apiClient;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(
            ITbsApiClient apiClient,
            ILogger<DashboardController> logger)
        {
            _apiClient = apiClient;
            _logger = logger;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // Check if user is authenticated
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                context.Result = RedirectToAction("Login", "Account");
                return;
            }
            
            base.OnActionExecuting(context);
        }

        public async Task<IActionResult> Index()
        {
            var userName = HttpContext.Session.GetString("UserName");
            var role = HttpContext.Session.GetString("Role");

            var dashboardModel = new DashboardViewModel
            {
                UserName = userName,
                Role = role
            };

            try
            {
                if (string.Equals(role, "Customer", StringComparison.OrdinalIgnoreCase))
                {
                    var history = await _apiClient.GetAsync<RideHistoryResponse>("RideCustomer/RideHistory");
                    var status = await _apiClient.GetAsync<RideStatusResponse>("RideCustomer/RideStatus");

                    dashboardModel.TotalRides = history?.RideHistory?.Count ?? 0;
                    dashboardModel.CompletedRides = dashboardModel.TotalRides;
                    if (!string.IsNullOrWhiteSpace(status?.RideStatus) && !status.RideStatus.Equals("Complete", StringComparison.OrdinalIgnoreCase))
                    {
                        dashboardModel.PendingRides = 1;
                        dashboardModel.CompletedRides = Math.Max(0, dashboardModel.TotalRides - 1);
                    }
                }
                else if (string.Equals(role, "Driver", StringComparison.OrdinalIgnoreCase))
                {
                    var requests = await _apiClient.GetAsync<RequestDetailResponse>("RideDriver/RideRequest");
                    dashboardModel.PendingRides = requests?.RequestDetailsList?.Count ?? 0;
                    dashboardModel.TotalRides = dashboardModel.PendingRides;
                }
                else if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
                {
                    var users = await _apiClient.GetAsync<UserListReponse>("Admin/UserDetail");
                    dashboardModel.TotalRides = users?.UserDetail?.Count ?? 0;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load dashboard data");
            }

            ViewData["Title"] = $"Welcome, {userName}";
            return View(dashboardModel);
        }

        public async Task<IActionResult> Profile()
        {
            try
            {
                int.TryParse(HttpContext.Session.GetString("UserId"), out var userId);

                var profileModel = new UserProfileViewModel
                {
                    Id = userId,
                    UserName = HttpContext.Session.GetString("UserName"),
                    Role = HttpContext.Session.GetString("Role")
                };

                return View(profileModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading user profile");
                return RedirectToAction("Index");
            }
        }

        public IActionResult Rides() => RedirectToAction("Index", "Rides");
    }
}