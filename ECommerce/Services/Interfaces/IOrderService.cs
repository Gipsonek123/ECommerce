using ECommerce.DTO.Request;
using ECommerce.DTO.Response;
using ECommerce.Helpers;

namespace ECommerce.Services.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderResponseDto>> GetAllAsync();
        Task<OrderResponseDto> GetByIdAsync(int id);
        Task<ServiceResult<OrderResponseDto>> CreateAsync(CreateOrderRequestDto dto);
        Task<ServiceResult<bool>> UpdateAsync(int id, UpdateOrderRequestDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
