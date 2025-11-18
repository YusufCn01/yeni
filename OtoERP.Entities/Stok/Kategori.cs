using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtoERP.Entities.Stok;

[Table("Kategoriler")]
public class Kategori
{
    [Key]
    public int KategoriID { get; set; }

    [Required, MaxLength(100)]
    public string KategoriAdi { get; set; } = "";
}
