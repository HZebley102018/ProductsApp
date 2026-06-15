using ProductsApp.Models;
using ProductsApp.Services;

namespace ProductsApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            //add logging
            builder.Services.AddLogging();

            //REgister appllication services
            builder.Services.AddScoped<IProductDAO, ProductDAO>();
            builder.Services.AddScoped<IProductService, ProductService>();


            //Register the ProductMapper with constructor parameters
            /*
            builder.Services.AddScoped<IProductMapper>(serviceProvider =>
            {
                //Specify values for parameters
                string currencyFormat = "C";
                string dateFormat = "D";
                decimal taxRate = 0.08m;

                return new ProductMapper(currencyFormat, dateFormat, taxRate);
            });
            */
            builder.Services.AddScoped<IProductMapper, ProductMapper>(
                serviceProvicer => new ProductMapper(
                    //get properties C, D, and 0.08 from appsettings.json
                    builder.Configuration["ProductMapper:CurrencyFormat"],
                    builder.Configuration["ProductMapper:DateFormat"],
                    decimal.Parse(builder.Configuration["ProductMapper:TaxRate"])
                    )
                );

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
