namespace Poststore.Models
{
    public class Category
    {
        public int Id { get; set; }
        public Heading heading { get; set; } = new();

        public List<Product> Products { get; set; } = [];

    }
}
