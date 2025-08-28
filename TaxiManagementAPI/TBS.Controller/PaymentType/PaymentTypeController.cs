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
    public class PaymentTypeController : ControllerBase
    {
        private readonly IPaymentTypeService _paymentService;
        private readonly ILogger<CityController> _logger;

        public PaymentTypeController(IPaymentTypeService paymentService, ILogger<CityController> logger)
        {
            _paymentService = paymentService;
            _logger = logger;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<PaymentResponse>> Add(PaymentModeRequest request)
        {
            try
            {
                _logger.LogInformation("Add of Payment Type Controller Invoked.");
                return await _paymentService.Add(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PaymentModes()
        {
            try
            {
                _logger.LogInformation("List of Payment Mode Controller Invoked.");
                return Ok(await _paymentService.PaymentModes());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [HttpDelete]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<PaymentResponse>> Delete(int id)
        {
            try
            {
                _logger.LogInformation("Delete of Payment Mode Controller Invoked.");
                return await _paymentService.Delete(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<PaymentResponse>> Update(int id, PaymentModeRequest request)
        {
            try
            {
                _logger.LogInformation("Update of Payment Mode Controller Invoked.");
                return await _paymentService.Update(id, request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}
