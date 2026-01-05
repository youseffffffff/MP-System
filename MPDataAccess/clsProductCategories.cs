using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace MPDataAccess
{
    public class clsProductCategoryDTO
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }

        public clsProductCategoryDTO(int categoryID, string categoryName)
        {
            this.CategoryID = categoryID;
            this.CategoryName = categoryName;
        }
    }

    public class clsProductCategories
    {
        public static async Task<List<clsProductCategoryDTO>> GetAllProductCategories()
        {
            var CategoryList = new List<clsProductCategoryDTO>();

            try
            {
                using (SqlConnection conn = new SqlConnection(clsConnectionString.ConnectionString))
                using (SqlCommand cmd = new SqlCommand("GetAllProductCategories", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            CategoryList.Add(new clsProductCategoryDTO(
                                reader.GetInt32(reader.GetOrdinal("CategoryID")),
                                reader.GetString(reader.GetOrdinal("CategoryName"))
                            ));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle or log the error
            }

            return CategoryList;
        }

        public static async Task<clsProductCategoryDTO> GetProductCategoryByID(int CategoryID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("GetProductCategoryByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@CategoryID", CategoryID);

                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.Read())
                        {
                            return new clsProductCategoryDTO(
                                reader.GetInt32(reader.GetOrdinal("CategoryID")),
                                reader.GetString(reader.GetOrdinal("CategoryName"))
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

        public static async Task<int> AddProductCategory(clsProductCategoryDTO Category)
        {
            int newId = -1;

            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("AddProductCategory", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@CategoryName", Category.CategoryName);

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

        public static async Task<bool> UpdateProductCategory(clsProductCategoryDTO Category)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("UpdateProductCategoryByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@CategoryID", Category.CategoryID);
                    command.Parameters.AddWithValue("@CategoryName", Category.CategoryName);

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

        public static async Task<bool> DeleteProductCategory(int CategoryID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("DeleteProductCategoryByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductCategoryID", CategoryID);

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