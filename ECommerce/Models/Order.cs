using System.Data;

namespace ECommerce.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime LastModified { get; set; }
        public int TotalAmount { get; set; }
        public ICollection<OrderProduct> OrderProducts { get; set; }
    }
}
