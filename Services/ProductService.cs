using Microsoft.AspNetCore.Mvc;
using ProductsApp.Models;

namespace ProductsApp.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductDAO _productDAO;
        private readonly IProductMapper _productMapper;

        public ProductService(IProductDAO productDAO, IProductMapper productMapper)
        {
            _productDAO = productDAO;
            this._productMapper = productMapper;
        }
        public async Task<int> AddProduct(ProductViewModel productViewModel)
        {
            var productDTO = _productMapper.ToDTO(productViewModel);
            var productModel = _productMapper.ToModel(productDTO);
            return await _productDAO.AddProduct(productModel);
        }

        public async Task DeleteProduct(string id)
        {
            int productId = int.Parse(id);
            var productModel = await _productDAO.GetProductById(productId);
            if(productModel != null)
            {
                await _productDAO.DeleteProduct(productModel);
            }
        }

        //fetches all products from db and maps them to view model
        public async Task<IEnumerable<ProductViewModel>> GetAllProducts()
        {
            IEnumerable<ProductModel> productModels = await _productDAO.GetAllProducts(); //fetch all products from database

            List<ProductViewModel> productViewModels = new List<ProductViewModel>();

            foreach (ProductModel productModel in productModels)
            {
                ProductDTO productDTO = _productMapper.ToDTO(productModel);  //Map product Model to product DTO

                ProductViewModel productViewModel = _productMapper.ToViewModel(productDTO); //Map product DTO to product View Model 

                productViewModels.Add(productViewModel);
            }

            return productViewModels;
        }

        public async Task<ProductViewModel> GetProductById(string id)
        {
            int productId = int.Parse(id);
            var productModel = await _productDAO.GetProductById(productId);

            ProductDTO productDTO = _productMapper.ToDTO(productModel);  //Map product Model to product DTO
            ProductViewModel productViewModel = _productMapper.ToViewModel(productDTO); //Map product DTO to product View Model 
            return productViewModel;

        }

        public async Task<IEnumerable<ProductViewModel>> SearchForProducts(SearchFor searchTerm)
        {

            List<ProductViewModel> searchResults = new List<ProductViewModel>();

           if( searchTerm.InDescription)
            {
                var results = await _productDAO.SearchForProductsByDescription(searchTerm.SearchTerm);
                foreach (ProductModel product in results)
                {
                    ProductDTO productDTO = _productMapper.ToDTO(product);
                    ProductViewModel productViewModel = _productMapper.ToViewModel(productDTO);
                    searchResults.Add(productViewModel);
                }

            }
            if (searchTerm.InTitle)
            {
                var results = await _productDAO.SearchForProductsByName(searchTerm.SearchTerm);
                foreach (ProductModel product in results)
                {
                    ProductDTO productDTO = _productMapper.ToDTO(product);
                    ProductViewModel productViewModel = _productMapper.ToViewModel(productDTO);
                    searchResults.Add(productViewModel);
                }
            }
            return searchResults;
        }

        public async Task UpdateProduct(ProductViewModel productViewModel)
        {
            var productDTO = _productMapper.ToDTO(productViewModel);
            var productModel = _productMapper.ToModel(productDTO);
            await _productDAO.UpdateProduct(productModel);
        }

    }
}
