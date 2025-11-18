using System.ComponentModel.DataAnnotations.Schema;

namespace OtoERP.Entities.Security;

[Table("RolePermissions")]
public class RolePermission
{
    public int PermissionsPermissionID { get; set; }
    public int RolesRoleID { get; set; }

    public Permission Permission { get; set; } = null!;
    public Role Role { get; set; } = null!;
}
