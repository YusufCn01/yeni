using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtoERP.Entities.Finans;

[Table("Depolar")]
public class Depo
{
    [Key]
    public int DepoID { get; set; }

    [Required]
    public string DepoAdi { get; set; } = "";
}
