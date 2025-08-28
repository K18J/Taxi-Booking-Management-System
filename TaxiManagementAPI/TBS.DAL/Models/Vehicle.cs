using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TBS.DAL;

[Table("Vehicle")]
public partial class Vehicle
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? VehicleName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? VehicleType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? VehicleNumber { get; set; }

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

    [InverseProperty("Vehicle")]
    public virtual ICollection<Driver> Drivers { get; } = new List<Driver>();
}
