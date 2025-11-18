using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtoERP.Entities.Finans;

[Table("BankaHesaplari")]
public class BankaHesap
{
    [Key]
    public int BankaHesapID { get; set; }

    [Required, MaxLength(100)]
    public string BankaAdi { get; set; } = "";

    [Required, MaxLength(100)]
    public string SubeAdi { get; set; } = "";

    [Required, MaxLength(50)]
    public string HesapNo { get; set; } = "";

    [Required, MaxLength(34)]
    public string IBAN { get; set; } = "";
}
