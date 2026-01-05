using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace MPDataAccess
{
    public class clsReviewDTO
    {
        public int ReviewID { get; set; }
        public int Rating { get; set; }
        public string ReviewText { get; set; }
        public int BuyerID { get; set; }
        public int ProductID { get; set; }
        public DateTime ReviewDate { get; set; }

        public clsReviewDTO(int reviewID, int rating, string reviewText, int buyerID, int productID, DateTime reviewDate)
        {
            this.ReviewID = reviewID;
            this.Rating = rating;
            this.ReviewText = reviewText;
            this.BuyerID = buyerID;
            this.ProductID = productID;
            this.ReviewDate = reviewDate;
        }
    }

    public class clsReviews
    {
        public static async Task<List<clsReviewDTO>> GetAllReviews()
        {
            var ReviewList = new List<clsReviewDTO>();

            try
            {
                using (SqlConnection conn = new SqlConnection(clsConnectionString.ConnectionString))
                using (SqlCommand cmd = new SqlCommand("GetAllReviews", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            ReviewList.Add(new clsReviewDTO(
                                reader.GetInt32(reader.GetOrdinal("ReviewID")),
                                reader.GetInt32(reader.GetOrdinal("Rating")),
                                reader.GetString(reader.GetOrdinal("ReviewText")),
                                reader.GetInt32(reader.GetOrdinal("BuyerID")),
                                reader.GetInt32(reader.GetOrdinal("ProductID")),
                                reader.GetDateTime(reader.GetOrdinal("ReviewDate"))
                            ));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle or log the error
            }

            return ReviewList;
        }

        public static async Task<List<clsReviewDTO>> GetAllReviewsForProduct(int ProductID)
        {
            var ReviewList = new List<clsReviewDTO>();

            try
            {
                using (SqlConnection conn = new SqlConnection(clsConnectionString.ConnectionString))
                using (SqlCommand cmd = new SqlCommand("Select * From Reviews Where ProductID = @ProductID", conn))
                {
                    cmd.Parameters.AddWithValue("@ProductID", ProductID);


                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            ReviewList.Add(new clsReviewDTO(
                                reader.GetInt32(reader.GetOrdinal("ReviewID")),
                                reader.GetInt32(reader.GetOrdinal("Rating")),
                                reader.GetString(reader.GetOrdinal("ReviewText")),
                                reader.GetInt32(reader.GetOrdinal("BuyerID")),
                                reader.GetInt32(reader.GetOrdinal("ProductID")),
                                reader.GetDateTime(reader.GetOrdinal("ReviewDate"))
                            ));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle or log the error
            }

            return ReviewList;
        }

        public static async Task<List<clsReviewDTO>> GetAllReviewsForBuyer(int BuyerID)
        {
            var ReviewList = new List<clsReviewDTO>();

            try
            {
                using (SqlConnection conn = new SqlConnection(clsConnectionString.ConnectionString))
                using (SqlCommand cmd = new SqlCommand("Select * From Reviews Where BuyerID = @BuyerID", conn))
                {
                    cmd.Parameters.AddWithValue("@BuyerID", BuyerID);


                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            ReviewList.Add(new clsReviewDTO(
                                reader.GetInt32(reader.GetOrdinal("ReviewID")),
                                reader.GetInt32(reader.GetOrdinal("Rating")),
                                reader.GetString(reader.GetOrdinal("ReviewText")),
                                reader.GetInt32(reader.GetOrdinal("BuyerID")),
                                reader.GetInt32(reader.GetOrdinal("ProductID")),
                                reader.GetDateTime(reader.GetOrdinal("ReviewDate"))
                            ));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle or log the error
            }

            return ReviewList;
        }

        public static async Task<clsReviewDTO> GetReviewByID(int ReviewID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("GetReviewByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ReviewID", ReviewID);

                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.Read())
                        {
                            return new clsReviewDTO(
                                reader.GetInt32(reader.GetOrdinal("ReviewID")),
                                reader.GetInt32(reader.GetOrdinal("Rating")),
                                reader.GetString(reader.GetOrdinal("ReviewText")),
                                reader.GetInt32(reader.GetOrdinal("BuyerID")),
                                reader.GetInt32(reader.GetOrdinal("ProductID")),
                                reader.GetDateTime(reader.GetOrdinal("ReviewDate"))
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

        public static async Task<int> AddReview(clsReviewDTO Review)
        {
            int newId = -1;

            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("AddReview", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;


                    command.Parameters.AddWithValue("@Rating", Review.Rating);
                    command.Parameters.AddWithValue("@ReviewText", Review.ReviewText);
                    command.Parameters.AddWithValue("@BuyerID", Review.BuyerID);
                    command.Parameters.AddWithValue("@ProductID", Review.ProductID);
                    command.Parameters.AddWithValue("@ReviewDate", Review.ReviewDate);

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

        public static async Task<bool> UpdateReview(clsReviewDTO Review)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("UpdateReviewByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ReviewID", Review.ReviewID);
                    command.Parameters.AddWithValue("@Rating", Review.Rating);
                    command.Parameters.AddWithValue("@ReviewText", Review.ReviewText);
                    command.Parameters.AddWithValue("@BuyerID", Review.BuyerID);
                    command.Parameters.AddWithValue("@ProductID", Review.ProductID);
                    command.Parameters.AddWithValue("@ReviewDate", Review.ReviewDate);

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

        public static async Task<bool> DeleteReview(int ReviewID)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("DeleteReviewByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ReviewID", ReviewID);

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