namespace ShopApi.Models;

public class Sale
{
    public int SaleId { get; set; }
    public int CheckNo { get; set; }
    public int GoodId { get; set; }
    public DateOnly DateSale { get; set; }
    public int? Quantity { get; set; }
}