using ProductsApp.Models;
using Microsoft.Data.SqlClient;

namespace ProductsApp.Services
{
    public class ProductDAO : IProductDAO
    {
        private readonly string _connectionString;
            //= @"Data Source=192.168.1.139, 1433; Initial Catalog = ProductsDatabase; User ID = SA; Password = sqlserverpassword123@#; Connect Timeout = 30; Encrypt = True; TrustServerCertificate = True; ApplicationIntent = ReadWrite; MultiSubnetFailover = False";
        public ProductDAO(IConfiguration configuration)
        {
            _connectionString = configuration["SqlConnection:DefaultConnection"];
        }

        public async Task<int> AddProduct(ProductModel product)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "INSERT INTO Products (Name, Price, Description, CreatedAt, ImageUrl) OUTPUT INSERTED.Id VALUES (@Name, @Price, @Description, @CreatedAt, @ImageUrl)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", product.Name);
                cmd.Parameters.AddWithValue("@Price", product.Price);
                cmd.Parameters.AddWithValue("@Description", product.Description);
                cmd.Parameters.AddWithValue("@CreatedAt", product.CreatedAt);
                cmd.Parameters.AddWithValue("@ImageUrl", product.ImageUrl);

                conn.Open();
                int newId= (int)await cmd.ExecuteScalarAsync();
                return newId;
            }
        }

        public async Task DeleteProduct(ProductModel product)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Products WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", product.Id);

                conn.Open();
                await cmd.ExecuteNonQueryAsync();
            }
        }


        public async Task<IEnumerable<ProductModel>> GetAllProducts()
        {
            List<ProductModel> products = new List<ProductModel>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Products", conn);
                conn.Open();
                SqlDataReader reader = await cmd.ExecuteReaderAsync();

                while(reader.Read())
                {
                    products.Add(new ProductModel
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                        Price = reader.IsDBNull(2) ? 0 : reader.GetDecimal(2),
                        Description = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                        CreatedAt = reader.IsDBNull(4) ? DateTime.MinValue : reader.GetDateTime(4),
                        ImageUrl = reader.IsDBNull(5) ? string.Empty : reader.GetString(5)
                    });
                }
            }
            return products;
        }

        public async Task<ProductModel> GetProductById(int id)
        {
            ProductModel product = null;

            using(SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Products WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                SqlDataReader reader = await cmd.ExecuteReaderAsync();

                if(reader.Read())
                {
                    product = new ProductModel
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                        Price = reader.IsDBNull(2) ? 0 : reader.GetDecimal(2),
                        Description = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                        CreatedAt = reader.IsDBNull(4) ? DateTime.MinValue : reader.GetDateTime(4),
                        ImageUrl = reader.IsDBNull(5) ? string.Empty : reader.GetString(5)
                    };
                }
            }
            return product;
        }

        public async Task UpdateProduct(ProductModel product)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE Products SET Name = @Name, Price = @Price, Description = @Description, CreatedAt = @CreatedAt, ImageUrl = @ImageUrl WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", product.Id);
                cmd.Parameters.AddWithValue("@Name", product.Name);
                cmd.Parameters.AddWithValue("@Price", product.Price);
                cmd.Parameters.AddWithValue("@Description", product.Description);
                cmd.Parameters.AddWithValue("@CreatedAt", product.CreatedAt);
                cmd.Parameters.AddWithValue("@ImageUrl", product.ImageUrl);

                conn.Open();
                await cmd.ExecuteNonQueryAsync();


            }
        }

        public async Task<IEnumerable<ProductModel>> SearchForProductsByDescription(string searchTerm)
        {
            List<ProductModel> products = new List<ProductModel>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Products WHERE Description LIKE @SearchTerm", conn);
                cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");

                conn.Open();
                SqlDataReader reader = await cmd.ExecuteReaderAsync();

                while (reader.Read())
                {
                    products.Add(new ProductModel
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                        Price = reader.IsDBNull(2) ? 0 : reader.GetDecimal(2),
                        Description = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                        CreatedAt = reader.IsDBNull(4) ? DateTime.MinValue : reader.GetDateTime(4),
                        ImageUrl = reader.IsDBNull(5) ? string.Empty : reader.GetString(5)
                    });
                }

            }
            return products;
        }

        public async Task<IEnumerable<ProductModel>> SearchForProductsByName(string searchTerm)
        {
            List<ProductModel> products = new List<ProductModel>();
            using(SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Products WHERE Name LIKE @SearchTerm", conn);
                cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");

                conn.Open();
                SqlDataReader reader = await cmd.ExecuteReaderAsync();

                while(reader.Read())
                {
                    products.Add(new ProductModel
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                        Price = reader.IsDBNull(2) ? 0 : reader.GetDecimal(2),
                        Description = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                        CreatedAt = reader.IsDBNull(4) ? DateTime.MinValue : reader.GetDateTime(4),
                        ImageUrl = reader.IsDBNull(5) ? string.Empty : reader.GetString(5)
                    });
                }

            }
            return products;
        }

    }
}
