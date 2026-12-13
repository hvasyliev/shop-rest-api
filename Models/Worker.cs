namespace ShopApi.Models;

public class Worker
{
    public int WorkerId { get; set; }
    public string? Name { get; set; }
    public string? Address { get; set; }
    public decimal? DeptId { get; set; }
    public string? Information { get; set; }
}