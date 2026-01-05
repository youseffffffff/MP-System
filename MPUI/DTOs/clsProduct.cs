using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace MPUI.AllDTOs
{
    public class clsProduct
    {
        public class clsProductDTO
        {
            public int ProductID { get; set; }
            public string ProductName { get; set; }
            public int QuantityInStock { get; set; }
            public string Description { get; set; }
            public decimal Price { get; set; }
            public int CategoryID { get; set; }
            public int SellerID { get; set; }

            public clsProductDTO(int productID, string productName, int QuantityInStock, string description, decimal price, int categoryID, int sellerID)
            {
                this.ProductID = productID;
                this.ProductName = productName;
                this.QuantityInStock = QuantityInStock;
                this.Description = description;
                this.Price = price;
                this.CategoryID = categoryID;
                this.SellerID = sellerID;
            }
        }

        public static HttpClient httpClient => clsURL.httpClient("Products");

        public static async Task<List<clsProductDTO>> GetAllProducts()
        {
            try
            {
                var response = await httpClient.GetAsync("GetAllProducts");

                if (response.IsSuccessStatusCode)
                {
                    var Products = await response.Content.ReadFromJsonAsync<List<clsProductDTO>>();
                    if (Products != null && Products.Count > 0)
                        return Products;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<List<clsProductDTO>> GetAllProductsOfSeller(int SellerID)
        {
            try
            {
                var response = await httpClient.GetAsync($"GetAllProductsOfSeller/{SellerID}");

                if (response.IsSuccessStatusCode)
                {
                    var Products = await response.Content.ReadFromJsonAsync<List<clsProductDTO>>();
                    if (Products != null && Products.Count > 0)
                        return Products;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsProductDTO> GetProductByID(int id)
        {
            try
            {
                var response = await httpClient.GetAsync($"GetProductByID/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var Product = await response.Content.ReadFromJsonAsync<clsProductDTO>();
                    if (Product != null)
                        return Product;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsProductDTO> AddProduct(clsProductDTO newProduct)
        {
            try
            {
                var response = await httpClient.PostAsJsonAsync($"AddProduct/{newProduct}", newProduct);

                if (response.IsSuccessStatusCode)
                {
                    var Product = await response.Content.ReadFromJsonAsync<clsProductDTO>();
                    if (Product != null)
                        return Product;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<bool> DeleteProduct(int id)
        {
            try
            {
                var response = await httpClient.DeleteAsync($"DeleteProductByID/{id}");

                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (Exception) { }

            return false;
        }

        public static async Task<bool> UpdateProduct(clsProductDTO updatedProduct)
        {
            try
            {
                var response = await httpClient.PutAsJsonAsync($"UpdateProductByID/{updatedProduct}", updatedProduct);

                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (Exception) { }

            return false;
        }
    }
}