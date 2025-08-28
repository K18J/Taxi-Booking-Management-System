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
    public class RideCustomerController : ControllerBase
    {
        private readonly ICustomerRideService _customerRideService;
        private readonly ILogger<RideCustomerController> _logger;

        public RideCustomerController(ICustomerRideService customerRideService, ILogger<RideCustomerController> logger)
        {
            _customerRideService = customerRideService;
            _logger = logger;
        }

        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<RideResponse>> BookRide(RideRequest request)
        {
            try
            {
                _logger.LogInformation("Ride Booking Invoked.");
                return await _customerRideService.BookRide(request);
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
                _logger.LogInformation("List of Ride Details Invoked.");
                var getList = await _customerRideService.RideDetail();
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
        public async Task<ActionResult<RideStatusResponse>> RideStatus()
        {
            try
            {
                _logger.LogInformation("Ride Status Invoked.");
                return await _customerRideService.RideStatus();

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> RideHistory()
        {
            try
            {
                _logger.LogInformation("List of Ride History Invoked.");
                var getList = await _customerRideService.RideHistory();
                return Ok(getList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<RideResponse>> CancelRide(int RideId, CancellationRequest request)
        {
            try
            {
                _logger.LogInformation("Ride Cancellation Invoked.");
                return await _customerRideService.CancelRide(RideId,request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<RideResponse>> RideRatingByUser(int RideId, RideRatingRequest request)
        {
            try
            {
                _logger.LogInformation("Ride Rating By User Invoked.");
                return await _customerRideService.RatingByUser(RideId,request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}