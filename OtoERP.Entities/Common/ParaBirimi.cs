using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtoERP.Entities.Common;

[Table("ParaBirimleri")]
public class ParaBirimi
{
    [Key]
    public int ParaBirimiID { get; set; }

    [Required, MaxLength(3)]
    public string KurKodu { get; set; } = "";

    [Required, MaxLength(50)]
    public string Aciklama { get; set; } = "";

    [Required, MaxLength(5)]
    public string Sembol { get; set; } = "";
}
