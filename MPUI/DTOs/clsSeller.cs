using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace MPUI.AllDTOs
{
    public class clsSeller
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

            public clsSellerDTO()
            {

            }

        }


        public static HttpClient httpClient => clsURL.httpClient("Sellers");

        public static async Task<List<clsSellerDTO>> GetAllSellers()
        {
            try
            {
                var response = await httpClient.GetAsync("GetAllSellers");

                if (response.IsSuccessStatusCode)
                {
                    var Sellers = await response.Content.ReadFromJsonAsync<List<clsSellerDTO>>();
                    if (Sellers != null && Sellers.Count > 0)
                        return Sellers;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsSellerDTO> GetSellerByID(int id)
        {
            try
            {
                var response = await httpClient.GetAsync($"GetSellerByID/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var Seller = await response.Content.ReadFromJsonAsync<clsSellerDTO>();
                    if (Seller != null)
                        return Seller;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsSellerDTO> GetSellerByUserNameAndPassword(string UserName, string Password)
        {
            try
            {
                var response = await httpClient.GetAsync($"GetSellerByUserNameAndPassword/{UserName}/{Password}");

                if (response.IsSuccessStatusCode)
                {
                    var Seller = await response.Content.ReadFromJsonAsync<clsSellerDTO>();
                    if (Seller != null)
                        return Seller;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsSellerDTO> AddSeller(clsSellerDTO newSeller)
        {
            try
            {
                var response = await httpClient.PostAsJsonAsync($"AddSeller/{newSeller}", newSeller);

                if (response.IsSuccessStatusCode)
                {
                    var Seller = await response.Content.ReadFromJsonAsync<clsSellerDTO>();
                    if (Seller != null)
                        return Seller;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<bool> DeleteSeller(int id)
        {
            try
            {
                var response = await httpClient.DeleteAsync($"DeleteSellerByID/{id}");

                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (Exception) { }

            return false;
        }

        public static async Task<bool> UpdateSeller(clsSellerDTO updatedSeller)
        {
            try
            {
                var response = await httpClient.PutAsJsonAsync($"UpdateSellerByID/{updatedSeller}", updatedSeller);

                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (Exception) { }

            return false;
        }
    }
}