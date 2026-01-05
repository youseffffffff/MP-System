using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace MPUI.AllDTOs
{
    public class clsShipping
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

        public static HttpClient httpClient => clsURL.httpClient("Shippings");

        public static async Task<List<clsShippingDTO>> GetAllShippings()
        {
            try
            {
                var response = await httpClient.GetAsync("GetAllShippings");

                if (response.IsSuccessStatusCode)
                {
                    var Shippings = await response.Content.ReadFromJsonAsync<List<clsShippingDTO>>();
                    if (Shippings != null && Shippings.Count > 0)
                        return Shippings;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsShippingDTO> GetShippingByID(int id)
        {
            try
            {
                var response = await httpClient.GetAsync($"GetShippingByID/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var Shipping = await response.Content.ReadFromJsonAsync<clsShippingDTO>();
                    if (Shipping != null)
                        return Shipping;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsShippingDTO> AddShipping(clsShippingDTO newShipping)
        {
            try
            {
                var response = await httpClient.PostAsJsonAsync($"AddShipping/{newShipping}", newShipping);

                if (response.IsSuccessStatusCode)
                {
                    var Shipping = await response.Content.ReadFromJsonAsync<clsShippingDTO>();
                    if (Shipping != null)
                        return Shipping;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<bool> DeleteShipping(int id)
        {
            try
            {
                var response = await httpClient.DeleteAsync($"DeleteShippingByID/{id}");

                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (Exception) { }

            return false;
        }

        public static async Task<bool> UpdateShipping(clsShippingDTO updatedShipping)
        {
            try
            {
                var response = await httpClient.PutAsJsonAsync($"UpdateShippingByID/{updatedShipping}", updatedShipping);

                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (Exception) { }

            return false;
        }
    }
}