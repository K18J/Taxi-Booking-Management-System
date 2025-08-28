using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TBS.API
{
    public class UserDetailRequest
    {
        [Required(ErrorMessage = "Username is required.")]
        [RegularExpression(@"^(?=.*[a-zA-Z])(?=.*\d)[a-zA-Z\d]{6}$",
        ErrorMessage = "Username must be of 6 characters long and contain at least one letter and one digit.")]
        public string? UserName { get; set; }
        
        [Required(ErrorMessage = "Password is required.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8}$",
        ErrorMessage = "Password must be of 8 characters long and contain at least one lowercase letter, one uppercase letter, one digit, and one special character.")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "FirstName is required.")]
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "FirstName cannot contain special and numeric character")]
        public string? FirstName { get; set; }

        [Required(ErrorMessage = "LastName is required.")]
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "LastName cannot contain special and numeric character")]
        public string? LastName { get; set; }

        [Required(ErrorMessage = "Username is required.")]
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "Gender cannot contain special and numeric character")]
        public string? Gender { get; set; }

        [Column("DOB", TypeName = "date")]
        [DataType(DataType.Date, ErrorMessage = "Incorrect Date Format")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? Dob { get; set; }

        [Required(ErrorMessage = "PhoneNumber is required.")]
        [RegularExpression("^([0-9]{10})$", ErrorMessage = "Invalid Mobile Number")]
        [StringLength(10)]
        public string? PhoneNumber { get; set; }

        [RegularExpression(@"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$", ErrorMessage = "Invalid Email id")]
        public string? Email { get; set; }

        [Range(0, 10000, ErrorMessage = "Value should be in range of 1 to 10000")]
        public int? Wallet { get; set; }
    }

    public class DriverDetailRequest
    {
        [Required(ErrorMessage = "Username is required.")]
        [RegularExpression(@"^(?=.*[a-zA-Z])(?=.*\d)[a-zA-Z\d]{6,}$",
        ErrorMessage = "Username must be at least 6 characters long and contain at least one letter and one digit.")]
        public string? UserName { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$",
        ErrorMessage = "Password must be at least 8 characters long and contain at least one lowercase letter, one uppercase letter, one digit, and one special character.")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "FirstName is required.")]
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "FirstName cannot contain special and numeric character")]
        public string? FirstName { get; set; }

        [Required(ErrorMessage = "FirstName is required.")]
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "LastName cannot contain special and numeric character")]
        public string? LastName { get; set; }

        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "Gender cannot contain special and numeric character")]
        public string? Gender { get; set; }

        [Column("DOB", TypeName = "date")]
        [DataType(DataType.Date, ErrorMessage = "Incorrect Date Format")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? Dob { get; set; }

        [Required(ErrorMessage = "PhoneNumber is required.")]
        [RegularExpression("^([0-9]{10})$", ErrorMessage = "Invalid Mobile Number")]
        [StringLength(10)]
        public string? PhoneNumber { get; set; }

        [RegularExpression(@"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$", ErrorMessage = "Invalid Email id")]
        public string? Email { get; set; }

        [Range(0, 10000, ErrorMessage = "Value should be in range of 1 to 10000")]
        public int? Wallet { get; set; }

        [Required(ErrorMessage = "VehicleName is required.")]
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "Vehicle Name cannot contain special and numeric character")]
        public string? VehicleName { get; set; }

        [Required(ErrorMessage = "VehicleType is required.")]
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "Vehicle Type cannot contain special and numeric character")]
        public string? VehicleType { get; set; }

        [Required(ErrorMessage = "VehicleNumber is required.")]
        public string? VehicleNumber { get; set; }
        public string? LicenseNumber { get; set; }
        public string? Street { get; set; }

        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "Area Name cannot contain special and numeric character")]
        public string? Area { get; set; }

        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "City Name cannot contain special and numeric character")]
        public string? City { get; set; }

        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "State Name cannot contain special and numeric character")]
        public string? State { get; set; }

        [Range(minimum: 0, maximum: 1)]
        public bool? IsAvailable { get; set; }
    }

    public class UserDetailList
    {
        public string? RoleName { get; set; }
        public string? UserName { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Gender { get; set; }

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? Dob { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
    }

    public class UserListReponse : ResponseBase
    {
        public List<UserDetailList>? UserDetail { get; set; }
        public UserListReponse(List<UserDetailList>? userDetail, string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
            UserDetail = userDetail;
            ResponseMsg = responseMsg;
            ResponseResult = responseResult;
        }
        public UserListReponse(string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
        }
    }

    public class UserDetailResponse : ResponseBase
    {
        public UserDetailResponse(string responseMsg, ResponseResultEnum responseResult) : base(responseMsg, responseResult)
        {
        }
    }
}