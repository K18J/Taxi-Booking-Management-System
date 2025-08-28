using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TBS.DAL;

[Table("Setting")]
public partial class Setting
{
    [Key]
    public int Id { get; set; }

    public int? SettingTypeId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Name { get; set; }

    public int? Factor { get; set; }

    [Column(TypeName = "decimal(19, 4)")]
    public decimal? Charge { get; set; }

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

    [ForeignKey("SettingTypeId")]
    [InverseProperty("Settings")]
    public virtual SettingType? SettingType { get; set; }
}
