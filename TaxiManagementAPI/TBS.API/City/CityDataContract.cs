using System.ComponentModel.DataAnnotations;

namespace TBS.API
{
    public class CityRequest
    {
        [Required(ErrorMessage = "City Name is required.")]
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "City Name cannot contain special and numeric character")]
        public string? CityName { get; set; }

        [Required(ErrorMessage = "State Name is required.")]
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "State Name cannot contain special and numeric character")]
        public string? StateName { get; set; }
    }

    public class CityListResponse : ResponseBase
    {
        public List<string>? Cities { get; set; }
        public CityListResponse(List<string>? cities, string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
            Cities = cities;
            ResponseMsg = responseMsg;
            ResponseResult = responseResult;
        }
        public CityListResponse(string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
        }
    }

    public class CityResponse : ResponseBase
    {
        public CityResponse(string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
        }
    }
}