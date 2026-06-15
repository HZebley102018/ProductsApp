using ProductsApp.Models;
using System.Threading.Tasks;

namespace ProductsApp.Services
{
    public interface IProductService
    {
        Task<IEnumerable<ProductViewModel>> GetAllProducts();
        Task<ProductViewModel> GetProductById(string id);
        Task<int> AddProduct(ProductViewModel product);
        Task UpdateProduct(ProductViewModel product);
        Task DeleteProduct(string Id);
        Task<IEnumerable<ProductViewModel>> SearchForProducts(SearchFor searchTerm);
    }
}
