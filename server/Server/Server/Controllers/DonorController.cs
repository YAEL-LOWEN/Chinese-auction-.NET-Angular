using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Server.Models;
using Server.Services;

namespace Server.Controllers
{
   
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class DonorController : ControllerBase
    {
        private readonly IDonorService _donorService;
        public DonorController(IDonorService donorService)
        {
            _donorService = donorService;
        }


        [Route("GetById/{id}")]
        [HttpGet]
        public async Task<ActionResult<Donor>> GetById(int id)
        {
            try
            {
                var donor = await _donorService.GetById(id);
                if (donor == null)
                {
                    return NotFound();
                }
                return donor;
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteDonor(int id)
        {
            try
            {
                var status = await  _donorService.DeleteDonor(id);
                if (status == true)
                {

                    return Ok("success");
                }
                else return BadRequest("Donor not delete");
            }

            catch (Exception ex)
            {
                return BadRequest();
            }
        }
        [HttpPost]
       
             public async  Task<IActionResult> createDonor(Donor donor)
        {
            try
            {
                var status = await _donorService.CreateDonor(donor);
                if (status == "The donor created successfully.")
                {
                    return Ok(true);
                }
                return BadRequest(false);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }
        [HttpPut]
       
        public async  Task<IActionResult> updateDonor(Donor donor)
        {
            try
            {


                var status = await _donorService.UpdateDonor(donor);
                if (status == "The donor updated successfully.")
                    return Ok(true);
                else
                    return BadRequest(false);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }
      
        [Route("GetAllDonor")]
        [HttpGet]
        public async Task<IActionResult> GetAllDonor()
        {
        try
        {
            var Donors = await _donorService.GetAllDonor();
            return Ok(Donors);
        }
        catch (Exception ex)
        {
            return BadRequest();
        }
        }
        [Route("getGiftDonor/{id}")]
        [HttpGet]
        public async Task<IActionResult> getGiftDonor(int id)
        {
            try
            {
                return Ok(await _donorService.GetGiftDonor(id));
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }

        [Route("GetDonorByName/{Name}")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Donor>>> GetDonorByName(string Name)
        {
            try {
            var donors = await _donorService.GetDonorByName(Name);
           
            return donors; }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }

        [Route("GetDonorByEmail/{Email}")]
        [HttpGet]
        public async Task<IActionResult> GetDonorByEmail(string Email)
        {
            try
            {
                var donor = _donorService.GetDonorByEmail(Email);
                if (donor == null)
                {
                    return Ok("not found");
                }
                return Ok(donor);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }
        [Route("GetDonorByGift/{giftName}")]
        [HttpGet]
        public async Task<IActionResult> GetDonorByGift(string giftName)
        {
            try
            {
                var donor = _donorService.GetDonorByGift(giftName);
                if (donor == null)
                {
                    return Ok("not found");
                }
                return Ok(donor);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }

        [Route("GetMyGift")]
        [HttpGet]
       
        public async Task<IActionResult> GetMyGift(int id)
        {
            try { 
            return Ok( await  _donorService.GetMyGift(id));
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }
    }
}
