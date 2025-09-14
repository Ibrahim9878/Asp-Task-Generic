using AspTaskGeneric_Domain.Entities.Abstarcts;


namespace AspTaskGeneric_Domain.Entities.Concretes;

public class Category : Entity
{
    public string? Name { get; set; }

    public ICollection<Product>? Products { get; set; }
}
