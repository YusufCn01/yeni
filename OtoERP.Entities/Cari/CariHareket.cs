using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtoERP.Entities.Cari;

[Table("CariHareketleri")]
public class CariHareket
{
    [Key]
    public int CariHareketID { get; set; }

    [Required]
    public int CariID { get; set; }

    [Required]
    public DateTimeOffset Tarih { get; set; }

    [Required]
    public string IslemTipi { get; set; } = "";

    [Required]
    public string Aciklama { get; set; } = "";

    [Required]
    public decimal Borc { get; set; }

    [Required]
    public decimal Alacak { get; set; }

    [Required]
    public int CariKartCariID { get; set; }

    public decimal? GuncelDYP { get; set; }

    public CariKart CariKart { get; set; } = null!;
}
