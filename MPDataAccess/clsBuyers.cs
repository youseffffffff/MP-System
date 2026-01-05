using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace MPDataAccess
{
    public class clsBuyerDTO
    {
        public int BuyerID { get; set; }
        public int PersonID { get; set; }

        public clsBuyerDTO(int buyerID, int personID)
        {
            this.BuyerID = buyerID;
            this.PersonID = personID;
        }
    }

    public class clsBuyers
    {
        public static async Task<List<clsBuyerDTO>> GetAllBuyers()
        {
            var BuyerList = new List<clsBuyerDTO>();

            try
            {
                using (SqlConnection conn = new SqlConnection(clsConnectionString.ConnectionString))
                using (SqlCommand cmd = new SqlCommand("GetAllBuyers", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            BuyerList.Add(new clsBuyerDTO(
                                reader.GetInt32(reader.GetOrdinal("BuyerID")),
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

            return BuyerList;
        }

        public static async Task<clsBuyerDTO> GetBuyerByID(int BuyerID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("GetBuyerByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@BuyerID", BuyerID);

                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.Read())
                        {
                            return new clsBuyerDTO(
                                reader.GetInt32(reader.GetOrdinal("BuyerID")),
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
        public static async Task<clsBuyerDTO> GetBuyerByUserNameAndPassword(string UserName, string Password)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("[GetBuyerByUserNameAndPassword]", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserName", UserName);
                    command.Parameters.AddWithValue("@Password", Password);

                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.Read())
                        {
                            return new clsBuyerDTO(
                                reader.GetInt32(reader.GetOrdinal("BuyerID")),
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

        public static async Task<int> AddBuyer(clsBuyerDTO Buyer)
        {
            int newId = -1;

            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("AddBuyer", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@PersonID", Buyer.PersonID);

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

        public static async Task<bool> UpdateBuyer(clsBuyerDTO Buyer)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("UpdateBuyerByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@BuyerID", Buyer.BuyerID);
                    command.Parameters.AddWithValue("@PersonID", Buyer.PersonID);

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

        public static async Task<bool> DeleteBuyer(int BuyerID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("DeleteBuyerByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@BuyerID", BuyerID);

                    await connection.OpenAsync();
                    int rowsAffected = Convert.ToInt32(await command.ExecuteNonQueryAsync());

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