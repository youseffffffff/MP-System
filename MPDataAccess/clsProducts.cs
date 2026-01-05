using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace MPDataAccess
{
    public class clsProductDTO
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int QuantityInStock { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public int CategoryID { get; set; }
        public int SellerID { get; set; }

        public clsProductDTO(int productID, string productName, int QuantityInStock, string description, double price, int categoryID, int sellerID)
        {
            this.ProductID = productID;
            this.ProductName = productName;
            this.QuantityInStock = QuantityInStock;
            this.Description = description;
            this.Price = price;
            this.CategoryID = categoryID;
            this.SellerID = sellerID;
        }
    }

    public class clsProducts
    {
        public static async Task<List<clsProductDTO>> GetAllProducts()
        {
            var ProductList = new List<clsProductDTO>();

            try
            {
                using (SqlConnection conn = new SqlConnection(clsConnectionString.ConnectionString))
                using (SqlCommand cmd = new SqlCommand("GetAllProducts", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            ProductList.Add(new clsProductDTO(
                                reader.GetInt32(reader.GetOrdinal("ProductID")),
                                reader.GetString(reader.GetOrdinal("ProductName")),
                                reader.GetInt32(reader.GetOrdinal("QuantityInStock")),
                                reader.GetString(reader.GetOrdinal("Description")),
                                reader.GetDouble(reader.GetOrdinal("Price")),
                                reader.GetInt32(reader.GetOrdinal("CategoryID")),
                                reader.GetInt32(reader.GetOrdinal("SellerID"))
                            ));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle or log the error
            }

            return ProductList;
        }
        public static async Task<List<clsProductDTO>> GetAllProductsOfSeller(int SellerID)
        {
            var ProductList = new List<clsProductDTO>();

            try
            {
                using (SqlConnection conn = new SqlConnection(clsConnectionString.ConnectionString))
                using (SqlCommand cmd = new SqlCommand("select * From Products Where SellerID = @SellerID", conn))
                {
                    cmd.Parameters.AddWithValue("@SellerID", SellerID);

                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            ProductList.Add(new clsProductDTO(
                                reader.GetInt32(reader.GetOrdinal("ProductID")),
                                reader.GetString(reader.GetOrdinal("ProductName")),
                                reader.GetInt32(reader.GetOrdinal("QuantityInStock")),
                                reader.GetString(reader.GetOrdinal("Description")),
                                reader.GetDouble(reader.GetOrdinal("Price")),
                                reader.GetInt32(reader.GetOrdinal("CategoryID")),
                                reader.GetInt32(reader.GetOrdinal("SellerID"))
                            ));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle or log the error
            }

            return ProductList;
        }

        public static async Task<clsProductDTO> GetProductByID(int ProductID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("GetProductByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductID", ProductID);

                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.Read())
                        {
                            return new clsProductDTO(
                                reader.GetInt32(reader.GetOrdinal("ProductID")),
                                reader.GetString(reader.GetOrdinal("ProductName")),
                                reader.GetInt32(reader.GetOrdinal("QuantityInStock")),
                                reader.GetString(reader.GetOrdinal("Description")),
                                reader.GetDouble(reader.GetOrdinal("Price")),
                                reader.GetInt32(reader.GetOrdinal("CategoryID")),
                                reader.GetInt32(reader.GetOrdinal("SellerID"))
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle or log the error
            }

            return null;
        }

        public static async Task<int> AddProduct(clsProductDTO Product)
        {
            int newId = -1;

            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("AddProduct", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ProductName", Product.ProductName);
                    command.Parameters.AddWithValue("@Description", Product.Description);
                    command.Parameters.AddWithValue("@QuantityInStock", Product.QuantityInStock);
                    command.Parameters.AddWithValue("@Price", Product.Price);
                    command.Parameters.AddWithValue("@CategoryID", Product.CategoryID);
                    command.Parameters.AddWithValue("@SellerID", Product.SellerID);

                    await connection.OpenAsync();
                    object result = await command.ExecuteScalarAsync();

                    if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    {
                        newId = insertedID;
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle or log the error
            }

            return newId;
        }

        public static async Task<bool> UpdateProduct(clsProductDTO Product)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("UpdateProductByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ProductID", Product.ProductID);
                    command.Parameters.AddWithValue("@ProductName", Product.ProductName);
                    command.Parameters.AddWithValue("@Description", Product.Description);
                    command.Parameters.AddWithValue("@QuantityInStock", Product.QuantityInStock);
                    command.Parameters.AddWithValue("@Price", Product.Price);
                    command.Parameters.AddWithValue("@CategoryID", Product.CategoryID);
                    command.Parameters.AddWithValue("@SellerID", Product.SellerID);

                    await connection.OpenAsync();
                    await command.ExecuteNonQueryAsync();
                    return true;
                }
            }
            catch (Exception ex)
            {
                // Handle or log the error
                return false;
            }
        }

        public static async Task<bool> DeleteProduct(int ProductID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("DeleteProductByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductID", ProductID);

                    await connection.OpenAsync();
                    int rowsAffected = (int)await command.ExecuteNonQueryAsync();

                    return (rowsAffected == 1);
                }
            }
            catch (Exception ex)
            {
                // Handle or log the error
                return false;
            }
        }
    }
}