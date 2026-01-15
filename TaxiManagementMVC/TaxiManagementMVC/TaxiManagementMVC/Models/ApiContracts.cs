using System.ComponentModel.DataAnnotations;

// Local copy of backend API contracts so the MVC app can compile standalone.
// Namespace kept as TBS.API to minimize code changes.
namespace TBS.API
{
    public enum ResponseResultEnum
    {
        Success,
        Warning,
        Exception,
        ServiceFault
    }

    public class ResponseBase
    {
        public ResponseResultEnum ResponseResult { get; set; }
        public string? ResponseMsg { get; set; }
    }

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
        public string? UserName { get; set; }
        public int? UserId { get; set; }
        public string? Role { get; set; }
    }

    // Ride contracts (subset needed by MVC)
    public class RideRequest
    {
        [Required(ErrorMessage = "PickUp Street is required.")]
        public string? PickUpStreet { get; set; }
        [Required(ErrorMessage = "PickUp Area is required.")]
        public string? PickUpArea { get; set; }
        [Required(ErrorMessage = "PickUp City is required.")]
        public string? PickUpCity { get; set; }
        [Required(ErrorMessage = "PickUp State is required.")]
        public string? PickUpState { get; set; }
        [Required(ErrorMessage = "Destination Street is required.")]
        public string? DestinationStreet { get; set; }
        [Required(ErrorMessage = "Destination Area is required.")]
        public string? DestinationArea { get; set; }
        [Required(ErrorMessage = "Destination City is required.")]
        public string? DestinationCity { get; set; }
        [Required(ErrorMessage = "Destination State is required.")]
        public string? DestinationState { get; set; }
        [Required(ErrorMessage = "Ride Payment Mode is required.")]
        public string? RidePaymentMode { get; set; }
        [Required(ErrorMessage = "Vehicle Type is required.")]
        public string? VehicleType { get; set; }
    }

    public class RideResponse : ResponseBase
    {
    }

    public class RideStatusResponse : ResponseBase
    {
        public string? RideStatus { get; set; }
    }

    public class RideHistory
    {
        public string? PickUpStreet { get; set; }
        public string? PickUpArea { get; set; }
        public string? PickUpCity { get; set; }
        public string? DestinationStreet { get; set; }
        public string? DestinationArea { get; set; }
        public string? DestinationCity { get; set; }
        public string? PayMode { get; set; }
        public decimal? Amount { get; set; }
        public int? Rating { get; set; }
    }

    public class RideHistoryResponse : ResponseBase
    {
        public List<RideHistory>? RideHistory { get; set; }
    }

    public class RequestDetail
    {
        public string? Username { get; set; }
        public string? RideToken { get; set; }
        public string? PickUpStreet { get; set; }
        public string? PickUpArea { get; set; }
        public string? PickUpCity { get; set; }
        public string? DestinationStreet { get; set; }
        public string? DestinationArea { get; set; }
        public string? DestinationCity { get; set; }
    }

    public class RequestDetailResponse : ResponseBase
    {
        public List<RequestDetail>? RequestDetailsList { get; set; }
    }

    public class CancellationRequest
    {
        [Required]
        public string? Reason { get; set; }
    }

    public class AddMoneyRequest
    {
        [Range(1, 10000, ErrorMessage = "Value should be in range 1 to 10000")]
        public int? Amount { get; set; }
    }

    // Admin/user list contracts (minimal for dashboard counts)
    public class UserDetailList
    {
        public string? RoleName { get; set; }
        public string? UserName { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Gender { get; set; }
        public DateTime? Dob { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
    }

    public class UserListReponse : ResponseBase
    {
        public List<UserDetailList>? UserDetail { get; set; }
    }
}

