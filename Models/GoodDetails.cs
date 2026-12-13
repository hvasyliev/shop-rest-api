namespace ShopApi.Models;

public class GoodDetails
{
    public int GoodId { get; set; }
    public string? Name { get; set; }
    public double? Price { get; set; }
    public int? Quantity { get; set; }
    public string? Producer { get; set; }
    public string? Description { get; set; }

    public Department? Department { get; set; }

    public List<Sale> Sales { get; set; } = new();
}