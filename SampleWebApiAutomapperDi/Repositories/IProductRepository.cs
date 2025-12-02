using SampleWebApiAutomapperDi.Entities;

namespace SampleWebApiAutomapperDi.Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<Product> AddAsync(Product product);
        Task<bool> DeleteAsync(int id);

        Task<bool> UpdateAsync(int id , Product product);
    }
}
