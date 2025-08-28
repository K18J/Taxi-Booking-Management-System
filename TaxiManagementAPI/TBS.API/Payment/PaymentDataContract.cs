using System.ComponentModel.DataAnnotations;

namespace TBS.API
{
    public class PaymentModeRequest
    {
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "Payment Mode cannot contain special and numeric character")]
        public string? PaymentModeType { get; set; }
    }

    public class PaymentUpdateRequest
    {
        [Range(1, 10000, ErrorMessage = "Value should be in range of 1 to 10000")]
        public int? Amount { get; set; }
    }

    public class PaymentModeListResponse : ResponseBase
    {
        public List<string>? PaymentModes { get; set; }
        public PaymentModeListResponse(string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
        }
        public PaymentModeListResponse(List<string>? paymentModes, string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
            PaymentModes = paymentModes;
            ResponseMsg = responseMsg;
            ResponseResult = responseResult;
        }
    }

    public class PaymentResponse : ResponseBase
    {
        public PaymentResponse(string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
        }
    }
}