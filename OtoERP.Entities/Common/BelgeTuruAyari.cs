using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtoERP.Entities.Common;

[Table("BelgeTuruAyarlari")]
public class BelgeTuruAyari
{
    [Key]
    public int BelgeTuruAyariID { get; set; }

    [Required, MaxLength(50)]
    public string BelgeTuruKodu { get; set; } = "";

    [Required, MaxLength(100)]
    public string BelgeTuruAdi { get; set; } = "";

    [Required, MaxLength(5)]
    public string OnEk { get; set; } = "";
}
