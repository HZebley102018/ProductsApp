using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Blazor;
using ProductsApp.Models;
using ProductsApp.Services;
using System.Diagnostics;

namespace ProductsApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IProductService _productService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IConfiguration _configuration;

        public HomeController(ILogger<HomeController> logger, IProductService productService, IWebHostEnvironment webHostEnvironment, IConfiguration configuration)
        {
            _logger = logger;
            _productService = productService;
            _webHostEnvironment = webHostEnvironment;
            _configuration = configuration;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult ShowCreateProductForm()
        {
            //send a list of strings to the view. This list contains the names of all images in images folder
            ViewBag.Images = GetImageNames();
            //set tax rate to static number now. Later set from appsettings.json
            //ViewBag.TaxRate = 0.08m;

            //get tax rate from appsettings.json
            ViewBag.TaxRate = decimal.Parse(_configuration["ProductMapper:TaxRate"]);

            var productViewModel = new ProductViewModel();
            productViewModel.CreatedAt = DateTime.Now;
            return View(productViewModel);
        }

        //helper function to ger all image names in the images folder
        private List<string> GetImageNames()
        {
            string imagesFolderPath = Path.Combine(_webHostEnvironment.WebRootPath, "images");

            if(!Directory.Exists(imagesFolderPath))
            {
                Directory.CreateDirectory(imagesFolderPath);
            }
            return Directory.EnumerateFiles(imagesFolderPath).Select(fileName => Path.GetFileName(fileName)).ToList();
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(ProductViewModel productViewModel)
        {
            if (ModelState.IsValid)
            {
                if (productViewModel.ImageFile != null) //file was uploaded
                {
                    productViewModel.ImageUrl = await PerformFileUpload(productViewModel);  
                }
                //add product to db
                await _productService.AddProduct(productViewModel);
                return RedirectToAction(nameof(Index));
            }
            //redirect to product form if state is not valid
            else
            {
                ViewBag.Images = GetImageNames();
                //ViewBag.TaxRate = 0.08m;
                //get tax rate from appsettings.json
                ViewBag.TaxRate = decimal.Parse(_configuration["ProductMapper:TaxRate"]);
                return View("ShowCreateProductForm", productViewModel);
            }
        }

        //helper function to upload image file
        private async Task<string> PerformFileUpload(ProductViewModel productViewModel)
        {
            string uniqueFileName = "";
            //check if user has upladed and image. perfoem steps to save to server
            if(productViewModel.ImageFile != null && productViewModel.ImageFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                uniqueFileName = Guid.NewGuid().ToString() + "_" + productViewModel.ImageFile.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using(var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await productViewModel.ImageFile.CopyToAsync(fileStream);
                }
            }
            return uniqueFileName;
        }

        [HttpGet]
        public async Task<IActionResult> ShowAllProducts()
        {
            IEnumerable<ProductViewModel> products = await _productService.GetAllProducts();
            return View(products);

        }

       /* public IActionResult ShowAllProductsGrid()
        {
            List<ProductViewModel> products = _productService.GetAllProducts().Result.ToList();
            return View(products);

        }*/

        public async Task<IActionResult> ShowAllProductsGridAsync()
        { 
            ViewBag.Images = GetImageNames();
            ViewBag.TaxRate = decimal.Parse(_configuration["ProductMapper:TaxRate"]);
            List<ProductViewModel> products = _productService.GetAllProducts().Result.ToList();
            return View(products);

        }

        public async Task<IActionResult> DeleteProduct(string id)
        {
            await _productService.DeleteProduct(id);
            return RedirectToAction("ShowAllProducts");
        }

        public async Task<IActionResult> ShowUpdateProductForm(int id)
        {
            ViewBag.Images = GetImageNames();
            ViewBag.TaxRate = decimal.Parse(_configuration["ProductMapper:TaxRate"]);
            ProductViewModel product = await _productService.GetProductById((id.ToString()));
            return View(product);
        }

        //receives an update request from the modal form. returns the updated product card as a string
        //does not cause the page to refresh (AJAX request)
        [HttpPost]
        public async Task<IActionResult> UpdateProductFromModal(ProductViewModel productViewModel)
        {
            if(ModelState.IsValid)
            {
                if(productViewModel.ImageFile != null) //file was uploaded
                {
                    productViewModel.ImageUrl = await PerformFileUpload(productViewModel);
                }

                //add product to database
                await _productService.UpdateProduct(productViewModel);

                //get updated Product from database with all properties set correctly
                ProductViewModel product = await _productService.GetProductById(productViewModel.Id.ToString());

                return PartialView("_ProductCard", product);
            }
            else
            {
                ViewBag.Images = GetImageNames();
                ViewBag.Taxrate = decimal.Parse(_configuration["ProductMapper:TaxRate"]);
                return PartialView("ShowUpdateProductForm", productViewModel);
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProduct(ProductViewModel productViewModel)
        {
            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
            {
                Console.WriteLine(error.ErrorMessage);
            }
            if (ModelState.IsValid)
            {
                if (productViewModel.ImageFile != null) //file was uploaded
                {
                    productViewModel.ImageUrl = await PerformFileUpload(productViewModel);
                }

                //add the product to the database
                await _productService.UpdateProduct(productViewModel);
                return RedirectToAction(nameof(Index));
            }
            else
            //redirect to the create product form if the model state is not valid
            {
                ViewBag.Images = GetImageNames();
                //ViewBag.TaxRate = 0.08m;
                //get tax rate from appsettings.json
                ViewBag.TaxRate = decimal.Parse(_configuration["ProductMapper:TaxRate"]);
                return View("ShowUpdateProductForm", productViewModel);
            }
        }

        public IActionResult ShowSearchForm()
        {
            return View();
        }
        
        public async Task<IActionResult> SearchForProducts(SearchFor searchFor)
        {
            List<ProductViewModel> searchResults = _productService.SearchForProducts(searchFor).Result.ToList();
            //var searchResultsAndSearchFor = new Tuple<List<ProductViewModel>, SearchFor>(searchResults, searchFor);
            return View(searchResults);
        }

        public async Task<IActionResult> ShowProduct(int id)
        {
            ProductViewModel product = await _productService.GetProductById((id.ToString()));
            return View(product);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

    }
}
