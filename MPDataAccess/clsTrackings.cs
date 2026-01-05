using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace MPDataAccess
{
    public class clsTrackingDTO
    {
        public int TrackingID { get; set; }
        public DateTime EstimatedDeliveryDate { get; set; }
        public DateTime? ActualDeliveryDate { get; set; }
        public int Status { get; set; }

        public clsTrackingDTO(int trackingID, DateTime estimatedDeliveryDate, DateTime? actualDeliveryDate, int status)
        {
            this.TrackingID = trackingID;
            this.EstimatedDeliveryDate = estimatedDeliveryDate;
            this.ActualDeliveryDate = actualDeliveryDate;
            this.Status = status;
        }
    }
    public class clsTrackings
    {
        public static async Task<List<clsTrackingDTO>> GetAllTrackings()
        {
            var TrackingList = new List<clsTrackingDTO>();

            try
            {
                using (SqlConnection conn = new SqlConnection(clsConnectionString.ConnectionString))
                using (SqlCommand cmd = new SqlCommand("GetAllTrackings", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            TrackingList.Add(new clsTrackingDTO(
                                reader.GetInt32(reader.GetOrdinal("TrackingID")),
                                reader.GetDateTime(reader.GetOrdinal("EstimatedDeliveryDate")),
                                reader.GetDateTime(reader.GetOrdinal("ActualDeliveryDate")),
                                reader.GetInt32(reader.GetOrdinal("Status"))
                            ));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle or log the error
            }

            return TrackingList;
        }

        public static async Task<clsTrackingDTO> GetTrackingByID(int TrackingID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("GetTrackingByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@TrackingID", TrackingID);

                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.Read())
                        {
                            return new clsTrackingDTO(
                                reader.GetInt32(reader.GetOrdinal("TrackingID")),
                                reader.GetDateTime(reader.GetOrdinal("EstimatedDeliveryDate")),
                                reader.GetDateTime(reader.GetOrdinal("ActualDeliveryDate")),
                                reader.GetInt32(reader.GetOrdinal("Status"))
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

        public static async Task<int> AddTracking(clsTrackingDTO Tracking)
        {
            int newId = -1;

            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("AddTracking", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@EstimatedDeliveryDate", Tracking.EstimatedDeliveryDate);
                    command.Parameters.AddWithValue("@ActualDeliveryDate", Tracking.ActualDeliveryDate is null ? DBNull.Value : Tracking.ActualDeliveryDate is null);
                    command.Parameters.AddWithValue("@Status", Tracking.Status);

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

        public static async Task<bool> UpdateTracking(clsTrackingDTO Tracking)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("UpdateTrackingByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@TrackingID", Tracking.TrackingID);
                    command.Parameters.AddWithValue("@EstimatedDeliveryDate", Tracking.EstimatedDeliveryDate);
                    command.Parameters.AddWithValue("@ActualDeliveryDate", Tracking.ActualDeliveryDate);
                    command.Parameters.AddWithValue("@Status", Tracking.Status);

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

        public static async Task<bool> DeleteTracking(int TrackingID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("DeleteTrackingByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@TrackingID", TrackingID);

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