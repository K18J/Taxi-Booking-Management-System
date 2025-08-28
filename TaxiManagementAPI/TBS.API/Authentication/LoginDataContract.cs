using System.ComponentModel.DataAnnotations;

namespace TBS.API
{
    public class UserLoginRequest
    {
        [Required(ErrorMessage = "UserName is required.")]
        public string? UserName { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        public string? Password { get; set; }
    }

    public class UserLoginResponse : ResponseBase
    {
        public string? Token { get; set; }

        public UserLoginResponse(string? token, string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
            Token = token;
            ResponseMsg = responseMsg;
            ResponseResult = responseResult;
        }
        public UserLoginResponse(string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
        }
    }
}