using System.ComponentModel.DataAnnotations;
using TBS.API;

namespace TaxiManagementMVC.Models
{
    public class RidesPageViewModel
    {
        public string? Role { get; set; }
        public List<RequestDetail> DriverRequests { get; set; } = new();
        public List<RideHistory> CustomerHistory { get; set; } = new();
        public RideStatusResponse? CurrentStatus { get; set; }
        public string? Message { get; set; }
    }

    public class CancelRideViewModel
    {
        [Required]
        public int RideId { get; set; }

        [Required(ErrorMessage = "Please provide a reason to cancel.")]
        [Display(Name = "Reason")]
        public string? Reason { get; set; }
    }

    public class WalletViewModel
    {
        [Required]
        [Range(1, 10000, ErrorMessage = "Amount should be between 1 and 10000.")]
        public int Amount { get; set; }
    }
}

