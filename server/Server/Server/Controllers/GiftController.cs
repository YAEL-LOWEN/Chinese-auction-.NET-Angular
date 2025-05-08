using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
using Server.Models;
using Server.Services;
using System.Threading.Tasks;

namespace Server.Controllers
{
    [Authorize()]
    [Route("api/[controller]")]
    [ApiController]
    public class GiftController : ControllerBase
    {
        private readonly IGiftService _giftService;
        public GiftController(IGiftService giftService)
        {
            _giftService = giftService;
        }


        [Authorize(Roles = "Admin")]
        [HttpDelete]
       
        public async Task<IActionResult> DeleteGift(int id)
        
        {
            try { 
            var status = await _giftService.DeleteGift(id);

            if (status == true)
            {

                return Ok(true);
            }
                else return BadRequest();
}
            catch (Exception e)
            {
                return BadRequest();
            }
        }


        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> createGift(FullGift gift)
                   
        {
            try { var status = await _giftService.CreateGift(gift);
                if ("successes" == status)
                    return Ok(true);
                else
                    return BadRequest();
                
            }
            catch (Exception e)
            {
                return BadRequest();
            }

        }

       
        [Route("GetAllGift")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FullGift>>> GetAllGiftWithName()
        {
            try { 
            var Gifts = await _giftService.GetAllGiftWithName();
            return Ok(Gifts);}
            catch (Exception e)
            {
                return BadRequest("Error occurred while retrieving all giftsWithName.");
            }
        }
        [Route("GetById/{id}")]
        [HttpGet]
        public async Task<ActionResult<FullGift>> GetById(int id)
        {
            try { 
            var gift =await _giftService.GetById(id);
            if (gift == null)
            {
                return NotFound();
            }
            return gift;}
            catch (Exception e)
            {
                return BadRequest("Error occurred while retrieving Gift GetById.");
            }
        }
        [Authorize(Roles = "Admin")]
        [Route("GetByName/{Name}")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FullGift>>> GetByName(string Name)
        {
            try { 
            var gifts =await _giftService.GetByName(Name);
            if (gifts == null)
            {
                return NotFound();
            }
            return gifts;}
            catch (Exception e)
            {
                return BadRequest();
            }
        }
        [Authorize(Roles = "Admin")]
        [Route("GetByDonorName/{DonorName}")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FullGift>>> GetByDonorName(string DonorName)
        {
            try
            {
                var gifts = await _giftService.GetByDonorName(DonorName);
                if (gifts == null)
                {
                    return NotFound();
                }
                return gifts;
            }
            catch (Exception e)
            {
                 return BadRequest();
            }

        }


        [Authorize(Roles = "Admin")]
        [HttpPut]
        
        public async Task<IActionResult> updateGift(FullGift gift)
        {

            try
           {
            var status =await _giftService.UpdateGift(gift);
            if (status == "successes")
                return Ok(true);
            else
                return Ok( false);
            }
            catch (Exception e)
            {
                return BadRequest();
            }
        }
        [Route("SortGift/{typeSort}")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FullGift>>> SortGift(string typeSort)
        {

            try {
            return await _giftService.SortGift(typeSort); }
            catch (Exception e)
            {
                return BadRequest();
            }
        }
        [Authorize(Roles = "Admin")]
        [Route("GetByNumBuyer/{NumBuyer}")]
        [HttpGet]
        
        public async Task<ActionResult<IEnumerable<FullGift>>> GetByNumBuyer(int NumBuyer)
        {
            try
            {
                return await _giftService.GetByNumBuyer(NumBuyer);
            }
            catch (Exception e)
            {
                return BadRequest();
            }
        }
        [Route("GetAllCategory")]
        [HttpGet]
        public async  Task<IActionResult> GetAllCategory()
        {
            try
            {
                return Ok(await _giftService.GetAllCategory());
            }
            catch (Exception e)
            {
                return BadRequest(); 
            }
        }
    }
}
