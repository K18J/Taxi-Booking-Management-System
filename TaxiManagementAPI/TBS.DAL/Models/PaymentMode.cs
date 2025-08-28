using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TBS.DAL;

[Table("PaymentMode")]
public partial class PaymentMode
{
    [Key]
    public int Id { get; set; }

    [Column("PaymentMode")]
    [StringLength(50)]
    [Unicode(false)]
    public string? PaymentMode1 { get; set; }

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

    [InverseProperty("PayMode")]
    public virtual ICollection<Payment> Payments { get; } = new List<Payment>();
}
