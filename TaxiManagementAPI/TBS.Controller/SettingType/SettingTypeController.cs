using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Http.Headers;
using TBS.API;
using TBS.Logic;

namespace TBS.Controller
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class SettingTypeController : ControllerBase
    {
        private readonly ISettingTypeService _settingTypeService;
        private readonly ILogger<SettingTypeController> _logger;

        public SettingTypeController(ISettingTypeService settingTypeService, ILogger<SettingTypeController> logger)
        {
            _settingTypeService = settingTypeService;
            _logger = logger;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<SettingResponse>> Add(SettingTypeRequest request)
        {
            try
            {
                _logger.LogInformation("Add of Setting Types Invoked.");
                return await _settingTypeService.Add(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<SettingResponse>> Update(int id, SettingTypeRequest request)
        {
            try
            {
                _logger.LogInformation("Update of Setting Types Invoked.");
                return await _settingTypeService.Update(id, request);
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
                _logger.LogInformation("Delete of Setting Types Invoked.");
                return await _settingTypeService.Delete(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }

        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SettingTypes()
        {
            try
            {
                _logger.LogInformation("GetAll of Setting Types Invoked.");
                return Ok(await _settingTypeService.SettingTypes());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}