using System.ComponentModel.DataAnnotations;

namespace TaxiManagementMVC.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Username is required")]
        [Display(Name = "Username")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Remember me")]
        public bool RememberMe { get; set; }
    }

    // Additional Models for the system
    public class DashboardViewModel
    {
        public string? UserName { get; set; }
        public string? Role { get; set; }
        public int TotalRides { get; set; }
        public int PendingRides { get; set; }
        public int CompletedRides { get; set; }
        public decimal TotalEarnings { get; set; }
    }

    public class UserProfileViewModel
    {
        public int Id { get; set; }
        public string? UserName { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public int? Wallet { get; set; }
        public string? Role { get; set; }
    }
}