using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Drawing;
using static System.Net.Mime.MediaTypeNames;

namespace MPDataAccess
{
    public class clsImageDTO
    {
        public int ImageID { get; set; }
        public string ImageLink { get; set; }
        public int ImageOrder { get; set; }
        public int ProductID { get; set; }

        public clsImageDTO(int imageID, string imageLink, int productID, int imageOrder)
        {
            this.ImageID = imageID;
            this.ImageLink = imageLink;
            this.ProductID = productID;
            this.ImageOrder = imageOrder;
        }
    }

    public class clsImages
    {
        public static async Task<List<clsImageDTO>> GetAllImages()
        {
            var ImageList = new List<clsImageDTO>();

            try
            {
                using (SqlConnection conn = new SqlConnection(clsConnectionString.ConnectionString))
                using (SqlCommand cmd = new SqlCommand("GetAllImages", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            ImageList.Add(new clsImageDTO(
                                reader.GetInt32(reader.GetOrdinal("ImageID")),
                                reader.GetString(reader.GetOrdinal("ImageLink")),
                                reader.GetInt32(reader.GetOrdinal("ProductID")),
                                reader.GetInt32(reader.GetOrdinal("ImageOrder"))
                            ));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle or log the error
            }

            return ImageList;
        }
        public static async Task<List<clsImageDTO>> GetAllImagesForProduct(int ProductID)
        {
            var ImageList = new List<clsImageDTO>();

            try
            {
                using (SqlConnection conn = new SqlConnection(clsConnectionString.ConnectionString))
                using (SqlCommand cmd = new SqlCommand("Select * From Images Where ProductID = @ProductID Order By ImageOrder", conn))
                {

                    cmd.Parameters.AddWithValue("@ProductID", ProductID);

                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            ImageList.Add(new clsImageDTO(
                                reader.GetInt32(reader.GetOrdinal("ImageID")),
                                reader.GetString(reader.GetOrdinal("ImageLink")),
                                reader.GetInt32(reader.GetOrdinal("ProductID")),
                                reader.GetInt32(reader.GetOrdinal("ImageOrder"))
                            ));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle or log the error
            }

            return ImageList;
        }

        public static async Task<clsImageDTO> GetImageByID(int ImageID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("GetImageByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ImageID", ImageID);

                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.Read())
                        {
                            return new clsImageDTO(
                                reader.GetInt32(reader.GetOrdinal("ImageID")),
                                reader.GetString(reader.GetOrdinal("ImageLink")),
                                reader.GetInt32(reader.GetOrdinal("ProductID")),
                                reader.GetInt32(reader.GetOrdinal("ImageOrder"))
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

        public static async Task<int> AddImage(clsImageDTO Image)
        {
            int newId = -1;

            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("AddImage", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ImageLink", Image.ImageLink);
                    command.Parameters.AddWithValue("@ProductID", Image.ProductID);
                    command.Parameters.AddWithValue("@ImageOrder", Image.ImageOrder);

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

        public static async Task<bool> UpdateImage(clsImageDTO Image)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("UpdateImageByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ImageID", Image.ImageID);
                    command.Parameters.AddWithValue("@ImageLink", Image.ImageLink);
                    command.Parameters.AddWithValue("@ProductID", Image.ProductID);
                    command.Parameters.AddWithValue("@ImageOrder", Image.ImageOrder);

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

        public static async Task<bool> DeleteImage(int ImageID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("DeleteImageByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ImageID", ImageID);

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
        public static async Task<bool> DeleteAllImagesForProduct(int ProductID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("Delete From Images Where ProductID = @ProductID", connection))
                {
                    command.Parameters.AddWithValue("@ProductID", ProductID);

                    await connection.OpenAsync();
                    int rowsAffected = (int)await command.ExecuteNonQueryAsync();

                    return (rowsAffected > 0);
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