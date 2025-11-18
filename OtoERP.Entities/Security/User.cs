using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtoERP.Entities.Security;

[Table("Users")]
public class User
{
    [Key]
    public int UserID { get; set; }

    [Required, MaxLength(50)]
    public string Username { get; set; } = "";

    [Required]
    public string PasswordHash { get; set; } = "";

    [Required]
    public string FullName { get; set; } = "";

    [Required]
    public bool IsActive { get; set; }

    [Required]
    public int RoleID { get; set; }

    public Role Role { get; set; } = null!;
}
