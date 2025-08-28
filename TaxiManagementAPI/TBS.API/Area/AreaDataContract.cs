using System.ComponentModel.DataAnnotations;

namespace TBS.API
{
    public class AreaRequest
    {
        [Required(ErrorMessage = "Area Name is required.")]
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "Area Name cannot contain special and numeric character")]
        public string? AreaName { get; set; }

        [Required(ErrorMessage = "City Name is required.")]
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "City Name cannot contain special and numeric character")]
        public string? CityName { get; set; }
    }

    public class AreaListResponse : ResponseBase
    {
        public List<string>? Areas { get; set; }
        public AreaListResponse(List<string>? areas, string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
            Areas = areas;
            ResponseMsg = responseMsg;
            ResponseResult = responseResult;
        }
        public AreaListResponse(string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
        }
    }

    public class AreaResponse : ResponseBase
    {
        public AreaResponse(string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
        }
    }
}