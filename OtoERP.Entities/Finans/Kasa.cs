using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtoERP.Entities.Finans;

[Table("Kasalar")]
public class Kasa
{
    [Key]
    public int KasaID { get; set; }

    [Required, MaxLength(100)]
    public string KasaAdi { get; set; } = "";
}
