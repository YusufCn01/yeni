using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using OtoERP.Entities.Cari;

namespace OtoERP.Entities.Stok;

[Table("StokHareketleri")]
public class StokHareket
{
    [Key]
    public int StokHareketID { get; set; }

    [Required]
    public int StokID { get; set; }

    public int? CariID { get; set; }

    [Required]
    public DateTimeOffset Tarih { get; set; }

    [Required]
    public string IslemTipi { get; set; } = "";

    [Required]
    public string BelgeNo { get; set; } = "";

    [Required]
    public decimal GirenMiktar { get; set; }

    [Required]
    public decimal CikanMiktar { get; set; }

    [Required]
    public decimal BirimFiyat { get; set; }

    [Required]
    public decimal IskontoOrani { get; set; }

    [Required]
    public int CariKartCariID { get; set; }

    [Required]
    public int StokKartiStokID { get; set; }

    public StokKarti StokKarti { get; set; } = null!;
    public CariKart? CariKart { get; set; }
}
