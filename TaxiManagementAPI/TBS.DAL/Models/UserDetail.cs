using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TBS.DAL;

[Table("UserDetail")]
public partial class UserDetail
{
    [Key]
    public int Id { get; set; }

    public int? RoleId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? UserName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Password { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? FirstName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? LastName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Gender { get; set; }

    [Column("DOB", TypeName = "date")]
    public DateTime? Dob { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? PhoneNumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Email { get; set; }

    public int? Wallet { get; set; }

    public int? DueAmount { get; set; }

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

    [InverseProperty("DriverNavigation")]
    public virtual ICollection<Driver> Drivers { get; } = new List<Driver>();

    [InverseProperty("Driver")]
    public virtual ICollection<Ride> RideDrivers { get; } = new List<Ride>();

    [InverseProperty("User")]
    public virtual ICollection<Ride> RideUsers { get; } = new List<Ride>();

    [ForeignKey("RoleId")]
    [InverseProperty("UserDetails")]
    public virtual Role? Role { get; set; }
}
