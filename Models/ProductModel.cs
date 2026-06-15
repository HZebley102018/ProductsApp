namespace ProductsApp.Models
{

    public class ProductModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public string ImageUrl { get; set; }
        
        public ProductModel(int id, string name, decimal price, string description, DateTime createdAt, string imageUrl)
        {
            Id = id;
            Name = name;
            Price = price;
            Description = description;
            CreatedAt = createdAt;
            ImageUrl = imageUrl;
        }

        public ProductModel() { }

        public override bool Equals(object obj)
        {
            return Equals(obj as ProductModel);
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}
