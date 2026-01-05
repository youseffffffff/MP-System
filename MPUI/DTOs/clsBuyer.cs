using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace MPUI.AllDTOs
{
    public class clsBuyer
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
            public clsBuyerDTO()
            {

            }
        }

        public static HttpClient httpClient => clsURL.httpClient("Buyers");

        public static async Task<List<clsBuyerDTO>> GetAllBuyers()
        {
            try
            {
                var response = await httpClient.GetAsync("GetAllBuyers");

                if (response.IsSuccessStatusCode)
                {
                    var Buyers = await response.Content.ReadFromJsonAsync<List<clsBuyerDTO>>();
                    if (Buyers != null && Buyers.Count > 0)
                        return Buyers;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsBuyerDTO> GetBuyerByID(int id)
        {
            try
            {
                var response = await httpClient.GetAsync($"GetBuyerByID/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var Buyer = await response.Content.ReadFromJsonAsync<clsBuyerDTO>();
                    if (Buyer != null)
                        return Buyer;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsBuyerDTO> GetBuyerByUserNameAndPassword(string UserName, string Password)
        {
            try
            {
                var response = await httpClient.GetAsync($"GetBuyerByUserNameAndPassword/{UserName}/{Password}");

                if (response.IsSuccessStatusCode)
                {
                    var Buyer = await response.Content.ReadFromJsonAsync<clsBuyerDTO>();
                    if (Buyer != null)
                        return Buyer;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsBuyerDTO> AddBuyer(clsBuyerDTO newBuyer)
        {
            try
            {
                var response = await httpClient.PostAsJsonAsync($"AddBuyer/{newBuyer}", newBuyer);

                if (response.IsSuccessStatusCode)
                {
                    var Buyer = await response.Content.ReadFromJsonAsync<clsBuyerDTO>();
                    if (Buyer != null)
                        return Buyer;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<bool> DeleteBuyer(int id)
        {
            try
            {
                var response = await httpClient.DeleteAsync($"DeleteBuyerByID/{id}");

                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (Exception) { }

            return false;
        }

        public static async Task<bool> UpdateBuyer(clsBuyerDTO updatedBuyer)
        {
            try
            {
                var response = await httpClient.PutAsJsonAsync($"UpdateBuyerByID/{updatedBuyer}", updatedBuyer);

                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (Exception) { }

            return false;
        }
    }
}