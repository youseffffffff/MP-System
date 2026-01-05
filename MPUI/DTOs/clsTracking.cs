using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace MPUI.AllDTOs
{
    public class clsTracking
    {
        public class clsTrackingDTO
        {
            public int TrackingID { get; set; }
            public DateTime EstimatedDeliveryDate { get; set; }
            public DateTime? ActualDeliveryDate { get; set; }
            public int Status { get; set; }

            public clsTrackingDTO(int trackingID, DateTime estimatedDeliveryDate, DateTime? actualDeliveryDate, int status)
            {
                this.TrackingID = trackingID;
                this.EstimatedDeliveryDate = estimatedDeliveryDate;
                this.ActualDeliveryDate = actualDeliveryDate;
                this.Status = status;
            }
        }

        public enum enStatus
        {
            Processing = 1, OutForDelivery = 2, Delivered = 3, ReturnToSender = 4,
            OnHold = 5, Delayed = 6, Lost = 7
        };

        public static HttpClient httpClient => clsURL.httpClient("Trackings");

        public static async Task<List<clsTrackingDTO>> GetAllTrackings()
        {
            try
            {
                var response = await httpClient.GetAsync("GetAllTrackings");

                if (response.IsSuccessStatusCode)
                {
                    var Trackings = await response.Content.ReadFromJsonAsync<List<clsTrackingDTO>>();
                    if (Trackings != null && Trackings.Count > 0)
                        return Trackings;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsTrackingDTO> GetTrackingByID(int id)
        {
            try
            {
                var response = await httpClient.GetAsync($"GetTrackingByID/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var Tracking = await response.Content.ReadFromJsonAsync<clsTrackingDTO>();
                    if (Tracking != null)
                        return Tracking;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsTrackingDTO> AddTracking(clsTrackingDTO newTracking)
        {
            try
            {
                var response = await httpClient.PostAsJsonAsync($"AddTracking/{newTracking}", newTracking);

                if (response.IsSuccessStatusCode)
                {
                    var Tracking = await response.Content.ReadFromJsonAsync<clsTrackingDTO>();
                    if (Tracking != null)
                        return Tracking;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<bool> DeleteTracking(int id)
        {
            try
            {
                var response = await httpClient.DeleteAsync($"DeleteTrackingByID/{id}");

                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (Exception) { }

            return false;
        }

        public static async Task<bool> UpdateTracking(clsTrackingDTO updatedTracking)
        {
            try
            {
                var response = await httpClient.PutAsJsonAsync($"UpdateTrackingByID/{updatedTracking}", updatedTracking);

                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (Exception) { }

            return false;
        }
    }
}