using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MPDataAccess;

namespace MPBusiness
{
    public class clsPerson
    {

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public clsPersonDTO PersonDTO
        {
            get { return (new clsPersonDTO(this.PersonID, this.FullName, this.Email, this.Phone, this.Address,
                this.UserName, this.Password, this.DateOfBirth)); }
        }

        public int PersonID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public DateTime DateOfBirth { get; set; }


        public clsPerson(clsPersonDTO PersonDTO, enMode Mode = enMode.AddNew)
        {
            this.PersonID = PersonDTO.PersonID;
            this.FullName = PersonDTO.FullName;
            this.Email = PersonDTO.Email;
            this.Phone = PersonDTO.Phone;
            this.Address = PersonDTO.Address;
            this.UserName = PersonDTO.UserName;
            this.Password = PersonDTO.Password;
            this.DateOfBirth = PersonDTO.DateOfBirth;

            this.Mode = Mode;
        }

        private async Task<bool> _AddPerson()
        {
            clsPerson p = await clsPerson.Find(this.UserName, this.Password);
            if (p != null)
            {
                return false;
            }

            this.Password = clsPasswordSecurity.ComputeHash(this.Password);

            //call DataAccess Layer 

            this.PersonID = await clsPeople.AddPerson(PersonDTO);

            return (this.PersonID != -1);
        }


        private string IsPasswordHashed(string password)
        {
            if (this.Password != password)
            {
                this.Password = clsPasswordSecurity.ComputeHash(this.Password);
            }

            return this.Password;
        }
        private async Task<bool> _UpdatePerson()
        {

            clsPerson p = await clsPerson.Find(this.UserName, "1");


            if (p != null)
            {
                if (p.PersonID != this.PersonID)
                {
                    return false;
                }
            }
        

               
            this.Password = clsPasswordSecurity.ComputeHash(this.Password);

            


            return await clsPeople.UpdatePerson(PersonDTO);
        }


        public static async Task<List<clsPersonDTO>> GetAllPeople()
        {
            return await clsPeople.GetAllPeople();
        }


        public static async Task<clsPerson> Find(int ID)
        {

            clsPersonDTO PersonDTO = await clsPeople.GetPersonByID(ID);

            if (PersonDTO != null)
            //we return new object of that student with the right data
            {

                return new clsPerson(PersonDTO, enMode.Update);
            }
            else
                return null;
        }
        public static async Task<clsPerson> Find(string UserName, string Password)
        {

            clsPersonDTO PersonDTO = await clsPeople.GetPersonByUserNameAndPassword(UserName, clsPasswordSecurity.ComputeHash(Password));

            if (PersonDTO != null)
            //we return new object of that student with the right data
            {
                return new clsPerson(PersonDTO, enMode.Update);
            }
            else
                return null;
        }

        public async Task<bool> Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (await _AddPerson())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return await _UpdatePerson();

            }

            return false;
        }

        public static async Task<bool> DeletePerson(int ID)
        {
            return await clsPeople.DeletePerson(ID);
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
