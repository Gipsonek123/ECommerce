namespace ECommerce.DTO.Request
{
    public class UpdateProductRequestDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public bool? IsActive { get; set; }
    }
}
