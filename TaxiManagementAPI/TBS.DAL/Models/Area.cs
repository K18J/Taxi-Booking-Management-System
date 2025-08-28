using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TBS.DAL;

[Table("Area")]
public partial class Area
{
    [Key]
    public int Id { get; set; }

    public int? CityId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Name { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string? Pincode { get; set; }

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

    [ForeignKey("CityId")]
    [InverseProperty("Areas")]
    public virtual City? City { get; set; }

    [InverseProperty("Area")]
    public virtual ICollection<Location> Locations { get; } = new List<Location>();
}
