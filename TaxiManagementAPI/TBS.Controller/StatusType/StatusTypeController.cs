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
    public class StatusTypeController : ControllerBase
    {
        private readonly IStatusTypeService _statusTypeService;
        private readonly ILogger<SettingTypeController> _logger;

        public StatusTypeController(IStatusTypeService statusTypeService, ILogger<SettingTypeController> logger)
        {
            _statusTypeService = statusTypeService;
            _logger = logger;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<StatusResponse>> Add(StatusTypeRequest request)
        {
            try
            {
                _logger.LogInformation("Add of Status Types Invoked.");
                return await _statusTypeService.Add(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<StatusResponse>> Update(int id, StatusTypeRequest request)
        {
            try
            {
                _logger.LogInformation("Update of Status Types Invoked.");
                return await _statusTypeService.Update(id, request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpDelete]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<StatusResponse>> Delete(int id)
        {
            try
            {
                _logger.LogInformation("Delete of Status Types Invoked.");
                return await _statusTypeService.Delete(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> StatusTypes()
        {
            try
            {
                
                _logger.LogInformation("GetAll of Status Types Invoked.");
                return Ok(await _statusTypeService.StatusTypes());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}