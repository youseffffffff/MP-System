using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace MPUI.AllDTOs
{
    public class clsPerson
    {
        public class clsPersonDTO
        {
            public int PersonID { get; set; }
            public string FullName { get; set; }
            public string Email { get; set; }
            public string Phone { get; set; }
            public string Address { get; set; }
            public string UserName { get; set; }
            public string Password { get; set; }
            public DateTime DateOfBirth { get; set; }

            public clsPersonDTO()
            {

            }
            public clsPersonDTO(int personID, string fullName, string email, string phone, string address, string userName, string password, DateTime dateOfBirth)
            {
                this.PersonID = personID;
                this.FullName = fullName;
                this.Email = email;
                this.Phone = phone;
                this.Address = address;
                this.UserName = userName;
                this.Password = password;
                this.DateOfBirth = dateOfBirth;
            }
        }

        public static HttpClient httpClient => clsURL.httpClient("People");
        


        public static async Task<List<clsPersonDTO>> GetAllPeople()
        {
            try
            {
                var response = await httpClient.GetAsync("GetAllPeople");

                if (response.IsSuccessStatusCode)
                {
                    List<clsPersonDTO> People = await response.Content.ReadFromJsonAsync<List<clsPersonDTO>>();

                    if (People != null && People.Count > 0)
                    {
                        return People;
                    }
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    
                }
            }
            catch (Exception ex)
            {
                
            }

            return null;
        }
        public static async Task<clsPersonDTO> GetPersonByID(int id)
        {
            try
            {

                var response = await httpClient.GetAsync($"GetPersonByID/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var Person = await response.Content.ReadFromJsonAsync<clsPersonDTO>();
                    if (Person != null)
                    {
                        return Person;
                    }
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {

                }
            }
            catch (Exception ex)
            {

            }
            return null;
        }
        public static async Task<clsPersonDTO> GetPersonByUserNameAndPassword(string UserName, string Password)
        {
            try
            {

                var response = await httpClient.GetAsync($"GetPersonByUserNameAndPassword/{UserName}/{Password}");

                if (response.IsSuccessStatusCode)
                {
                    var Person = await response.Content.ReadFromJsonAsync<clsPersonDTO>();
                    if (Person != null)
                    {
                        return Person;
                    }
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {

                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {

                }
            }
            catch (Exception ex)
            {

            }
            return null;
        }
        public static async Task<clsPersonDTO> AddPerson(clsPersonDTO newPerson)
        {
            try
            {


                var response = await httpClient.PostAsJsonAsync($"AddPerson/{newPerson}", newPerson);

                if (response.IsSuccessStatusCode)
                {
                    var Person = await response.Content.ReadFromJsonAsync<clsPersonDTO>();

                    if (Person != null)
                    {
                        return Person;
                    }
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                }
            }
            catch (Exception ex)
            {
            }

            return null;
        }
        public static async Task<bool> DeletePerson(int id)
        {
            try
            {

                var response = await httpClient.DeleteAsync($"DeletePersonByID/{id}");

                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                }
            }
            catch (Exception ex)
            {
            }

            return false;
        }
        public static async Task<bool> UpdatePerson(clsPersonDTO updatedPerson)
        {
            try
            {

                var response = await httpClient.PutAsJsonAsync($"UpdatePersonByID/{updatedPerson}", updatedPerson);

                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                }
            }
            catch (Exception ex)
            {
            }
            return false;
        }

        public static bool IsValidEmail(string Email)
        {

            if (!Email.Contains("@") || !Email.Contains(".com") || Email[0] == '@' || Email[Email.Length - 1] == '@') return false;

            byte @Numbers = 0, ComNumbers = 0;
            bool IsReachedToAt = false;

            for (int i = 0; i < Email.Length; i++)
            {

                if (Email[i] == '.' && !IsReachedToAt) return false;

                if (Email[i] == '@')
                {

                    IsReachedToAt = true;
                    @Numbers++;
                }
                if (Email[i] == '.') ComNumbers++;

                if (Email[i] == '@' && i + 1 < Email.Length && Email[i + 1] == '.') return false;
                if (@Numbers > 1 || ComNumbers > 1) return false;

            }

            return true;
        }


    }
}
