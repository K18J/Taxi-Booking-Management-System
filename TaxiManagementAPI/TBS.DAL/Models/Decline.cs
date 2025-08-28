using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TBS.DAL;

[Table("Decline")]
public partial class Decline
{
    [Key]
    public int Id { get; set; }

    public int? RideId { get; set; }

    public int? DriverId { get; set; }

    [ForeignKey("RideId")]
    [InverseProperty("Declines")]
    public virtual Ride Ride { get; set; } = null!;
}
