using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace MPUI.AllDTOs
{
    public class clsProductItem
    {
        public class clsProductItemDTO
        {
            public int ProductItemID { get; set; }
            public int Quantity { get; set; }
            public double Price { get; set; }
            public double TotalItemsPrice { get; set; }
            public int ProductID { get; set; }
            public int OrderID { get; set; }

            public clsProductItemDTO(int productItemID, int quantity, double price, int productID, int orderID, double totalItemsPrice)
            {
                this.ProductItemID = productItemID;
                this.Quantity = quantity;
                this.Price = price;
                this.ProductID = productID;
                this.OrderID = orderID;
                this.TotalItemsPrice = totalItemsPrice;
            }
        }

        public static HttpClient httpClient => clsURL.httpClient("ProductItems");


        //GetAllProductItemsByOrderID
        public static async Task<List<clsProductItemDTO>> GetAllProductItems()
        {
            try
            {
                var response = await httpClient.GetAsync("GetAllProductItems");

                if (response.IsSuccessStatusCode)
                {
                    var Items = await response.Content.ReadFromJsonAsync<List<clsProductItemDTO>>();
                    if (Items != null && Items.Count > 0)
                        return Items;
                }
            }
            catch (Exception) { }

            return null;
        }
        public static async Task<List<clsProductItemDTO>> GetAllProductItemsByOrderID(int OrderID)
        {
            try
            {
                var response = await httpClient.GetAsync($"GetAllProductItemsByOrderID/{OrderID}");

                if (response.IsSuccessStatusCode)
                {
                    var Items = await response.Content.ReadFromJsonAsync<List<clsProductItemDTO>>();
                    if (Items != null && Items.Count > 0)
                        return Items;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsProductItemDTO> GetProductItemByID(int id)
        {
            try
            {
                var response = await httpClient.GetAsync($"GetProductItemByID/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var Item = await response.Content.ReadFromJsonAsync<clsProductItemDTO>();
                    if (Item != null)
                        return Item;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsProductItemDTO> AddProductItem(clsProductItemDTO newItem)
        {
            try
            {
                var response = await httpClient.PostAsJsonAsync($"AddProductItem/{newItem}", newItem);

                if (response.IsSuccessStatusCode)
                {
                    var Item = await response.Content.ReadFromJsonAsync<clsProductItemDTO>();
                    if (Item != null)
                        return Item;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<bool> DeleteProductItem(int id)
        {
            try
            {
                var response = await httpClient.DeleteAsync($"DeleteProductItemByID/{id}");

                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (Exception) { }

            return false;
        }

        public static async Task<bool> UpdateProductItem(clsProductItemDTO updatedItem)
        {
            try
            {
                var response = await httpClient.PutAsJsonAsync($"UpdateProductItemByID/{updatedItem}", updatedItem);

                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (Exception) { }

            return false;
        }
    }
}