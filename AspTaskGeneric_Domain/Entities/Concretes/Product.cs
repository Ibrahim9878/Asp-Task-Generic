using AspTaskGeneric_Domain.Entities.Abstarcts;


namespace AspTaskGeneric_Domain.Entities.Concretes;

public class Product : Entity
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public float? Price { get; set; }

    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
}
