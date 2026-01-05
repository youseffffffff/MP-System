using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace MPUI.AllDTOs
{
    public class clsPayment
    {
        public enum enPaymentMethod
        {
            Cash = 1,
            BankCard = 2,
            GooglePay = 3,
            ApplePay = 4,
            PayPal = 5
        }
        public class clsPaymentDTO
        {
            public int PaymentID { get; set; }
            public decimal Amount { get; set; }
            public DateTime TransactionDate { get; set; }
            public int OrderID { get; set; }
            public enPaymentMethod PaymentMethod { get; set; }

            public clsPaymentDTO(int paymentID, decimal amount, DateTime transactionDate, int orderID, enPaymentMethod paymentMethod)
            {
                this.PaymentID = paymentID;
                this.Amount = amount;
                this.TransactionDate = transactionDate;
                this.OrderID = orderID;
                PaymentMethod = paymentMethod;
            }
        }
        public class clsPaymentMethodsDTO
        {
            public enPaymentMethod PaymentMethodID { get; set; }
            public string PaymentMethodText { get; set; }

            public clsPaymentMethodsDTO(enPaymentMethod PaymentMethodID, string PaymentMethodText)
            {
                this.PaymentMethodID = PaymentMethodID;
                this.PaymentMethodText = PaymentMethodText;
            }
        }



        public static HttpClient httpClient => clsURL.httpClient("Payments");

        public static async Task<List<clsPaymentDTO>> GetAllPayments()
        {
            try
            {
                var response = await httpClient.GetAsync("GetAllPayments");

                if (response.IsSuccessStatusCode)
                {
                    var Payments = await response.Content.ReadFromJsonAsync<List<clsPaymentDTO>>();
                    if (Payments != null && Payments.Count > 0)
                        return Payments;
                }
            }
            catch (Exception) { }

            return null;
        }
        public static async Task<List<clsPaymentMethodsDTO>> GetAllPaymentMethods()
        {
            try
            {
                var response = await httpClient.GetAsync("GetAllPaymentMethods");

                if (response.IsSuccessStatusCode)
                {
                    var Payments = await response.Content.ReadFromJsonAsync<List<clsPaymentMethodsDTO>>();
                    if (Payments != null && Payments.Count > 0)
                        return Payments;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsPaymentDTO> GetPaymentByID(int id)
        {
            try
            {
                var response = await httpClient.GetAsync($"GetPaymentByID/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var Payment = await response.Content.ReadFromJsonAsync<clsPaymentDTO>();
                    if (Payment != null)
                        return Payment;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<clsPaymentDTO> AddPayment(clsPaymentDTO newPayment)
        {
            try
            {
                var response = await httpClient.PostAsJsonAsync($"AddPayment/{newPayment}", newPayment);

                if (response.IsSuccessStatusCode)
                {
                    var Payment = await response.Content.ReadFromJsonAsync<clsPaymentDTO>();
                    if (Payment != null)
                        return Payment;
                }
            }
            catch (Exception) { }

            return null;
        }

        public static async Task<bool> DeletePayment(int id)
        {
            try
            {
                var response = await httpClient.DeleteAsync($"DeletePaymentByID/{id}");

                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (Exception) { }

            return false;
        }

        public static async Task<bool> UpdatePayment(clsPaymentDTO updatedPayment)
        {
            try
            {
                var response = await httpClient.PutAsJsonAsync($"UpdatePaymentByID/{updatedPayment}", updatedPayment);

                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (Exception) { }

            return false;
        }
    }
}