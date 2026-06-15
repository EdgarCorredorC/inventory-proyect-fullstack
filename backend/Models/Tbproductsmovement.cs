using System;
using System.Collections.Generic;

namespace InventoryAPI.Models;

public partial class Tbproductsmovement
{
    public int Idproductsmovements { get; set; }

    public int Productid { get; set; }

    public int Movementstypeid { get; set; }

    public int Quantity { get; set; }

    public DateTime? Movementdate { get; set; }

    public virtual Tbmovementstype Movementstype { get; set; } = null!;

    public virtual Tbproduct Product { get; set; } = null!;
}
