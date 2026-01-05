using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace MPUI.AllDTOs
{
    public class clsShippingCompany
    {
        public class clsShippingCompanyDTO
        {
            public int ShippingCompanyID { get; set; }
            public string CompanyName { get; set; }
            public string ContactNumber { get; set; }

            public clsShippingCompanyDTO(int shippingCompanyID, string companyName, string contactNumber)
            {
                this.ShippingCompanyID = shippingCompanyID;
                this.CompanyName = companyName;
                this.ContactNumber = contactNumber;
            }
        }


        public static HttpClient httpClient => clsURL.httpClient("ShippingCompanies");

        public static async Task<List<clsShippingCompanyDTO>> GetAllShippingCompanies()
        {
            try
            {
                var response = await httpClient.GetAsync("GetAllShippingCompanies");

                if (response.IsSuccessStatusCode)
                {
                    var Companies = await response.Content.ReadFromJsonAsync<List<clsShippingCompanyDTO>>();
                    if (Companies != null && Companies.Count > 0)
                        return Companies;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsShippingCompanyDTO> GetShippingCompanyByID(int id)
        {
            try
            {
                var response = await httpClient.GetAsync($"GetShippingCompanyByID/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var Company = await response.Content.ReadFromJsonAsync<clsShippingCompanyDTO>();
                    if (Company != null)
                        return Company;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsShippingCompanyDTO> GetRandomShippingCompany()
        {
            try
            {
                var response = await httpClient.GetAsync($"GetRandomShippingCompany");

                if (response.IsSuccessStatusCode)
                {
                    var Company = await response.Content.ReadFromJsonAsync<clsShippingCompanyDTO>();
                    if (Company != null)
                        return Company;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsShippingCompanyDTO> AddShippingCompany(clsShippingCompanyDTO newCompany)
        {
            try
            {
                var response = await httpClient.PostAsJsonAsync($"AddShippingCompany/{newCompany}", newCompany);

                if (response.IsSuccessStatusCode)
                {
                    var Company = await response.Content.ReadFromJsonAsync<clsShippingCompanyDTO>();
                    if (Company != null)
                        return Company;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<bool> DeleteShippingCompany(int id)
        {
            try
            {
                var response = await httpClient.DeleteAsync($"DeleteShippingCompanyByID/{id}");

                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (Exception) { }

            return false;
        }

        public static async Task<bool> UpdateShippingCompany(clsShippingCompanyDTO updatedCompany)
        {
            try
            {
                var response = await httpClient.PutAsJsonAsync($"UpdateShippingCompanyByID/{updatedCompany}", updatedCompany);

                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (Exception) { }

            return false;
        }
    }
}