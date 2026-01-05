using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace MPDataAccess
{
    public class clsShippingDTO
    {
        public int ShippingID { get; set; }
        public int ShippingCompanyID { get; set; }
        public int TrackingID { get; set; }
        public int OrderID { get; set; }

        public clsShippingDTO(int shippingID, int shippingCompanyID, int trackingID, int orderID)
        {
            this.ShippingID = shippingID;
            this.ShippingCompanyID = shippingCompanyID;
            this.TrackingID = trackingID;
            this.OrderID = orderID;
        }
    }

    public class clsShippings
    {
        public static async Task<List<clsShippingDTO>> GetAllShippings()
        {
            var ShippingList = new List<clsShippingDTO>();

            try
            {
                using (SqlConnection conn = new SqlConnection(clsConnectionString.ConnectionString))
                using (SqlCommand cmd = new SqlCommand("GetAllShippings", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            ShippingList.Add(new clsShippingDTO(
                                reader.GetInt32(reader.GetOrdinal("ShippingID")),
                                reader.GetInt32(reader.GetOrdinal("ShippingCompanyID")),
                                reader.GetInt32(reader.GetOrdinal("TrackingID")),
                                reader.GetInt32(reader.GetOrdinal("OrderID"))
                            ));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle or log the error
            }

            return ShippingList;
        }

        public static async Task<clsShippingDTO> GetShippingByShippingID(int ShippingID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("GetShippingByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ShippingID", ShippingID);

                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.Read())
                        {
                            return new clsShippingDTO(
                                reader.GetInt32(reader.GetOrdinal("ShippingID")),
                                reader.GetInt32(reader.GetOrdinal("ShippingCompanyID")),
                                reader.GetInt32(reader.GetOrdinal("TrackingID")),
                                reader.GetInt32(reader.GetOrdinal("OrderID"))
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
        public static async Task<clsShippingDTO> GetShippingByOrderID(int OrderID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("Select * From Shippings Where OrderID = @OrderID", connection))
                {
                    command.Parameters.AddWithValue("@OrderID", OrderID);

                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.Read())
                        {
                            return new clsShippingDTO(
                                reader.GetInt32(reader.GetOrdinal("ShippingID")),
                                reader.GetInt32(reader.GetOrdinal("ShippingCompanyID")),
                                reader.GetInt32(reader.GetOrdinal("TrackingID")),
                                reader.GetInt32(reader.GetOrdinal("OrderID"))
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

        public static async Task<int> AddShipping(clsShippingDTO Shipping)
        {
            int newId = -1;

            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("AddShipping", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ShippingCompanyID", Shipping.ShippingCompanyID);
                    command.Parameters.AddWithValue("@TrackingID", Shipping.TrackingID);
                    command.Parameters.AddWithValue("@OrderID", Shipping.OrderID);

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

        public static async Task<bool> UpdateShipping(clsShippingDTO Shipping)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("UpdateShippingByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ShippingID", Shipping.ShippingID);
                    command.Parameters.AddWithValue("@ShippingCompanyID", Shipping.ShippingCompanyID);
                    command.Parameters.AddWithValue("@TrackingID", Shipping.TrackingID);
                    command.Parameters.AddWithValue("@OrderID", Shipping.OrderID);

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

        public static async Task<bool> DeleteShipping(int ShippingID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("DeleteShippingByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ShippingID", ShippingID);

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