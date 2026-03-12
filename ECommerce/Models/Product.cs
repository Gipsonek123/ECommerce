namespace ECommerce.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }
        public bool IsActive { get; set; } = true;
        public ICollection<OrderProduct> OrderProducts { get; set; }
    }
}
