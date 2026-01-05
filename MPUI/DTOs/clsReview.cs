using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace MPUI.AllDTOs
{
    public class clsReview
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

        public static HttpClient httpClient => clsURL.httpClient("Reviews");

        public static async Task<List<clsReviewDTO>> GetAllReviews()
        {
            try
            {
                var response = await httpClient.GetAsync("GetAllReviews");

                if (response.IsSuccessStatusCode)
                {
                    var Reviews = await response.Content.ReadFromJsonAsync<List<clsReviewDTO>>();
                    if (Reviews != null && Reviews.Count > 0)
                        return Reviews;
                }
            }
            catch (Exception) { }

            return null;
        }
        public static async Task<List<clsReviewDTO>> GetAllReviewsForProduct(int ProductID)
        {
            try
            {
                var response = await httpClient.GetAsync($"GetAllReviewsForProduct/{ProductID}");

                if (response.IsSuccessStatusCode)
                {
                    var Reviews = await response.Content.ReadFromJsonAsync<List<clsReviewDTO>>();
                    if (Reviews != null && Reviews.Count > 0)
                        return Reviews;
                }
            }
            catch (Exception) { }

            return null;
        }
        public static async Task<List<clsReviewDTO>> GetAllReviewsForBuyer(int BuyerID)
        {
            try
            {
                var response = await httpClient.GetAsync($"GetAllReviewsForBuyer/{BuyerID}");

                if (response.IsSuccessStatusCode)
                {
                    var Reviews = await response.Content.ReadFromJsonAsync<List<clsReviewDTO>>();
                    if (Reviews != null && Reviews.Count > 0)
                        return Reviews;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsReviewDTO> GetReviewByID(int id)
        {
            try
            {
                var response = await httpClient.GetAsync($"GetReviewByID/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var Review = await response.Content.ReadFromJsonAsync<clsReviewDTO>();
                    if (Review != null)
                        return Review;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsReviewDTO> AddReview(clsReviewDTO newReview)
        {
            try
            {
                var response = await httpClient.PostAsJsonAsync($"AddReview/{newReview}", newReview);

                if (response.IsSuccessStatusCode)
                {
                    var Review = await response.Content.ReadFromJsonAsync<clsReviewDTO>();
                    if (Review != null)
                        return Review;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<bool> DeleteReview(int id)
        {
            try
            {
                var response = await httpClient.DeleteAsync($"DeleteReviewByID/{id}");

                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (Exception) { }

            return false;
        }

        public static async Task<bool> UpdateReview(clsReviewDTO updatedReview)
        {
            try
            {
                var response = await httpClient.PutAsJsonAsync($"UpdateReviewByID/{updatedReview}", updatedReview);

                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (Exception) { }

            return false;
        }
    }
}