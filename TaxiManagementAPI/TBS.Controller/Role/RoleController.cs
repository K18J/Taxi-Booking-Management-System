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
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;
        private readonly ILogger<RoleController> _logger;

        public RoleController(IRoleService roleService, ILogger<RoleController> logger)
        {
            _roleService = roleService;
            _logger = logger;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<RoleResponse>> Add(RoleRequest request)
        {
            try
            {
                _logger.LogInformation("Add of Role Controller Invoked.");
                return await _roleService.Add(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Roles()
        {
            try
            {
                _logger.LogInformation("GetAll of Role Controller Invoked.");
                return Ok(await _roleService.Roles());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [HttpDelete]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<RoleResponse>> Delete(int id)
        {
            try
            {
                _logger.LogInformation("Delete of Role Controller Invoked.");
                return await _roleService.Delete(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<RoleResponse>> Update(int id, RoleRequest request)
        {
            try
            {
                _logger.LogInformation("Update of Role Controller Invoked.");
                return await _roleService.Update(id, request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}