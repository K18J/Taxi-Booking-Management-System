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
    public class RidePaymentController : ControllerBase
    {
        private readonly IPaymentRideService _rideService;
       
        private readonly ILogger<RidePaymentController> _logger;

        public RidePaymentController(IPaymentRideService rideService, ILogger<RidePaymentController> logger)
        {
            _rideService = rideService;
            _logger = logger;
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


        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<RideResponse>> PayDueAmount()
        {
            try
            {
                _logger.LogInformation("Pay Due Amount Invoked.");
                return await _rideService.PayDueAmount();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<RideResponse>> UpdatePayment(int paymentId, PaymentUpdateRequest request)
        {
            try
            {
                _logger.LogInformation("Update of Update Payment Controller Invoked.");
                return await _rideService.UpdatePayment(paymentId, request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}