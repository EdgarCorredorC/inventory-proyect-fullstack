using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryAPI.Models;

[Table("tbusers")]
public class Tbuser
{
    [Key]
    [Column("iduser")]
    public int Iduser { get; set; }

    [Required]
    [Column("username")]
    [StringLength(50)]
    public string Username { get; set; } = null!;

    [Required]
    [Column("passwordhash")]
    public string Passwordhash { get; set; } = null!;

    [Required]
    [Column("roleid")]
    public int RoleId { get; set; }

    [Required]
    [Column("isactive")]
    public bool Isactive { get; set; } = true;

    [ForeignKey("RoleId")]
    public virtual Tbrol Rol { get; set; } = null!;
}
