using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryAPI.Models;

[Table("tbrol")]
public class Tbrol
{
    [Key]
    [Column("idrol")]
    public int Idrol { get; set; }

    [Required]
    [Column("rolname")]
    [StringLength(30)]
    public string Rolname { get; set; } = null!;
}
