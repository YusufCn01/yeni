using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtoERP.Entities.Licensing;

[Table("Licenses")]
public class License
{
    [Key]
    public int LicenseID { get; set; }

    [Required, MaxLength(128)]
    public string HWID { get; set; } = "";

    [Required, MaxLength(64)]
    public string LicenseKey { get; set; } = "";

    [Required]
    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? ExpiresAt { get; set; }

    [Required]
    public bool IsActive { get; set; }

    [MaxLength(100)]
    public string? CustomerName { get; set; }
}
