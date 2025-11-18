using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtoERP.Entities.Common;

[Table("NumaraSerileri")]
public class NumaraSerisi
{
    [Key]
    public int NumaraSerisiID { get; set; }

    [Required, MaxLength(10)]
    public string SeriKodu { get; set; } = "";

    [Required]
    public int SonNumara { get; set; }
}
