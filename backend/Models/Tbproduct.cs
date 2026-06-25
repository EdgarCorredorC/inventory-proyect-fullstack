using System;
using System.Collections.Generic;

namespace InventoryAPI.Models;

public partial class Tbproduct
{
    public int Idproduct { get; set; }

    public string Nameproduct { get; set; } = null!;

    public int Stockproduct { get; set; }

    public bool Isactive { get; set; }

    public int Lastmodifieduserid { get; set; }

    public virtual ICollection<Tbproductsmovement> Tbproductsmovements { get; set; } = new List<Tbproductsmovement>();
}
