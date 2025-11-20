using ECommerceAPI.DTOs;
using ECommerceAPI.Models;

namespace ECommerceAPI.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAll();
        Task<Product> GetById(int id);
        Task<Product> Create(ProductCreateDTO dto);
        Task<Product> Update(int id, ProductCreateDTO dto);
        Task<bool> Delete(int id);
    }
}
