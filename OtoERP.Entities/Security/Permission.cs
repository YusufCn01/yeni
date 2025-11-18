using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtoERP.Entities.Security;

[Table("Permissions")]
public class Permission
{
    [Key]
    public int PermissionID { get; set; }

    [Required, MaxLength(100)]
    public string PermissionKey { get; set; } = "";

    [Required, MaxLength(250)]
    public string Description { get; set; } = "";

    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
