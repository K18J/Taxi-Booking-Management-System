using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TBS.API;
using TBS.DAL;

namespace TBS.Logic
{
    public class LoginService : ILoginService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public LoginService(IUnitOfWork unitOfWork, IConfiguration config, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<UserLoginResponse> GenerateToken(UserLoginRequest request)
        {
            try
            {
                var user = await _unitOfWork.UserDetails.Find(user => user.UserName == request.UserName);
                if (user == null)
                    return new UserLoginResponse("User Not Found", ResponseResultEnum.Warning);

                var isAdmin = await _unitOfWork.Roles.Find(role => role.Name == "Admin" && role.IsDeleted == false);

                if (isAdmin == null)
                    return new UserLoginResponse("Admin Role Does Not Exist", ResponseResultEnum.Warning);

                var isCustomer = await _unitOfWork.Roles.Find(role => role.Name == "Customer" && role.IsDeleted == false);

                if (isCustomer == null)
                    return new UserLoginResponse("Customer Role Does Not Exist", ResponseResultEnum.Warning);

                var isDriver = await _unitOfWork.Roles.Find(role => role.Name == "Driver" && role.IsDeleted == false);

                if (isDriver == null)
                    return new UserLoginResponse("Driver Role Does Not Exist", ResponseResultEnum.Warning);

                string role = "";

                if (user.RoleId == isAdmin.Id)
                    role = "Admin";

                if (user.RoleId == isCustomer.Id)
                    role = "Customer";

                if (user.RoleId == isDriver.Id)
                    role = "Driver";

                var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("JWTSetting:securitykey"));
                var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
                var claims = new[]
                {
                     new Claim(ClaimTypes.NameIdentifier,user.UserName),
                     new Claim(ClaimTypes.Role,role)
                };

                var token = new JwtSecurityToken(_config["Jwt:Issuer"],
                              _config["Jwt:Audiance"],
                              claims,
                              expires: DateTime.Now.AddDays(1),
                              signingCredentials: credentials);

                return new UserLoginResponse(new JwtSecurityTokenHandler().WriteToken(token), "", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new UserLoginResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<UserLoginResponse> Validate(UserLoginRequest login)
        {
            try
            {
                var user = await _unitOfWork.UserDetails
                                 .Find(user => user.UserName == login.UserName && user.Password == login.Password && user.IsDeleted==false);

                if (user == null)
                    return new UserLoginResponse("User Not Found", ResponseResultEnum.Warning);

                var token = await GenerateToken(login);

                return await Task.FromResult(new UserLoginResponse(token.Token, "Successfull Login", ResponseResultEnum.Success));
            }
            catch (Exception ex)
            {
                return new UserLoginResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<UserLoginResponse>RefreshToken()
        {
            try
            {
                var claim = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var currentLogin = await _unitOfWork.UserDetails.Find(admin => admin.UserName == claim);
                var refreshToken = new UserLoginRequest
                {
                    UserName=currentLogin.UserName,
                    Password=currentLogin.Password,
                };

                var reponse = await GenerateToken(refreshToken);
                if(reponse == null)
                    return new UserLoginResponse("Not Authorized", ResponseResultEnum.Success);

                return new UserLoginResponse(reponse.Token, "", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new UserLoginResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }
    }
}