using System.ComponentModel.DataAnnotations;

namespace TBS.API
{
    public class StateRequest
    {
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "State Name cannot contain special and numeric character")]
        public string? StateName { get; set; }
    }

    public class StateListResponse : ResponseBase
    {
        public List<string>? States { get; set; }
        public StateListResponse(List<string>? states, string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
            States = states;
            ResponseMsg = responseMsg;
            ResponseResult = responseResult;
        }
        public StateListResponse(string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
        }
    }

    public class StateResponse : ResponseBase
    {
        public StateResponse(string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
        }
    }
}