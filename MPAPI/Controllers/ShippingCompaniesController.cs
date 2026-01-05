using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MPBusiness;
using MPDataAccess;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MP_Project.Controllers
{
    [Route("api/ShippingCompanies")]
    [ApiController]
    public class ShippingCompaniesController : ControllerBase
    {
        [HttpGet("GetAllShippingCompanies", Name = "GetAllShippingCompanies")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<List<clsShippingCompanyDTO>>>> GetAllShippingCompanies()
        {
            var Companies = await clsShippingCompany.GetAllShippingCompanies();
            if (Companies.Count > 0)
                return Ok(Companies);
            else
                return NotFound("There Is No Shipping Company");
        }

        [HttpGet("GetShippingCompanyByID/{ID}", Name = "GetShippingCompanyByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsShippingCompanyDTO>> GetShippingCompanyByID(int ID)
        {
            var Company = await clsShippingCompany.Find(ID);
            if (Company == null)
                return NotFound("Shipping Company Not Found");

            return Ok(Company.ShippingCompanyDTO);
        }

        [HttpGet("GetRandomShippingCompany", Name = "GetRandomShippingCompany")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsShippingCompanyDTO>> GetRandomShippingCompany()
        {
            var Company = await clsShippingCompany.GetRandomShippingCompany();
            if (Company == null)
                return NotFound("Shipping Company Not Found");

            return Ok(Company.ShippingCompanyDTO);
        }



        [HttpPost("AddShippingCompany/{CompanyDTO}", Name = "AddShippingCompany")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<clsShippingCompanyDTO>> AddShippingCompany(clsShippingCompanyDTO CompanyDTO)
        {
            var Company = new clsShippingCompany(CompanyDTO, clsShippingCompany.enMode.AddNew);
            if (await Company.Save())
                return Ok(Company);

            return StatusCode(500, "Error In Adding New Shipping Company");
        }

        [HttpPut("UpdateShippingCompanyByID/{CompanyDTO}", Name = "UpdateShippingCompanyByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> UpdateShippingCompanyByID(clsShippingCompanyDTO CompanyDTO)
        {
            var Company = new clsShippingCompany(CompanyDTO, clsShippingCompany.enMode.Update);
            if (await clsShippingCompany.Find(Company.ShippingCompanyID) == null)
                return NotFound("Shipping Company Not Found");

            if (await Company.Save())
                return Ok("Shipping Company Updated Successfully");

            return StatusCode(500, "Failed to Update the Shipping Company");
        }

        [HttpDelete("DeleteShippingCompanyByID/{ID}", Name = "DeleteShippingCompanyByID")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> DeleteShippingCompanyByID(int ID)
        {
            if (await clsShippingCompany.Find(ID) == null)
                return NotFound("Shipping Company Not Found");

            if (await clsShippingCompany.DeleteShippingCompany(ID))
                return Ok("Shipping Company Deleted Successfully");

            return StatusCode(500, "Failed to delete the Shipping Company");
        }
    }
}
