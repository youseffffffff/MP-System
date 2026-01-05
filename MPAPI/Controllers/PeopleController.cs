using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using MPBusiness;
using MPDataAccess;

namespace MP_Project.Controllers
{
    [Route("api/People")]
    [ApiController]
    public class PeopleController : ControllerBase
    {
        [HttpGet("GetAllPeople", Name = "GetAllPeople")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<List<clsPersonDTO>>>> GetAllPeople()
        {
            List<clsPersonDTO> People = await clsPerson.GetAllPeople();

            if (People.Count > 0)
            {
                return Ok(People);                
            }
            else
            {
                return NotFound("There Is No Person");
            }
        }


        [HttpGet("GetPersonByUserNameAndPassword/{UserName}/{Password}", Name = "GetPersonByUserNameAndPassword")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsPersonDTO>> GetPersonByUserNameAndPassword(string UserName, string Password)
        {
            clsPerson Person = await clsPerson.Find(UserName, Password);

            if (Person == null)
            {
                return NotFound("Person Not Found");
            }

            return Ok(Person.PersonDTO);
        }


        [HttpGet("GetPersonByID/{ID}", Name = "GetPersonByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsPersonDTO>> GetPersonByID(int ID)
        {
            clsPerson Person = await clsPerson.Find(ID);

            if (Person == null)
            {
                return NotFound("Person Not Found");
            }

            return Ok(Person.PersonDTO);
        }


        [HttpPost("AddPerson/{PersonDTO}", Name = "AddPerson")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsPersonDTO>> AddPerson(clsPersonDTO PersonDTO)
        {
            clsPerson Person = new clsPerson(PersonDTO, clsPerson.enMode.AddNew);

            if (await Person.Save())
            {
                return Ok(Person);
            }
            return StatusCode(500, "Error In Adding New Person");

        }


        [HttpDelete("DeletePersonByID/{ID}", Name = "DeletePersonByID")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> DeletePersonByID(int ID)
        {
            if (await clsPerson.Find(ID) == null)
            {
                return NotFound("Person Not Found");
            }

            if (await clsPerson.DeletePerson(ID))
            {
                return Ok("Person Deleted Successfully");
            }

            return StatusCode(500, "Failed to delete the person");

        }


        [HttpPut("UpdatePersonByID/{PersonDTO}", Name = "UpdatePersonByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> UpdatePersonByID(clsPersonDTO PersonDTO)
        {
            clsPerson Person = new clsPerson(PersonDTO, clsPerson.enMode.Update);

            if (await clsPerson.Find(Person.PersonID) == null)
            {
                return NotFound("Person Not Found");
            }

            if (await Person.Save())
            {
                return Ok("Person Updated Successfully");
            }

            return StatusCode(500, "Failed to Update the person");

        }

    }
}
