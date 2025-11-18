using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtoERP.Entities.Cari;

[Table("CariKartlar")]
public class CariKart
{
    [Key]
    public int CariID { get; set; }

    public int? CariGrupID { get; set; }

    [Required]
    public string CariKodu { get; set; } = "";

    [Required]
    public string Unvan { get; set; } = "";

    [Required]
    public string CariTipi { get; set; } = "";

    public string? VergiDairesi { get; set; }
    public string? VergiNo { get; set; }
    public string? Adres { get; set; }
    public string? Telefon1 { get; set; }
    public string? Email { get; set; }
    public decimal? RiskLimiti { get; set; }

    public ICollection<CariHareket> Hareketler { get; set; } = new List<CariHareket>();
}
