using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace MPUI.AllDTOs
{
    public class clsURL
    {



        public static HttpClient httpClient(string classname)
        {
            HttpClient httpClient = new HttpClient();

            string urlString = $"http://localhost:5113/api/{classname}/";

            httpClient.BaseAddress = new Uri(urlString);

            return httpClient;
        }

    }
}
