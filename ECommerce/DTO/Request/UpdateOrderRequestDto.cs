namespace ECommerce.DTO.Request
{
    public class UpdateOrderRequestDto
    {
        public int CustomerId { get; set; }
        public List<OrderProductRequestDto> Products { get; set; }
    }
}
