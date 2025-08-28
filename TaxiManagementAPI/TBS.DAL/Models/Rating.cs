using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TBS.DAL;

[Table("Rating")]
public partial class Rating
{
    [Key]
    public int Id { get; set; }

    public int? RideId { get; set; }

    [Column(TypeName = "decimal(2, 1)")]
    public decimal? UserRating { get; set; }

    [Column(TypeName = "decimal(2, 1)")]
    public decimal? DriverRating { get; set; }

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

    [ForeignKey("RideId")]
    [InverseProperty("Ratings")]
    public virtual Ride? Ride { get; set; }
}
