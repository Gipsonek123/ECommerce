using ECommerce.DTO.Request;
using ECommerce.DTO.Response;

namespace ECommerce.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductResponseDto>> GetAllAsync();
        Task<ProductResponseDto> GetByIdAsync(int id);
        Task<ProductResponseDto> CreateAsync(CreateProductRequestDto dto);
        Task<bool> UpdateAsync(int id, UpdateProductRequestDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
