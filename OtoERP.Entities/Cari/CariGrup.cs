using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtoERP.Entities.Cari;

[Table("CariGruplari")]
public class CariGrup
{
    [Key]
    public int CariGrupID { get; set; }

    [Required, MaxLength(100)]
    public string GrupAdi { get; set; } = "";

    [Required]
    public decimal IskontoOrani { get; set; }
}
