using ECommerce.DTO.Request;
using ECommerce.DTO.Response;
using ECommerce.EntityFramework;
using ECommerce.Models;
using ECommerce.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _dbContext;

        public ProductService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ProductResponseDto> CreateAsync(CreateProductRequestDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = (int)(dto.Price * 100)
            };

            _dbContext.Products.Add(product);
            await _dbContext.SaveChangesAsync();

            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = Math.Round(product.Price / 100m, 2)
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _dbContext.Products.FindAsync(id);

            if (product == null)
            {
                return false;
            }

            product.IsActive = false;

            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<ProductResponseDto>> GetAllAsync()
        {
            return await _dbContext.Products
                .Where(p => p.IsActive)
                .Select(p => new ProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = Math.Round(p.Price / 100m, 2)
                })
                .ToListAsync();
        }

        public async Task<ProductResponseDto> GetByIdAsync(int id)
        {
            var product = await _dbContext.Products
                .Where(p => p.Id == id && p.IsActive)
                .FirstOrDefaultAsync();

            if (product == null)
            {
                return null;
            }

            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = Math.Round(product.Price / 100m, 2)
            };
        }

        public async Task<bool> UpdateAsync(int id, UpdateProductRequestDto dto)
        {
            var product = await _dbContext.Products.FindAsync(id);

            if (product == null)
            {
                return false;
            }

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = (int)(dto.Price * 100);

            if (dto.IsActive.HasValue)
                product.IsActive = dto.IsActive.Value;

            await _dbContext.SaveChangesAsync();

            return true;
        }
    }
}
