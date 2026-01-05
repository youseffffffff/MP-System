using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace MPDataAccess
{

    public enum enPaymentMethod
    {
        Cash = 1,
        BankCard = 2,
        GooglePay = 3,
        ApplePay = 4,
        PayPal = 5
    }
    public class clsPaymentDTO
    {
        public int PaymentID { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public int OrderID { get; set; }
        public enPaymentMethod PaymentMethod { get; set; }

        public clsPaymentDTO(int paymentID, decimal amount, DateTime transactionDate, int orderID, enPaymentMethod paymentMethod)
        {
            this.PaymentID = paymentID;
            this.Amount = amount;
            this.TransactionDate = transactionDate;
            this.OrderID = orderID;
            PaymentMethod = paymentMethod;
        }
    }
    public class clsPaymentMethodsDTO
    {
        public enPaymentMethod PaymentMethodID { get; set; }
        public string PaymentMethodText { get; set; }

        public clsPaymentMethodsDTO(enPaymentMethod PaymentMethodID, string PaymentMethodText)
        {
            this.PaymentMethodID = PaymentMethodID;
            this.PaymentMethodText = PaymentMethodText;
        }
    }


    public class clsPayments
    {
        public static async Task<List<clsPaymentDTO>> GetAllPayments()
        {
            var PaymentList = new List<clsPaymentDTO>();

            try
            {

                using (SqlConnection conn = new SqlConnection(clsConnectionString.ConnectionString))
                using (SqlCommand cmd = new SqlCommand("GetAllPayments", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            PaymentList.Add(new clsPaymentDTO(
                                reader.GetInt32(reader.GetOrdinal("PaymentID")),
                                reader.GetDecimal(reader.GetOrdinal("Amount")),
                                reader.GetDateTime(reader.GetOrdinal("TransactionDate")),
                                reader.GetInt32(reader.GetOrdinal("OrderID")),
                                (enPaymentMethod)reader.GetInt32(reader.GetOrdinal("PaymentMethod"))
                            ));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle or log the error
            }

            return PaymentList;
        }

        public static async Task<List<clsPaymentMethodsDTO>> GetAllPaymentMethods()
        {
            var PaymentList = new List<clsPaymentMethodsDTO>();

            try
            {

                using (SqlConnection conn = new SqlConnection(clsConnectionString.ConnectionString))
                using (SqlCommand cmd = new SqlCommand("select * From PaymentMethods", conn))
                {
                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            PaymentList.Add(new clsPaymentMethodsDTO(
                                (enPaymentMethod)reader.GetInt32(reader.GetOrdinal("PaymentMethodID")),
                                reader.GetString(reader.GetOrdinal("PaymentMethodText"))
                            ));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle or log the error
            }

            return PaymentList;
        }

        public static async Task<clsPaymentDTO> GetPaymentByID(int PaymentID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("GetPaymentByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@PaymentID", PaymentID);

                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.Read())
                        {
                            return new clsPaymentDTO(
                                reader.GetInt32(reader.GetOrdinal("PaymentID")),
                                reader.GetDecimal(reader.GetOrdinal("Amount")),
                                reader.GetDateTime(reader.GetOrdinal("TransactionDate")),
                                reader.GetInt32(reader.GetOrdinal("OrderID")),
                                (enPaymentMethod)reader.GetInt32(reader.GetOrdinal("PaymentMethod"))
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

        public static async Task<int> AddPayment(clsPaymentDTO Payment)
        {
            int newId = -1;

            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("AddPayment", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@Amount", Payment.Amount);
                    command.Parameters.AddWithValue("@TransactionDate", Payment.TransactionDate);
                    command.Parameters.AddWithValue("@OrderID", Payment.OrderID);
                    command.Parameters.AddWithValue("@PaymentMethod", (int)Payment.PaymentMethod);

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

        public static async Task<bool> UpdatePayment(clsPaymentDTO Payment)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("UpdatePaymentByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@PaymentID", Payment.PaymentID);
                    command.Parameters.AddWithValue("@Amount", Payment.Amount);
                    command.Parameters.AddWithValue("@TransactionDate", Payment.TransactionDate);
                    command.Parameters.AddWithValue("@OrderID", Payment.OrderID);
                    command.Parameters.AddWithValue("@PaymentMethod", (int)Payment.PaymentMethod);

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

        public static async Task<bool> DeletePayment(int PaymentID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("DeletePaymentByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@PaymentID", PaymentID);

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