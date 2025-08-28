using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Net;
using TBS.API;
using TBS.Logic;

namespace TBS.Controller
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class LoginController : ControllerBase
    {
        private readonly ILoginService _loginService;
        private readonly ILogger<LoginController> _logger;

        public LoginController(ILoginService loginService, ILogger<LoginController> logger)
        {
            _logger = logger;
            _loginService = loginService;
        }

        [HttpPost]
        public async Task<ActionResult<UserLoginResponse>> Validate(UserLoginRequest login)
        {
            try
            {
                _logger.LogInformation("Validate Admin Login Invoked.");
                var response = await _loginService.Validate(login);
                HttpContext.Session.SetString("Token", response.Token);
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        public async Task<ActionResult<UserLoginResponse>> RefreshToken()
        {
            try
            {
                _logger.LogInformation("Refresh Token Invoked.");
                var response = await _loginService.RefreshToken();
                HttpContext.Session.SetString("Token", response.Token);
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}