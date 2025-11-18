using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtoERP.Entities.Common;

[Table("Birimler")]
public class Birim
{
    [Key]
    public int BirimID { get; set; }

    [Required, MaxLength(50)]
    public string BirimAdi { get; set; } = "";
}
