namespace ShopApi.Models;

public class CreateDepartmentRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Info { get; set; }
}