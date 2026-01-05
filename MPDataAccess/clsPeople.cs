using System;
using System.ComponentModel.DataAnnotations;
using System.Data;
using Microsoft.Data.SqlClient;

namespace MPDataAccess
{

    public class clsPersonDTO
    {
        [Required]
        public int PersonID { get; set; }
        public string FullName { get; set; }

        [EmailAddress(ErrorMessage = "Invalid Phone Format")]
        public string? Email { get; set; }

        [Phone(ErrorMessage = "Invalid Phone Number Format!")]
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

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


    public class clsPeople
    {


        public static async Task<List<clsPersonDTO>> GetAllPeople()
        {
            var PeopleList = new List<clsPersonDTO>();

            try { 
            using (SqlConnection conn = new SqlConnection(clsConnectionString.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("GetAllPeople", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            PeopleList.Add(new clsPersonDTO
                            (
                                reader.GetInt32(reader.GetOrdinal("PersonID")),
                                reader.GetString(reader.GetOrdinal("FullName")),
                                reader.GetString(reader.GetOrdinal("Email")),
                                reader.GetString(reader.GetOrdinal("Phone")),
                                reader.GetString(reader.GetOrdinal("Address")),
                                reader.GetString(reader.GetOrdinal("UserName")),
                                reader.GetString(reader.GetOrdinal("Password")),
                                reader.GetDateTime(reader.GetOrdinal("DateOfBirth"))
                            ));
                        }
                    }
                }



            }
            }
            catch (Exception e)
            {

            }         
            return PeopleList;

        }



        public static async Task<clsPersonDTO> GetPersonByID(int PersonID)
        {
            try { 
            using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
            using (var command = new SqlCommand("GetPersonByID", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@PersonID", PersonID);

                await connection.OpenAsync();
                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (reader.Read())
                    {
                        return new clsPersonDTO
                        (                               
                            reader.GetInt32(reader.GetOrdinal("PersonID")),                               
                            reader.GetString(reader.GetOrdinal("FullName")),                               
                            reader.GetString(reader.GetOrdinal("Email")),                              
                            reader.GetString(reader.GetOrdinal("Phone")),                               
                            reader.GetString(reader.GetOrdinal("Address")),                               
                            reader.GetString(reader.GetOrdinal("UserName")),                               
                            reader.GetString(reader.GetOrdinal("Password")),                               
                            reader.GetDateTime(reader.GetOrdinal("DateOfBirth"))
                        );
                    }
                    else
                    {
                        return null;
                    }
                }
            }
            }
            catch (Exception e)
            {

            }

            return null;
        }
        public static async Task<clsPersonDTO> GetPersonByUserNameAndPassword(string UserName,string Password)
        {
            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("GetPersonByUserNameAndPassword", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserName", UserName);
                    command.Parameters.AddWithValue("@Password", Password);

                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.Read())
                        {
                            return new clsPersonDTO
                            (
                                reader.GetInt32(reader.GetOrdinal("PersonID")),
                                reader.GetString(reader.GetOrdinal("FullName")),
                                reader.GetString(reader.GetOrdinal("Email")),
                                reader.GetString(reader.GetOrdinal("Phone")),
                                reader.GetString(reader.GetOrdinal("Address")),
                                reader.GetString(reader.GetOrdinal("UserName")),
                                reader.GetString(reader.GetOrdinal("Password")),
                                reader.GetDateTime(reader.GetOrdinal("DateOfBirth"))
                            );
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
            catch (Exception e)
            {

            }

            return null;
        }


        public static async Task<int> AddPerson(clsPersonDTO Person)
        {
            int newId = -1;

            try
            {
                using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
                using (var command = new SqlCommand("AddPerson", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@FullName", Person.FullName);
                    command.Parameters.AddWithValue("@Email", Person.Email);
                    command.Parameters.AddWithValue("@Phone", Person.Phone);
                    command.Parameters.AddWithValue("@Address", Person.Address);
                    command.Parameters.AddWithValue("@UserName", Person.UserName);
                    command.Parameters.AddWithValue("@Password", Person.Password);
                    command.Parameters.AddWithValue("@DateOfBirth", Person.DateOfBirth);

                    await connection.OpenAsync();

                    object result = await command.ExecuteScalarAsync();


                    if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    {
                        newId = insertedID;
                    }

                }
            }
            catch(Exception e)
            {

            }
            finally
            {
                

            }
            
            return newId;
        }

        public static async Task<bool> UpdatePerson(clsPersonDTO Person)
        {
            try { 
            using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
            using (var command = new SqlCommand("UpdatePersonByID", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@PersonID", Person.PersonID);
                command.Parameters.AddWithValue("@FullName", Person.FullName);
                command.Parameters.AddWithValue("@Email", Person.Email);
                command.Parameters.AddWithValue("@Phone", Person.Phone);
                command.Parameters.AddWithValue("@Address", Person.Address);
                command.Parameters.AddWithValue("@UserName", Person.UserName);
                command.Parameters.AddWithValue("@Password", Person.Password);
                command.Parameters.AddWithValue("@DateOfBirth", Person.DateOfBirth);



                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();

            }
            }
            catch (Exception e)
            {
                return false;

            }

            return true;
           
        }

        public static async Task<bool> DeletePerson(int PersonID)
        {
            int rowsAffected = -1;

            try
            { 

            using (var connection = new SqlConnection(clsConnectionString.ConnectionString))
            using (var command = new SqlCommand("DeletePersonByID", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@PersonID", PersonID);

                await connection.OpenAsync();

                rowsAffected = Convert.ToInt32(await command.ExecuteNonQueryAsync());

                
            }
            }
            catch (Exception e)
            {

            }

            return (rowsAffected != -1);
        }


    }



}
