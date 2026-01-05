using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Dynamic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MPUI.AllDTOs
{
    public class clsImage
    {
        public class clsImageDTO
        {
            public int ImageID { get; set; }
            public string ImageLink { get; set; }
            public int ImageOrder { get; set; }
            public int ProductID { get; set; }

            public clsImageDTO(int imageID, string imagelink, int productID, int imageOrder)
            {
                this.ImageID = imageID;
                this.ImageLink = imagelink;
                this.ProductID = productID;
                this.ImageOrder = imageOrder;
            }
        }

        private static async Task<Image> GetImageFromUrl(string url)
        {
            if (string.IsNullOrEmpty(url))
                return null;

            try
            {
                using (WebClient client = new WebClient())
                {
                    byte[] imageBytes = client.DownloadData(url);
                    string contentType = client.ResponseHeaders["Content-Type"];
                    if (string.IsNullOrEmpty(contentType) || !contentType.StartsWith("image"))
                    {
                        throw new InvalidOperationException("Content is not an image.");
                    }

                    using (MemoryStream ms = new MemoryStream(imageBytes))
                    {
                        return Image.FromStream(ms);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
        private static async Task<Image> GetImageFromUri(string uri)
        {
            if (string.IsNullOrEmpty(uri)) return null;

            try
            {
                using (HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(5) })
                {
                    var response = await client.GetAsync(uri);
                    response.EnsureSuccessStatusCode();

                    var contentType = response.Content.Headers.ContentType?.MediaType;
                    if (contentType == null || !contentType.StartsWith("image"))
                        return null;

                    var imageBytes = await response.Content.ReadAsByteArrayAsync();
                    using (var ms = new MemoryStream(imageBytes))
                    {
                        return Image.FromStream(ms);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
        private static async Task<Image> GetImageFromFile(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
                return null;

            try
            {
                return Image.FromFile(path);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
        public static async Task<Image> GetImageByLink(string ImageLink)
        {
            Image Response = null;

            try
            {
                Response = await clsImage.GetImageFromFile(ImageLink);
                if (Response != null) return Response;

                else
                {
                    Response = await clsImage.GetImageFromUri(ImageLink);
                    if (Response != null) return Response;

                    else
                    {
                        Response = await clsImage.GetImageFromUrl(ImageLink);
                        if (Response != null) return Response;

                        else
                        {
                            return null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            return Response;
        }

        public static async Task<Image> GetFirstImageForProduct(int ProductID)
        {
            List<clsImage.clsImageDTO> response = null;
            Image img = null;
            try
            {
                response = await clsImage.GetAllImagesForProduct(ProductID);

                if (response != null)
                {
                    img = await clsImage.GetImageByLink(response.FirstOrDefault().ImageLink);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return null;
            }
            return img;
        }
        public static async Task<List<Image>> GetProductImages(int ProductID)
        {
            List<Image> Images = new List<Image>();

            try
            {
                var response = await clsImage.GetAllImagesForProduct(ProductID);
                if (response is not null)
                {
                    foreach (var image in response)
                    {
                        Image img = await clsImage.GetImageByLink(image.ImageLink);
                        Images.Add(img);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            return Images;
        }

        public static HttpClient httpClient => clsURL.httpClient("Images");
        public static async Task<List<clsImageDTO>> GetAllImages()
        {
            try
            {
                var response = await httpClient.GetAsync("GetAllImages");

                if (response.IsSuccessStatusCode)
                {
                    var Images = await response.Content.ReadFromJsonAsync<List<clsImageDTO>>();
                    if (Images != null && Images.Count > 0)
                        return Images;
                }
            }
            catch (Exception) { }

            return null;
        }
        public static async Task<List<clsImageDTO>> GetAllImagesForProduct(int ProductID)
        {
            try
            {
                var response = await httpClient.GetAsync($"GetAllImagesForProduct/{ProductID}");

                if (response.IsSuccessStatusCode)
                {
                    var Images = await response.Content.ReadFromJsonAsync<List<clsImageDTO>>();
                    if (Images != null && Images.Count > 0)
                        return Images;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsImageDTO> GetImageByID(int id)
        {
            try
            {
                var response = await httpClient.GetAsync($"GetImageByID/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var Image = await response.Content.ReadFromJsonAsync<clsImageDTO>();
                    if (Image != null)
                        return Image;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsImageDTO> AddImage(clsImageDTO newImage)
        {
            try
            {
                var response = await httpClient.PostAsJsonAsync($"AddImage/{newImage}", newImage);

                if (response.IsSuccessStatusCode)
                {
                    var Image = await response.Content.ReadFromJsonAsync<clsImageDTO>();
                    if (Image != null)
                        return Image;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<bool> DeleteImage(int id)
        {
            try
            {
                var response = await httpClient.DeleteAsync($"DeleteImageByID/{id}");

                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (Exception) { }

            return false;
        }
        public static async Task<bool> DeleteAllImagesForProduct(int id)
        {
            try
            {
                var response = await httpClient.DeleteAsync($"DeleteAllImagesForProduct/{id}");

                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (Exception) { }

            return false;
        }

        public static async Task<bool> UpdateImage(clsImageDTO updatedImage)
        {
            try
            {
                var response = await httpClient.PutAsJsonAsync($"UpdateImageByID/{updatedImage}", updatedImage);

                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (Exception) { }

            return false;
        }
    }
}