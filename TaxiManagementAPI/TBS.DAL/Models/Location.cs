using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TBS.DAL;

[Table("Location")]
public partial class Location
{
    [Key]
    public int Id { get; set; }

    [Unicode(false)]
    public string? Street { get; set; }

    public int? AreaId { get; set; }

    [Column(TypeName = "decimal(9, 6)")]
    public decimal Longitude { get; set; }

    [Column(TypeName = "decimal(8, 6)")]
    public decimal Latitude { get; set; }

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

    [ForeignKey("AreaId")]
    [InverseProperty("Locations")]
    public virtual Area? Area { get; set; }

    [InverseProperty("CurrentLocation")]
    public virtual ICollection<Driver> Drivers { get; } = new List<Driver>();

    [InverseProperty("Destination")]
    public virtual ICollection<Ride> RideDestinations { get; } = new List<Ride>();

    [InverseProperty("PickUp")]
    public virtual ICollection<Ride> RidePickUps { get; } = new List<Ride>();
}
