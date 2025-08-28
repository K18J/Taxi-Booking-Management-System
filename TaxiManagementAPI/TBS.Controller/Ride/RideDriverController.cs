using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Net;
using TBS.API;
using TBS.Logic;

namespace TBS.Controller
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class RideDriverController : ControllerBase
    {
        private readonly IDriverRideService _rideService;
        private readonly ILogger<RideDriverController> _logger;

        public RideDriverController(IDriverRideService rideService, ILogger<RideDriverController> logger)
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
                _logger.LogInformation("Ride Request of Ride Driver Controller Invoked.");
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
                _logger.LogInformation("Confirm Request of Ride Driver Controller Invoked.");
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
        public async Task<ActionResult<RideResponse>> RideStart()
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
        public async Task<ActionResult<RideResponse>> RideEnd()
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
                _logger.LogInformation("Decline Ride of Ride Driver Controller Invoked.");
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
        public async Task<ActionResult<RideResponse>> ConfirmCashPay(bool confirmPayment)
        {
            try
            {
                _logger.LogInformation("Confirm Cash Pay of Ride Driver Controller Invoked.");
                return await _rideService.ConfirmCashPayment(confirmPayment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }

        }

        [HttpPost]
        [Authorize(Roles = "Driver")]
        public async Task<ActionResult<RideResponse>> RideRatingByDriver(int rideId, RideRatingRequest request)
        {
            try
            {
                _logger.LogInformation("Ride Rating By Driver of Ride Driver Controller Invoked.");
                return await _rideService.RatingByDriver(rideId,request);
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
                _logger.LogInformation("Driver Update Availability Invoked.");
                return await _rideService.DriverUpdateAvailability(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

    }
}