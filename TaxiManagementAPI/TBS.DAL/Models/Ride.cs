using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TBS.DAL;

[Table("Ride")]
public partial class Ride
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? RideToken { get; set; }

    public int? PaymentId { get; set; }

    public int? UserId { get; set; }

    public int? DriverId { get; set; }

    public int? StatusId { get; set; }

    public int? PickUpId { get; set; }

    public int? DestinationId { get; set; }

    public TimeSpan? PickUpTimeStamp { get; set; }

    public TimeSpan? DropUpTimeStamp { get; set; }

    public TimeSpan? Duration { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CreatedBy { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ModifyBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedOn { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ModifyOn { get; set; }

    public bool IsDeleted { get; set; }

    [InverseProperty("Ride")]
    public virtual ICollection<Decline> Declines { get; } = new List<Decline>();

    [ForeignKey("DestinationId")]
    [InverseProperty("RideDestinations")]
    public virtual Location? Destination { get; set; }

    [ForeignKey("DriverId")]
    [InverseProperty("RideDrivers")]
    public virtual UserDetail? Driver { get; set; }

    [ForeignKey("PaymentId")]
    [InverseProperty("Rides")]
    public virtual Payment? Payment { get; set; }

    [ForeignKey("PickUpId")]
    [InverseProperty("RidePickUps")]
    public virtual Location? PickUp { get; set; }

    [InverseProperty("Ride")]
    public virtual ICollection<Rating> Ratings { get; } = new List<Rating>();

    [ForeignKey("StatusId")]
    [InverseProperty("Rides")]
    public virtual Status? Status { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("RideUsers")]
    public virtual UserDetail? User { get; set; }
}
