using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtoERP.Entities.Stok;

[Table("StokGruplari")]
public class StokGrup
{
    [Key]
    public int StokGrupID { get; set; }

    [Required, MaxLength(100)]
    public string GrupAdi { get; set; } = "";
}
