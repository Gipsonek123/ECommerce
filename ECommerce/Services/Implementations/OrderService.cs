using ECommerce.DTO.Request;
using ECommerce.DTO.Response;
using ECommerce.EntityFramework;
using ECommerce.Helpers;
using ECommerce.Models;
using ECommerce.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _dbContext;

        public OrderService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ServiceResult<OrderResponseDto>> CreateAsync(CreateOrderRequestDto dto)
        {
            var now = DateTime.UtcNow;

            var order = new Order
            {
                CustomerId = dto.CustomerId,
                OrderDate = now,
                LastModified = now,
                OrderProducts = new List<OrderProduct>()
            };

            foreach (var item in dto.Products) 
            {
                var product = await _dbContext.Products.FindAsync(item.ProductId);

                if (product == null || !product.IsActive)
                {
                    return ServiceResult<OrderResponseDto>
                        .Fail($"Product with id {item.ProductId} not found or inactive.");
                }

                order.OrderProducts.Add(new OrderProduct
                {
                    ProductId = item.ProductId,
                    ProductName = product.Name,
                    ProductDescription = product.Description,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                });
            }

            order.TotalAmount = order.OrderProducts.Sum(op => op.UnitPrice * op.Quantity);

            _dbContext.Orders.Add(order);
            await _dbContext.SaveChangesAsync();

            var dtoResult = await GetByIdAsync(order.Id);

            return ServiceResult<OrderResponseDto>.Ok(dtoResult);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var order = await _dbContext.Orders.FindAsync(id);

            if (order == null)
            {
                return false;
            }

            _dbContext.Orders.Remove(order);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<OrderResponseDto>> GetAllAsync()
        {
            var orders = await _dbContext.Orders
                .Include(o => o.OrderProducts)
                .ToListAsync();

            return orders.Select(order =>
            {
                var products = order.OrderProducts.Select(op => new OrderProductResponseDto
                {
                    ProductId = op.ProductId,
                    Name = op.ProductName,
                    Description = op.ProductDescription,
                    UnitPrice = Math.Round(op.UnitPrice / 100m, 2),
                    Quantity = op.Quantity
                }).ToList();

                var totalAmount = products.Sum(p => p.UnitPrice * p.Quantity);

                return new OrderResponseDto
                {
                    Id = order.Id,
                    CustomerId = order.CustomerId,
                    OrderDate = order.OrderDate,
                    LastModified = order.LastModified,
                    Products = products,
                    TotalAmount = totalAmount
                };
            });
        }

        public async Task<OrderResponseDto> GetByIdAsync(int id)
        {
            var order = await _dbContext.Orders
                .Include(o => o.OrderProducts)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return null;
            }
            
            var products = order.OrderProducts.Select(op => new OrderProductResponseDto
            {
                ProductId = op.ProductId,
                Name = op.ProductName,
                Description = op.ProductDescription,
                UnitPrice = Math.Round(op.UnitPrice / 100m, 2),
                Quantity = op.Quantity
            }).ToList();

            var totalAmount = products.Sum(p => p.UnitPrice * p.Quantity);

            return new OrderResponseDto 
            {
                Id = order.Id,
                CustomerId = order.CustomerId,
                OrderDate = order.OrderDate,
                LastModified = order.LastModified,
                Products = products,
                TotalAmount = totalAmount
            };
        }

        public async Task<ServiceResult<bool>> UpdateAsync(int id, UpdateOrderRequestDto dto)
        {
            var order = await _dbContext.Orders
                .Include(o => o.OrderProducts)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return ServiceResult<bool>
                     .Fail($"Order with id {id} not found.");
            }

            _dbContext.OrderProducts.RemoveRange(order.OrderProducts);
            order.OrderProducts.Clear();

            int totalAmount = 0;

            foreach (var item in dto.Products)
            {
                var product = await _dbContext.Products.FindAsync(item.ProductId);

                if (product == null || !product.IsActive) 
                {
                    return ServiceResult<bool>
                        .Fail($"Product with id {item.ProductId} not found or inactive.");
                }

                var orderProduct = new OrderProduct
                {
                    ProductId = item.ProductId,
                    ProductName = product.Name,
                    ProductDescription = product.Description,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                };

                totalAmount += orderProduct.UnitPrice * orderProduct.Quantity; 

                order.OrderProducts.Add(orderProduct);
            }

            order.TotalAmount = totalAmount;
            order.LastModified = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();

            return ServiceResult<bool>.Ok(true);
        }
    }
}
