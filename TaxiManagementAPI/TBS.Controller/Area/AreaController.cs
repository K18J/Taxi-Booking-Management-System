using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Net;
using TBS.API;
using TBS.Logic;

namespace TBS.Controller.Area
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class AreaController : ControllerBase
    {
        private readonly IAreaService _areaService;
        private readonly ILogger<AreaController> _logger;

        public AreaController(IAreaService areaService, ILogger<AreaController> logger)
        {
            _areaService = areaService;
            _logger = logger;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<AreaResponse>> Add(AreaRequest request)
        {
            try
            {
                _logger.LogInformation("Add of Area Controller Invoked.");
                return await _areaService.Add(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Areas()
        {
            try
            {
                _logger.LogInformation("List of Area Controller Invoked.");
                return Ok(await _areaService.Areas());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpDelete]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<AreaResponse>> Delete(int id)
        {
            try
            {
                _logger.LogInformation("Delete of Area Controller Invoked.");
                return await _areaService.Delete(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<AreaResponse>> Update(int id, AreaRequest request)
        {
            try
            {
                _logger.LogInformation("Update of Area Controller Invoked.");
                return await _areaService.Update(id, request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}