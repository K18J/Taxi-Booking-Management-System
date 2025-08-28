using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TBS.DAL;

[Table("Status")]
public partial class Status
{
    [Key]
    public int Id { get; set; }

    public int? StatusTypeId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Name { get; set; }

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

    [InverseProperty("Status")]
    public virtual ICollection<Payment> Payments { get; } = new List<Payment>();

    [InverseProperty("Status")]
    public virtual ICollection<Ride> Rides { get; } = new List<Ride>();

    [ForeignKey("StatusTypeId")]
    [InverseProperty("Statuses")]
    public virtual StatusType? StatusType { get; set; }
}
