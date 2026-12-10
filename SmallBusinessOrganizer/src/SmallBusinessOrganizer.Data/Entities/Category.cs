namespace SmallBusinessOrganizer.Data.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = "#f97316";

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
