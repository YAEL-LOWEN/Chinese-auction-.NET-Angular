using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Server.Models;
using Server.Services;
using System;

namespace Server.Controllers
{
    [Authorize()]
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseController : ControllerBase
    {

        private readonly IPurchasService _purchasService;
        public PurchaseController(IPurchasService purchasService)
        {
            _purchasService = purchasService;
        }
        [Authorize(Roles = "Admin")]
        [Route("GetAllPurchase")]
        [HttpGet]
        public async Task<IActionResult> GetAllPurchase()

        {
            try
            {
                return Ok(await _purchasService.GetAllPurchase());
            }
            catch (Exception e)
            {
                return BadRequest();
            }
        }

        [Route("GetPurchaseByUser")]
        [HttpGet]
        public async Task<IActionResult> GetPurchaseByUser()
        {
            try { 
            var userID = HttpContext.Items["UserId"];

            if (userID == null)
            {
                return Unauthorized("User ID not found in token.");
            }
            int userId = Convert.ToInt32(userID);
            return Ok(_purchasService.GetPurchaseByUser(userId));
            }
            catch (Exception e)
            {
                return BadRequest();
            }
        }
        [Authorize(Roles = "Admin")]
        [Route("GetNumBuyers")]
        [HttpGet]
        public async Task<IActionResult> GetNumBuyers(){
            try { 
            return  Ok( await _purchasService.GetNumBuyers());
            }
            catch (Exception e)
            {
                return BadRequest();
            }
        }
        [Route("createPurchas/{giftId}/{amount}")]
        [HttpPost]
        public async Task< IActionResult> createPurchas(int giftId, int? amount)
        {
            try { 
            var userID = HttpContext.Items["UserId"];
        
            if (userID == null) {
                return Unauthorized("User ID not found in token."); 
            }
            int userId = Convert.ToInt32(userID); 
            
            return Ok(await _purchasService.CreatePurchas(userId, giftId, amount));
            
            }
            catch (Exception e)
            {
                return BadRequest();
            }
        }
        [Authorize(Roles = "Admin")]
        [Route("raffle")]
        [HttpPost]
        public async Task<IActionResult> raffle()
        {
            try
            {
                await _purchasService.Raffle();
                return Ok();

            }
            catch (Exception e)
            {
                return BadRequest();
            }
        }

        [Authorize(Roles = "Admin")]
        [Route("sumTotal")]
        [HttpGet]
        public async Task<IActionResult> sumTotal()

        {
            try {       await _purchasService.SumTotal();
                 return Ok("sucsses");
            
            }

            catch (Exception e)
            {
                return BadRequest();
            }

        }
       
        [Route("sortByPrice")]
        [HttpGet]
        public async Task<IActionResult> sortByPrice()
        {

            try { 
            return Ok(await _purchasService.SortByPrice());}
            catch (Exception e)
            {
                return BadRequest();
            }
        }
        [Authorize(Roles = "Admin")]
        [Route("sortByNumBuyer")]
        [HttpGet]
        public async Task<IActionResult> sortByNumBuyer()
        {

            try { 
            return Ok(await _purchasService.SortByNumBuyer());}
            catch (Exception e)
            {
                return BadRequest();
            }
        }
        [Authorize(Roles = "Admin")]
        [Route("PurchaseDetails")]
        [HttpPost]
        public async Task<IActionResult> PurchaseDetails(int GiftId)
            
        {
            try { 
            var result =await _purchasService.PurchaseDetails(GiftId);
            if (result == null)
                return BadRequest(" the gift not found ");
            else
                return Ok(result);
        }
            catch (Exception e)
            {
                return BadRequest();
            }

        }
        [Authorize(Roles = "Admin")]
        [Route("getWinnerDetalis")]
        [HttpGet]
        public async  Task<IActionResult> getWinnerDetalis()
        {
            try { 
                return  Ok(await _purchasService.GetWinnerDetalis());
            }
            catch (Exception e)
            {
                return BadRequest();
            }

        }

    }
}
