using System.ComponentModel.DataAnnotations;

namespace TBS.API
{
    public class StatusTypeRequest
    {
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "Status Type cannot contain special and numeric character")]
        public string? StatusType { get; set; }
    }

    public class StatusRequest
    {
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "Status Type cannot contain special and numeric character")]
        public string? StatusType { get; set; }

        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "Status Name cannot contain special and numeric character")]
        public string? Name { get; set; }
    }

    public class StatusTypeListResponse : ResponseBase
    {
        public List<string>? StatusTypes { get; set; }
        public StatusTypeListResponse(List<string>? statusTypes, string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
            StatusTypes = statusTypes;
            ResponseMsg = responseMsg;
            ResponseResult = responseResult;
        }
        public StatusTypeListResponse(string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
        }
    }
    public class StatusListResponse : ResponseBase
    {
        public List<string>? Statuses { get; set; }
        public StatusListResponse(List<string>? statuses, string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
            Statuses = statuses;
            ResponseMsg = responseMsg;
            ResponseResult = responseResult;
        }
        public StatusListResponse(string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
        }
    }

    public class StatusResponse : ResponseBase
    {
        public StatusResponse(string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
        }
    }
}