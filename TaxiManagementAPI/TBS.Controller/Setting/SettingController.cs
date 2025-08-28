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
    public class SettingController : ControllerBase
    {
        private readonly ISettingService _settingService;
        private readonly ILogger<SettingController> _logger;

        public SettingController(ISettingService settingService, ILogger<SettingController> logger)
        {
            _settingService = settingService;
            _logger = logger;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<SettingResponse>> Add(SettingRequest request)
        {
            try
            {
                _logger.LogInformation("Add of Setting Invoked.");
                return await _settingService.Add(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<SettingResponse>> Update(int id, SettingRequest request)
        {
            try
            {
                _logger.LogInformation("Update of Setting Invoked.");
                return await _settingService.Update(id, request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }

        }

        [HttpDelete]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<SettingResponse>> Delete(int id)
        {
            try
            {
                _logger.LogInformation("Delete of Setting Invoked.");
                return await _settingService.Delete(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }

        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Settings()
        {
            try
            {
                _logger.LogInformation("GetAll of Setting Invoked.");
                return Ok(await _settingService.Settings());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}