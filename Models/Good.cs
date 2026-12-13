namespace ShopApi.Models;

public class Good
{
    public int GoodId { get; set; }
    public string? Name { get; set; }
    public double? Price { get; set; }
    public int? Quantity { get; set; }
    public string? Producer { get; set; }
    public decimal? DeptId { get; set; }
    public string? Description { get; set; }
}