using System;
using System.Collections.Generic;
using System.Data;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace MPDataAccess
{


    public enum enStatus
    {
        Pending = 1, Processing = 2, Shipped = 3, Delivered = 4,
        Cancelled = 5, Refunded = 6
    };

    public class clsOrderDTO
    {
        public int OrderID { get; set; }
        public int BuyerID { get; set; }
        public DateTime OrderDate { get; set; }
        public double TotalAmount { get; set; }
        public enStatus Status { get; set; }

        public clsOrderDTO(int orderID, int buyerID, DateTime orderDate, double totalAmount, enStatus status)
        {
            this.OrderID = orderID;
            this.BuyerID = buyerID;
            this.OrderDate = orderDate;
            this.TotalAmount = totalAmount;
            this.Status = status;
        }
    }

    public class clsOrderStatusDTO
    {
        public int OrderStatusID { get; set; }
        public string OrderStatusName { get; set; }

        public clsOrderStatusDTO(int OrderStatusID, string OrderStatusName)
        {
            this.OrderStatusID = OrderStatusID;
            this.OrderStatusName = OrderStatusName;
        }
    }

    public class clsOrders
    {
        public static async Task<List<clsOrderDTO>> GetAllOrders()
        {
            var OrderList = new List<clsOrderDTO>();

            try
            {
                using (SqlConnection conn = new SqlConnection(clsConnectionString.ConnectionString))
                using (SqlCommand cmd = new SqlCommand("GetAllOrders", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            OrderList.Add(new clsOrderDTO(
                                reader.GetInt32(reader.GetOrdinal("OrderID")),
                                reader.GetInt32(reader.GetOrdinal("BuyerID")),
                                reader.GetDateTime(reader.GetOrdinal("OrderDate")),
                                reader.GetDouble(reader.GetOrdinal("TotalAmount")),
                                (enStatus)reader.GetInt32(reader.GetOrdinal("Status"))
                            ));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle or log the error
            }

            return OrderList;
        }
        public static async Task<List<clsOrderDTO>> GetAllOrdersOfBuyer(int BuyerID)    
        {
            var OrderList = new List<clsOrderDTO>();

            try
            {
                using (SqlConnection conn = new SqlConnection(clsConnectionString.ConnectionString))
                using (SqlCommand cmd = new SqlCommand("Select * From Orders Where BuyerID = @BuyerID", conn))
                {
                    cmd.Parameters.AddWithValue("@BuyerID", BuyerID);
                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            OrderList.Add(new clsOrderDTO(
                                reader.GetInt32(reader.GetOrdinal("OrderID")),
                                reader.GetInt32(reader.GetOrdinal("BuyerID")),
                                reader.GetDateTime(reader.GetOrdinal("OrderDate")),
                                reader.GetDouble(reader.GetOrdinal("TotalAmount")),
                                (enStatus)reader.GetInt32(reader.GetOrdinal("Status"))
                            ));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle or log the error
            }

            return OrderList;
        }
        public static async Task<clsOrderStatusDTO> GetOrderStatusByID(int OrderStatusID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("Select * From OrderStatus Where OrderStatusID = @OrderStatusID", connection))
                {
                    command.Parameters.AddWithValue("@OrderStatusID", OrderStatusID);

                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.Read())
                        {
                            return new clsOrderStatusDTO(
                                reader.GetInt32(reader.GetOrdinal("OrderStatusID")),
                                reader.GetString(reader.GetOrdinal("OrderStatusName"))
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
        public static async Task<clsOrderDTO> GetOrderByID(int OrderID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("GetOrderByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@OrderID", OrderID);

                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.Read())
                        {
                            return new clsOrderDTO(
                                reader.GetInt32(reader.GetOrdinal("OrderID")),
                                reader.GetInt32(reader.GetOrdinal("BuyerID")),
                                reader.GetDateTime(reader.GetOrdinal("OrderDate")),
                                reader.GetDouble(reader.GetOrdinal("TotalAmount")),
                                (enStatus)reader.GetInt32(reader.GetOrdinal("Status"))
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
        public static async Task<clsOrderDTO> GetPendingOrderByBuyerID(int BuyerID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("Select * From Orders Where BuyerID = @BuyerID And Status = 1", connection))
                {
                    command.Parameters.AddWithValue("@BuyerID", BuyerID);

                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.Read())
                        {
                            return new clsOrderDTO(
                                reader.GetInt32(reader.GetOrdinal("OrderID")),
                                reader.GetInt32(reader.GetOrdinal("BuyerID")),
                                reader.GetDateTime(reader.GetOrdinal("OrderDate")),
                                reader.GetDouble(reader.GetOrdinal("TotalAmount")),
                                (enStatus)reader.GetInt32(reader.GetOrdinal("Status"))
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

        public static async Task<int> AddOrder(clsOrderDTO Order)
        {
            int newId = -1;
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("AddOrder", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@BuyerID", Order.BuyerID);
                    command.Parameters.AddWithValue("@OrderDate", Order.OrderDate);
                    command.Parameters.AddWithValue("@TotalAmount", Order.TotalAmount);
                    command.Parameters.AddWithValue("@Status", (int)Order.Status);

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
        public static async Task<bool> UpdateOrder(clsOrderDTO Order)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("UpdateOrderByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@OrderID", Order.OrderID);
                    command.Parameters.AddWithValue("@BuyerID", Order.BuyerID);
                    command.Parameters.AddWithValue("@OrderDate", Order.OrderDate);
                    command.Parameters.AddWithValue("@TotalAmount", Order.TotalAmount);
                    command.Parameters.AddWithValue("@Status", (int)Order.Status);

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
        public static async Task<bool> DeleteOrder(int OrderID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("DeleteOrderByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@OrderID", OrderID);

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