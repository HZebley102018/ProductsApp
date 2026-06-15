using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using System.Reflection;
using System.Xml.Linq;

namespace ProductsApp.Models
{
    public class ProductMapper : IProductMapper
    {
        public string CurrencyFormat { get; set; }
        public string DateFormat { get; set; }
        public decimal TaxRate { get; set; }

        public ProductMapper(string currency, string date, decimal tax)
        {
            CurrencyFormat = currency;
            DateFormat = date;
            TaxRate = tax;
        }
        //convert from ProductModel to ProductTO
        public ProductDTO ToDTO(ProductModel model)
        {
            return new ProductDTO
            {
                Id = model.Id.ToString(),
                Name = model.Name,
                Price = model.Price,
                Description = model.Description,
                CreatedAt = model.CreatedAt,
                ImageUrl = model.ImageUrl,
                EstimatedTax = model.Price * TaxRate,
                FormattedPrice = model.Price.ToString(CurrencyFormat)
            };
        }

        public ProductDTO ToDTO(ProductViewModel viewModel)
        {
            //creating a new product. Id is not set yet
            if(viewModel.Id == null)
            {
                return new ProductDTO
                {
                    Name = viewModel.Name,
                    Price = viewModel.Price,
                    Description = viewModel.Description,
                    CreatedAt = viewModel.CreatedAt,
                    ImageUrl = viewModel.ImageUrl
                };
            }
            return new ProductDTO
            {
                Id = viewModel.Id,
                Name = viewModel.Name,
                Price = viewModel.Price,
                Description = viewModel.Description,
                CreatedAt = viewModel.CreatedAt,
                ImageUrl = viewModel.ImageUrl
            };
        }

        public ProductModel ToModel(ProductDTO dto)
        {
            if (dto.Id == null)
            {
                // comes from "Create" form. Id is not yet set, db will assign it
                return new ProductModel
                {
                    Name = dto.Name,
                    Price = dto.Price,
                    Description = dto.Description,
                    CreatedAt = dto.CreatedAt ?? DateTime.Now,
                    ImageUrl = dto.ImageUrl ?? string.Empty
                };
            }
            //if Id is set, then it is an existing product
            return new ProductModel
            {
                Id = int.Parse(dto.Id),
                Name = dto.Name,
                Price = dto.Price,
                Description = dto.Description,
                CreatedAt = dto.CreatedAt ?? DateTime.Now,
                ImageUrl = dto.ImageUrl ?? string.Empty
            };
        }
            

        public ProductViewModel ToViewModel(ProductDTO dto)
        {
            return new ProductViewModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Price = dto.Price,
                Description = dto.Description,
                CreatedAt = dto.CreatedAt ?? DateTime.MinValue,
                ImageUrl = dto.ImageUrl,
                FormattedEstimatedTax = dto.EstimatedTax.ToString(CurrencyFormat),
                FormattedPrice = dto.FormattedPrice,
                FormattedDateTime = (dto.CreatedAt ?? DateTime.MinValue).ToString(DateFormat)
            };
        }
    }
}
