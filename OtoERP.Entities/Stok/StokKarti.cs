using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtoERP.Entities.Stok;

[Table("StokKartlari")]
public class StokKarti
{
    [Key]
    public int StokID { get; set; }

    [Required, MaxLength(50)]
    public string StokKodu { get; set; } = "";

    [Required, MaxLength(250)]
    public string StokAdi { get; set; } = "";

    [Required]
    public string StokAltAdi { get; set; } = "";

    [Required]
    public decimal AlisFiyati { get; set; }

    [Required]
    public decimal SatisFiyati1 { get; set; }

    [Required]
    public string KullanimDurumu { get; set; } = "";

    [Required]
    public byte[] Resim { get; set; } = Array.Empty<byte>();

    public decimal? KDVOrani { get; set; }
    public int? GarantiSuresiAy { get; set; }

    [Required]
    public string OEMKodu { get; set; } = "";

    public int? BirimID { get; set; }
    public int? MarkaID { get; set; }
    public int? StokGrupID { get; set; }
    public int? KategoriID { get; set; }

    [Required]
    public string OzelKod1 { get; set; } = "";

    [Required]
    public string AlisOzelKodu { get; set; } = "";

    [Required]
    public string SatisOzelKodu { get; set; } = "";

    [Required]
    public string RafTerekKodu { get; set; } = "";

    public int? RafOmru { get; set; }
    public string? RafOmruBirimi { get; set; }
    public decimal? KritikStokSeviyesi { get; set; }

    public int? StokKartiStokID { get; set; } // self referans

    // Navs
    public StokKarti? UstStokKarti { get; set; }
    public ICollection<StokKarti> AltStokKartlari { get; set; } = new List<StokKarti>();

    public ICollection<StokBarkod> StokBarkodlari { get; set; } = new List<StokBarkod>();
}
