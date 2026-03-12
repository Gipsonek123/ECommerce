namespace ECommerce.DTO.Request
{
    public class CreateOrderRequestDto
    {
        public int CustomerId { get; set; }
        public List<OrderProductRequestDto> Products { get; set; }
    }
}
