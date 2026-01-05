using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace MPUI.AllDTOs
{
    public class clsProductCategory
    {
        public class clsProductCategoryDTO
        {
            public int CategoryID { get; set; }
            public string CategoryName { get; set; }

            public clsProductCategoryDTO(int categoryID, string categoryName)
            {
                this.CategoryID = categoryID;
                this.CategoryName = categoryName;
            }
        }


        public static HttpClient httpClient => clsURL.httpClient("ProductCategories");

        public static async Task<List<clsProductCategoryDTO>> GetAllProductCategories()
        {
            try
            {
                var response = await httpClient.GetAsync("GetAllProductCategories");

                if (response.IsSuccessStatusCode)
                {
                    var Categories = await response.Content.ReadFromJsonAsync<List<clsProductCategoryDTO>>();
                    if (Categories != null && Categories.Count > 0)
                        return Categories;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsProductCategoryDTO> GetProductCategoryByID(int id)
        {
            try
            {
                var response = await httpClient.GetAsync($"GetProductCategoryByID/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var Category = await response.Content.ReadFromJsonAsync<clsProductCategoryDTO>();
                    if (Category != null)
                        return Category;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsProductCategoryDTO> AddProductCategory(clsProductCategoryDTO newCategory)
        {
            try
            {
                var response = await httpClient.PostAsJsonAsync($"AddProductCategory/{newCategory}", newCategory);

                if (response.IsSuccessStatusCode)
                {
                    var Category = await response.Content.ReadFromJsonAsync<clsProductCategoryDTO>();
                    if (Category != null)
                        return Category;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<bool> DeleteProductCategory(int id)
        {
            try
            {
                var response = await httpClient.DeleteAsync($"DeleteProductCategoryByID/{id}");

                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (Exception) { }

            return false;
        }

        public static async Task<bool> UpdateProductCategory(clsProductCategoryDTO updatedCategory)
        {
            try
            {
                var response = await httpClient.PutAsJsonAsync($"UpdateProductCategoryByID/{updatedCategory}", updatedCategory);

                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (Exception) { }

            return false;
        }
    }
}