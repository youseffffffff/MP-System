using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace MPDataAccess
{
    public class clsProductItemDTO
    {
        public int ProductItemID { get; set; }
        public int Quantity { get; set; }
        public double Price { get; set; }
        public double TotalItemsPrice { get; set; }
        public int ProductID { get; set; }
        public int OrderID { get; set; }

        public clsProductItemDTO(int productItemID, int quantity, double price, int productID, int orderID, double totalItemsPrice)
        {
            this.ProductItemID = productItemID;
            this.Quantity = quantity;
            this.Price = price;
            this.ProductID = productID;
            this.OrderID = orderID;
            this.TotalItemsPrice = totalItemsPrice;
        }
    }

    public class clsProductItems
    {
        public static async Task<List<clsProductItemDTO>> GetAllProductItems()
        {
            var ItemList = new List<clsProductItemDTO>();

            try
            {
                using (SqlConnection conn = new SqlConnection(clsConnectionString.ConnectionString))
                using (SqlCommand cmd = new SqlCommand("GetAllProductItems", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            ItemList.Add(new clsProductItemDTO(
                                reader.GetInt32(reader.GetOrdinal("ProductItemID")),
                                reader.GetInt32(reader.GetOrdinal("Quantity")),
                                reader.GetDouble(reader.GetOrdinal("Price")),
                                reader.GetInt32(reader.GetOrdinal("ProductID")),
                                reader.GetInt32(reader.GetOrdinal("OrderID")),
                                reader.GetDouble(reader.GetOrdinal("TotalItemsPrice"))
                            ));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle or log the error
            }

            return ItemList;
        }
        public static async Task<List<clsProductItemDTO>> GetAllProductItemsByOrderID(int OrderID)
        {
            var ItemList = new List<clsProductItemDTO>();

            try
            {
                using (SqlConnection conn = new SqlConnection(clsConnectionString.ConnectionString))
                using (SqlCommand cmd = new SqlCommand("Select * From ProductItems Where OrderID = @OrderID", conn))
                {
                    await conn.OpenAsync();

                    cmd.Parameters.AddWithValue("@OrderID", OrderID);

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            ItemList.Add(new clsProductItemDTO(
                                reader.GetInt32(reader.GetOrdinal("ProductItemID")),
                                reader.GetInt32(reader.GetOrdinal("Quantity")),
                                reader.GetDouble(reader.GetOrdinal("Price")),
                                reader.GetInt32(reader.GetOrdinal("ProductID")),
                                reader.GetInt32(reader.GetOrdinal("OrderID")),
                                reader.GetDouble(reader.GetOrdinal("TotalItemsPrice"))
                            ));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle or log the error
            }

            return ItemList;
        }

        public static async Task<clsProductItemDTO> GetProductItemByID(int ProductItemID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("GetProductItemByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductItemID", ProductItemID);

                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.Read())
                        {
                            return new clsProductItemDTO(
                                reader.GetInt32(reader.GetOrdinal("ProductItemID")),
                                reader.GetInt32(reader.GetOrdinal("Quantity")),
                                reader.GetDouble(reader.GetOrdinal("Price")),
                                reader.GetInt32(reader.GetOrdinal("ProductID")),
                                reader.GetInt32(reader.GetOrdinal("OrderID")),
                                reader.GetDouble(reader.GetOrdinal("TotalItemsPrice"))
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
        public static async Task<clsProductItemDTO> GetProductItemByProductIDAndOrderID(int ProductID, int OrderID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("Select * From ProductItems Where ProductID = @ProductID And OrderID= @OrderID", connection))
                {
                    command.Parameters.AddWithValue("@ProductID", ProductID);
                    command.Parameters.AddWithValue("@OrderID", OrderID);

                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.Read())
                        {
                            return new clsProductItemDTO(
                                reader.GetInt32(reader.GetOrdinal("ProductItemID")),
                                reader.GetInt32(reader.GetOrdinal("Quantity")),
                                reader.GetDouble(reader.GetOrdinal("Price")),
                                reader.GetInt32(reader.GetOrdinal("ProductID")),
                                reader.GetInt32(reader.GetOrdinal("OrderID")),
                                reader.GetDouble(reader.GetOrdinal("TotalItemsPrice"))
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

        public static async Task<int> AddProductItem(clsProductItemDTO Item)
        {
            int newId = -1;

            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("AddProductItem", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@Quantity", Item.Quantity);
                    command.Parameters.AddWithValue("@Price", Item.Price);
                    command.Parameters.AddWithValue("@ProductID", Item.ProductID);
                    command.Parameters.AddWithValue("@OrderID", Item.OrderID);
                    command.Parameters.AddWithValue("@TotalItemsPrice", Item.TotalItemsPrice);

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

        public static async Task<bool> UpdateProductItem(clsProductItemDTO Item)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("UpdateProductItemByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ProductItemID", Item.ProductItemID);
                    command.Parameters.AddWithValue("@Quantity", Item.Quantity);
                    command.Parameters.AddWithValue("@Price", Item.Price);
                    command.Parameters.AddWithValue("@ProductID", Item.ProductID);
                    command.Parameters.AddWithValue("@OrderID", Item.OrderID);
                    command.Parameters.AddWithValue("@TotalItemsPrice", Item.TotalItemsPrice);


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

        public static async Task<bool> DeleteProductItem(int ProductItemID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("DeleteProductItemByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductItemID", ProductItemID);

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
