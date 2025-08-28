using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TBS.DAL;

[Table("Driver")]
public partial class Driver
{
    [Key]
    public int Id { get; set; }

    public int? DriverId { get; set; }

    public int? VehicleId { get; set; }

    public int? CurrentLocationId { get; set; }

    [Unicode(false)]
    public string? LicenseNumber { get; set; }

    public bool? IsAvailable { get; set; }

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

    [ForeignKey("CurrentLocationId")]
    [InverseProperty("Drivers")]
    public virtual Location? CurrentLocation { get; set; }

    [ForeignKey("DriverId")]
    [InverseProperty("Drivers")]
    public virtual UserDetail? DriverNavigation { get; set; }

    [ForeignKey("VehicleId")]
    [InverseProperty("Drivers")]
    public virtual Vehicle? Vehicle { get; set; }
}
