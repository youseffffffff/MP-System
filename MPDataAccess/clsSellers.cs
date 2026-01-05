using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace MPDataAccess
{
    public class clsSellerDTO
    {
        public int SellerID { get; set; }
        public bool IsActive { get; set; }
        public int PersonID { get; set; }

        public clsSellerDTO(int sellerID, bool isActive, int personID)
        {
            this.SellerID = sellerID;
            this.IsActive = isActive;
            this.PersonID = personID;
        }
    }

    public class clsSellers
    {
        public static async Task<List<clsSellerDTO>> GetAllSellers()
        {
            var SellerList = new List<clsSellerDTO>();

            try
            {
                using (SqlConnection conn = new SqlConnection(clsConnectionString.ConnectionString))
                using (SqlCommand cmd = new SqlCommand("GetAllSellers", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            SellerList.Add(new clsSellerDTO(
                                reader.GetInt32(reader.GetOrdinal("SellerID")),
                                reader.GetBoolean(reader.GetOrdinal("IsActive")),
                                reader.GetInt32(reader.GetOrdinal("PersonID"))
                            ));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle or log the error
            }

            return SellerList;
        }

        public static async Task<clsSellerDTO> GetSellerByID(int SellerID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("GetSellerByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SellerID", SellerID);

                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.Read())
                        {
                            return new clsSellerDTO(
                                reader.GetInt32(reader.GetOrdinal("SellerID")),
                                reader.GetBoolean(reader.GetOrdinal("IsActive")),
                                reader.GetInt32(reader.GetOrdinal("PersonID"))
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

        public static async Task<clsSellerDTO> GetSellerByUserNameAndPassword(string UserName, string Password)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("GetSellerByUserNameAndPassword", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserName", UserName);
                    command.Parameters.AddWithValue("@Password", Password);

                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.Read())
                        {
                            return new clsSellerDTO(
                                reader.GetInt32(reader.GetOrdinal("SellerID")),
                                reader.GetBoolean(reader.GetOrdinal("IsActive")),
                                reader.GetInt32(reader.GetOrdinal("PersonID"))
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

        public static async Task<int> AddSeller(clsSellerDTO Seller)
        {
            int newId = -1;

            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("AddSeller", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@IsActive", Seller.IsActive);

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

        public static async Task<bool> UpdateSeller(clsSellerDTO Seller)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("UpdateSellerByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@SellerID", Seller.SellerID);
                    command.Parameters.AddWithValue("@IsActive", Seller.IsActive);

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

        public static async Task<bool> DeleteSeller(int SellerID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("DeleteSellerByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SellerID", SellerID);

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