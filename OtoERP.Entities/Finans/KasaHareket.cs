using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using OtoERP.Entities.Cari;

namespace OtoERP.Entities.Finans;

[Table("KasaHareketleri")]
public class KasaHareket
{
    [Key]
    public int KasaHareketID { get; set; }

    [Required]
    public int KasaID { get; set; }

    [Required]
    public DateTimeOffset Tarih { get; set; }

    [Required, MaxLength(100)]
    public string IslemTipi { get; set; } = "";

    [Required, MaxLength(250)]
    public string Aciklama { get; set; } = "";

    [Required]
    public decimal TutarGiris { get; set; }

    [Required]
    public decimal TutarCikis { get; set; }

    public int? CariID { get; set; }
    public int? CekSenetID { get; set; }
    public int? CariKartCariID { get; set; }

    public Kasa Kasa { get; set; } = null!;
    public CariKart? CariKart { get; set; }
}
