using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtoERP.Entities.Stok;

[Table("Markalar")]
public class Marka
{
    [Key]
    public int MarkaID { get; set; }

    [Required, MaxLength(100)]
    public string MarkaAdi { get; set; } = "";
}
