/*using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Net;
using TBS.API;
using TBS.Logic;

namespace TBS.Controller
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class RideController : ControllerBase
    {
        private readonly IRideService _rideService;
        private readonly ILogger<RideController> _logger;

        public RideController(IRideService rideService, ILogger<RideController> logger)
        {
            _rideService = rideService;
            _logger = logger;
        }

        

        [HttpGet]
        [Authorize(Roles = "Driver")]
        public async Task<IActionResult> RideRequest()
        {
            try
            {
                _logger.LogInformation("GetAll of Area Controller Invoked.");
                var getList = await _rideService.GetRideRequest();
                return Ok(getList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }

        }

        [HttpPost]
        [Authorize(Roles = "Driver")]
        public async Task<ActionResult<RideResponse>> ConfirmRideRequest(int id)
        {
            try
            {
                _logger.LogInformation("Validate Admin Login Invoked.");
                return await _rideService.ConfirmRide(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }

        }

        [HttpPost]
        [Authorize(Roles = "Driver")]
        public async Task<ActionResult<RideResponse>> UpdateRideStatusToInRide()
        {
            try
            {
                _logger.LogInformation("Update Ride Status To InRide Invoked.");
                return Ok(await _rideService.UpdateRideStatusToInRide());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [HttpPost]
        [Authorize(Roles = "Driver")]
        public async Task<ActionResult<RideResponse>> UpdateRideStatusToComplete()
        {
            try
            {
                _logger.LogInformation("Update Ride Status To Complete Invoked.");
                return await _rideService.UpdateRideStatusToComplete();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [HttpPost]
        [Authorize(Roles = "Driver")]
        public async Task<ActionResult<RideResponse>> DeclineRide(int id)
        {
            try
            {
                _logger.LogInformation("Validate Admin Login Invoked.");
                return await _rideService.DeclineRide(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }

        }

        [HttpPost]
        [Authorize(Roles = "Driver")]
        public async Task<ActionResult<RideResponse>> RideRatingByDriver(RideRatingRequest request)
        {
            try
            {
                _logger.LogInformation("Validate Admin Login Invoked.");
                return await _rideService.RatingByDriver(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }

        }


        [HttpPost]
        [Authorize(Roles = "Driver")]
        public async Task<ActionResult<RideResponse>> UpdateLocation(LocationRequest request)
        {
            try
            {
                _logger.LogInformation("Update Location for Driver Invoked.");
                return await _rideService.DriverUpdateLocation(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }

        }

        [HttpPost]
        [Authorize(Roles = "Driver")]
        public async Task<ActionResult<RideResponse>> UpdateAvailability(AvailabilityRequest request)
        {
            try
            {
                _logger.LogInformation("Driver Update Availability.");
                return await _rideService.DriverUpdateAvailability(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<RideResponse>> BookRide(RideRequest request)
        {
            try
            {
                _logger.LogInformation("Ride Booking Invoked.");
                return await _rideService.BookRide(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> RideDetail()
        {
            try
            {
                _logger.LogInformation("GetAll of Ride Details Invoked.");
                var getList = await _rideService.RideDetail();
                return Ok(getList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }

        }

        [HttpGet]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<RideResponse>> RideStatus()
        {
            try
            {
                _logger.LogInformation("Ride Status Invoked.");
                return await _rideService.RideStatus();
                
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }

        }


        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<RideResponse>> CancelRide(CancellationRequest request)
        {
            try
            {
                _logger.LogInformation("Ride Cancellation Invoked.");
                return await _rideService.CancelRide(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<RideResponse>> RidePayment()
        {
            try
            {
                _logger.LogInformation("Ride Payment Invoked.");
                return await _rideService.RidePayment();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<RideResponse>> RideRatingByUser(RideRatingRequest request)
        {
            try
            {
                _logger.LogInformation("Ride Booking Invoked.");
                return await _rideService.RatingByUser(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<RideResponse>> AddWallet(AddMoneyRequest request)
        {
            try
            {
                _logger.LogInformation("Add Money to Wallet Invoked.");
                return await _rideService.AddToWallet(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}
*/