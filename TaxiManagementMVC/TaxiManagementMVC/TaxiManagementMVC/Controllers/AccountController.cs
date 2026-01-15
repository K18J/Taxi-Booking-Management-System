using Microsoft.AspNetCore.Mvc;
using TaxiManagementMVC.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using TaxiManagementMVC.Services;
using TBS.API;

namespace TaxiManagementMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly ITbsApiClient _apiClient;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            ITbsApiClient apiClient,
            ILogger<AccountController> logger)
        {
            _apiClient = apiClient;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            // Clear any existing session
            HttpContext.Session.Clear();
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var loginRequest = new UserLoginRequest
                {
                    UserName = model.UserName,
                    Password = model.Password
                };

                var loginResponse = await _apiClient.PostAsync<UserLoginResponse>("Login/Validate", loginRequest);

                if (loginResponse != null && loginResponse.ResponseResult == ResponseResultEnum.Success && !string.IsNullOrWhiteSpace(loginResponse.Token))
                {
                    // Decode token to fetch username and role claims
                    var handler = new JwtSecurityTokenHandler();
                    var token = handler.ReadJwtToken(loginResponse.Token);
                    var userNameClaim = token.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
                    var roleClaim = token.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;

                    HttpContext.Session.SetString("Token", loginResponse.Token);
                    HttpContext.Session.SetString("UserName", userNameClaim ?? model.UserName);
                    HttpContext.Session.SetString("Role", roleClaim ?? string.Empty);

                    _logger.LogInformation("User {UserName} logged in successfully", model.UserName);

                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }

                    return RedirectToAction("Index", "Dashboard");
                }

                ModelState.AddModelError("", loginResponse?.ResponseMsg ?? "Invalid username or password");
                _logger.LogWarning("Failed login attempt for user {UserName}", model.UserName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for user {UserName}", model.UserName);
                ModelState.AddModelError("", "An error occurred during login. Please try again.");
            }

            return View(model);
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            _logger.LogInformation("User logged out");
            return RedirectToAction("Login", "Account");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }

}