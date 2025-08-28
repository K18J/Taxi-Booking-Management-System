using System.ComponentModel.DataAnnotations;

namespace TBS.API
{
    public class RoleRequest
    {
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "Role Name cannot contain special and numeric character")]
        public string? RoleName { get; set; }
    }

    public class RoleListResponse : ResponseBase
    {
        public List<string>? Roles { get; set; }

        public RoleListResponse(string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
        }
        public RoleListResponse(List<string>? roles, string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
            Roles = roles;
            ResponseMsg = responseMsg;
            ResponseResult = responseResult;
        }
    }

    public class RoleResponse : ResponseBase
    {
        public RoleResponse(string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
        }
    }
}