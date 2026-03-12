using System.Data;

namespace ECommerce.DTO.Response
{
    public class OrderResponseDto
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime LastModified { get; set; }
        public decimal TotalAmount { get; set; }
        public List<OrderProductResponseDto> Products { get; set; }
    }
}
