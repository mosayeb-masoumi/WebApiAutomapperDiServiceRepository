using SampleWebApiAutomapperDi.Dtos;
using SampleWebApiAutomapperDi.Entities;

namespace SampleWebApiAutomapperDi.Services
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllAsync();
        Task<ProductDto?> GetByIdAsync(int id);
        Task<ProductDto> AddAsync(ProductDto productDto);
        Task<bool> DeleteAsync(int id);
        Task<bool> UpdateAsync(int id, ProductDto productDto);
    }
}
