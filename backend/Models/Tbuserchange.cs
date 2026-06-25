namespace InventoryApi.Models;

public class Tbuserchange
{
    public int Idchange { get; set; }
    public int Changeduserid { get; set; }
    public int Adminuserid { get; set; }
    public int Previousroleid { get; set; }
    public int Newroleid { get; set; }
    public DateTime Changedate { get; set; }
}
