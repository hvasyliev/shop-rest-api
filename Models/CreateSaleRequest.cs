namespace ShopApi.Models;

public class CreateSaleRequest
{
    public int GoodId { get; set; }
    public int CheckNo { get; set; }
    public int Quantity { get; set; }
}