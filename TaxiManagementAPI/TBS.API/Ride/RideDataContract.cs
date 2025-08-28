using System.ComponentModel.DataAnnotations;

namespace TBS.API
{
    public class RideRequest
    {
        [Required(ErrorMessage = "PickUp Street is required.")]
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "PickUp Street cannot contain special and numeric character")]
        public string? PickUpStreet { get; set; }

        [Required(ErrorMessage = "PickUp Area is required.")]
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "PickUp Area cannot contain special and numeric character")]
        public string? PickUpArea { get; set; }

        [Required(ErrorMessage = "PickUp City is required.")]
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "PickUp City cannot contain special and numeric character")]
        public string? PickUpCity { get; set; }

        [Required(ErrorMessage = "PickUp- State is required.")]
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "PickUp State cannot contain special and numeric character")]
        public string? PickUpState { get; set; }

        [Required(ErrorMessage = "Destination Street is required.")]
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "Destination Street cannot contain special and numeric character")]
        public string? DestinationStreet { get; set; }

        [Required(ErrorMessage = "Destination Area is required.")]
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "Destination Area cannot contain special and numeric character")]
        public string? DestinationArea { get; set; }

        [Required(ErrorMessage = "Destination City is required.")]
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "Destination City cannot contain special and numeric character")]
        public string? DestinationCity { get; set; }

        [Required(ErrorMessage = "Destination State is required.")]
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "Destination State cannot contain special and numeric character")]
        public string? DestinationState { get; set; }

        [Required(ErrorMessage = "Ride Payment Mode is required.")]
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "Ride Payment Mode cannot contain special and numeric character")]
        public string? RidePaymentMode { get; set; }

        [Required(ErrorMessage = "Vehicle Type is required.")]
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "Vehicle Type cannot contain special and numeric character")]
        public string? VehicleType { get; set; }
    }

    public class RideRatingRequest
    {
        [Required(ErrorMessage = "Rating is required.")]
        [Range(minimum: 0, maximum: 5)]
        public int? Rating { get; set; }
    }

    public class AddMoneyRequest
    {
        [Range(1, 10000, ErrorMessage = "Value should be in range 1 to 10000")]
        [RegularExpression("([1-9][0-9]*)")]
        public int? Amount { get; set; }
    }

    public class AvailabilityRequest
    {
        [Required(ErrorMessage = "Availability is required.")]
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "Availability cannot contain special and numeric character")]
        public string? Availability { get; set; }
    }

    public class CancellationRequest
    {
        [Required(ErrorMessage = "Reason is required.")]
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "Reason cannot contain special and numeric character")]
        public string? Reason { get; set; }
    }
    public class VehicleRequest
    {
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "Vehicle Type cannot contain special and numeric character")]
        public string? VehicleType { get; set; }
    }

    public class RequestDetail
    {
        public string? Username { get; set; }
        public string? RideToken { get; set; }
        public string? PickUpStreet { get; set; }
        public string? PickUpArea { get; set; }
        public string? PickUpCity { get; set; }
        public string? PickUpState { get; set; }
        public string? DestinationStreet { get; set; }
        public string? DestinationArea { get; set; }
        public string? DestinationCity { get; set; }
        public string? DestinationState { get; set; }
    }

    public class RequestDetailResponse : ResponseBase
    {
        public List<RequestDetail>? RequestDetailsList { get; set; }
        public RequestDetailResponse(List<RequestDetail>? requestDetailsList, string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
            RequestDetailsList = requestDetailsList;
            ResponseMsg = responseMsg;
            ResponseResult = responseResult;
        }
        public RequestDetailResponse(string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
        }
    }

    public class RideDetail
    {
        public TimeSpan? EstimateArrival { get; set; }
        public TimeSpan? EstimateDropUpTime { get; set; }
        public string? PayMode { get; set; }
        public decimal? Amount { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Gender { get; set; }
        public string? PhoneNumber { get; set; }
        public string? VehicleName { get; set; }
        public string? VehicleType { get; set; }
        public string? VehicleNumber { get; set; }
    }

    public class RideDetailResponse : ResponseBase
    {
        public RideDetail? RideDetail { get; set; }

        public RideDetailResponse(RideDetail? rideDetail, string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
            RideDetail = rideDetail;
            ResponseMsg = responseMsg;
            ResponseResult = responseResult;
        }
        public RideDetailResponse(string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
        }
    }

    public class RideStatusResponse : ResponseBase
    {
        public string? RideStatus { get; set; }

        public RideStatusResponse(string? rideStatus, string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
            RideStatus = rideStatus;
            ResponseMsg = responseMsg;
            ResponseResult = responseResult;
        }
        public RideStatusResponse(string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
        }
    }
    public class RideHistory
    {
        public string? PickUpStreet { get; set; }
        public string? PickUpArea { get; set; }
        public string? PickUpCity { get; set; }
        public string? PickUpState { get; set; }
        public string? DestinationStreet { get; set; }
        public string? DestinationArea { get; set; }
        public string? DestinationCity { get; set; }
        public string? DestinationState { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PayMode { get; set; }
        public decimal? Amount { get; set; }
        public int? Rating { get; set; }
    }

    public class RideHistoryResponse:ResponseBase
    {
        public List<RideHistory>? RideHistory { get; set; }

        public RideHistoryResponse(List<RideHistory>? rideHistory, string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
            RideHistory = rideHistory;
            ResponseMsg = responseMsg;
            ResponseResult = responseResult;
        }
        public RideHistoryResponse(string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
        }
    }

    public class RideResponse : ResponseBase
    {
        public RideResponse(string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
        }
    }
}