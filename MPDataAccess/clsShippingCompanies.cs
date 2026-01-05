using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace MPDataAccess
{
    public class clsShippingCompanyDTO
    {
        public int ShippingCompanyID { get; set; }
        public string ShippingCompanyName { get; set; }

        public clsShippingCompanyDTO(int shippingCompanyID, string shippingCompanyName)
        {
            this.ShippingCompanyID = shippingCompanyID;
            this.ShippingCompanyName = shippingCompanyName;
        }
    }

    public class clsShippingCompanies
    {
        public static async Task<List<clsShippingCompanyDTO>> GetAllShippingCompanies()
        {
            var CompanyList = new List<clsShippingCompanyDTO>();

            try
            {
                using (SqlConnection conn = new SqlConnection(clsConnectionString.ConnectionString))
                using (SqlCommand cmd = new SqlCommand("GetAllShippingCompanies", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            CompanyList.Add(new clsShippingCompanyDTO(
                                reader.GetInt32(reader.GetOrdinal("ShippingCompanyID")),
                                reader.GetString(reader.GetOrdinal("ShippingCompanyName"))
                            ));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle or log the error
            }

            return CompanyList;
        }

        public static async Task<clsShippingCompanyDTO> GetShippingCompanyByID(int ShippingCompanyID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("GetShippingCompanyByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ShippingCompanyID", ShippingCompanyID);

                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.Read())
                        {
                            return new clsShippingCompanyDTO(
                                reader.GetInt32(reader.GetOrdinal("ShippingCompanyID")),
                                reader.GetString(reader.GetOrdinal("ShippingCompanyName"))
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
        public static async Task<clsShippingCompanyDTO> GetRandomShippingCompany()
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("Select Top 1 * From ShippingCompanies Order By NewID()", connection))
                {

                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.Read())
                        {
                            return new clsShippingCompanyDTO(
                                reader.GetInt32(reader.GetOrdinal("ShippingCompanyID")),
                                reader.GetString(reader.GetOrdinal("ShippingCompanyName"))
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

        public static async Task<int> AddShippingCompany(clsShippingCompanyDTO Company)
        {
            int newId = -1;

            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("AddShippingCompany", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ShippingCompanyName", Company.ShippingCompanyName);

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

        public static async Task<bool> UpdateShippingCompany(clsShippingCompanyDTO Company)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("UpdateShippingCompanyByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ShippingCompanyID", Company.ShippingCompanyID);
                    command.Parameters.AddWithValue("@ShippingCompanyName", Company.ShippingCompanyName);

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

        public static async Task<bool> DeleteShippingCompany(int ShippingCompanyID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("DeleteShippingCompanyByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ShippingCompanyID", ShippingCompanyID);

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