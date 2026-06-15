using System;
using System.Collections.Generic;

namespace InventoryAPI.Models;

public partial class Tbmovementstype
{
    public int Idmovementstype { get; set; }

    public string Movementtype { get; set; } = null!;

    public virtual ICollection<Tbproductsmovement> Tbproductsmovements { get; set; } = new List<Tbproductsmovement>();
}
