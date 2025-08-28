using System.ComponentModel.DataAnnotations;

namespace TBS.API
{
    public class SettingTypeRequest
    {
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "Setting Type cannot contain special and numeric character")]
        public string? SettingType { get; set; }
    }

    public class SettingRequest
    {
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "Setting Type cannot contain special and numeric character")]
        public string? SettingType { get; set; }

        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "Setting Name cannot contain special and numeric character")]
        public string? Name { get; set; }

        [Range(1, Int32.MaxValue, ErrorMessage = "Factor should be greater than or equal to 1")]
        public int? Factor { get; set; }

        [Range(1, Int32.MaxValue, ErrorMessage = "Charge should be greater than or equal to 1")]
        public int? Charge { get; set; }
    }

    public class SettingTypeListResponse : ResponseBase
    {
        public List<string>? SettingTypes { get; set; }
        public SettingTypeListResponse(List<string>? settingTypes, string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
            SettingTypes = settingTypes;
            ResponseMsg = responseMsg;
            ResponseResult = responseResult;
        }
        public SettingTypeListResponse(string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
        }
    }
    public class SettingListResponse : ResponseBase
    {
        public List<string>? Settings { get; set; }
        public SettingListResponse(List<string>? settings, string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
            Settings = settings;
            ResponseMsg = responseMsg;
            ResponseResult = responseResult;
        }
        public SettingListResponse(string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
        }
    }

    public class SettingResponse : ResponseBase
    {
        public SettingResponse(string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
        }
    }
}