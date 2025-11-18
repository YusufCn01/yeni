using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtoERP.Entities.Stok;

[Table("StokBarkodlari")]
public class StokBarkod
{
    [Key]
    public int BarkodID { get; set; }

    [Required, MaxLength(100)]
    public string Barkod { get; set; } = "";

    [Required]
    public string Aciklama { get; set; } = "";

    [Required]
    public int StokID { get; set; }

    public StokKarti StokKarti { get; set; } = null!;
}
