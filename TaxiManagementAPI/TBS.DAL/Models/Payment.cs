using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TBS.DAL;

[Table("Payment")]
public partial class Payment
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? TransactionToken { get; set; }

    public int? PayModeId { get; set; }

    public int? StatusId { get; set; }

    public TimeSpan? TransactionTimeStamp { get; set; }

    public int? Amount { get; set; }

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

    [ForeignKey("PayModeId")]
    [InverseProperty("Payments")]
    public virtual PaymentMode? PayMode { get; set; }

    [InverseProperty("Payment")]
    public virtual ICollection<Ride> Rides { get; } = new List<Ride>();

    [ForeignKey("StatusId")]
    [InverseProperty("Payments")]
    public virtual Status? Status { get; set; }
}
