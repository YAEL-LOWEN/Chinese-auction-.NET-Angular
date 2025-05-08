using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Server.Models;
using Server.Services;

namespace Server.Controllers
{
    [Authorize()]
    [Route("api/[controller]")]
    [ApiController]
    public class ShoppingCartController : ControllerBase
    {

        private readonly IShoppingCartService _shoppingCartService;
        public  ShoppingCartController(IShoppingCartService shoppingCartService)
        {
            _shoppingCartService = shoppingCartService;
        }
       
        [Route("GetShoppingCartByUser")]
        [HttpGet]
        public async Task<IActionResult> GetShoppingCartByUser()
        {
            try { 
            var userID = HttpContext.Items["UserId"];

            if (userID == null)
            {
                return Unauthorized("User ID not found in token.");
            }
            int userId = Convert.ToInt32(userID);
            return Ok(await _shoppingCartService.GetShoppingCartByUser(userId));
        }
            catch (Exception e)
            {
                return BadRequest();
            }
        }
        [Route("createShoppingCart/{giftId}")]
        [HttpPost]
        public async Task<IActionResult>  createShoppingCart( int giftId)
        {
            try { 
            var userID = HttpContext.Items["UserId"];

            if (userID == null)
            {
                return Unauthorized("User ID not found in token.");
            }
            int userId = Convert.ToInt32(userID);
            bool result = await _shoppingCartService.CreateShoppingCart(userId, giftId);
            if (result == true)
                return Ok();
            else
                return BadRequest();
        }
            catch (Exception e)
            {
                return BadRequest();
            }

        }
       
        [HttpDelete]

        public async Task<IActionResult> DeleteShoppingCart(int id){

            try {
            var status =await _shoppingCartService.DeleteShoppingCart(id);
            if (status == true)
            {

                return Ok(true);
            }
            else return BadRequest(false);
        }
            catch (Exception e)
            {
                return BadRequest();
            }

        }


        [HttpPut]
        public async Task<IActionResult> updateShoppingCart(ShoppingCart shoppingCart){

           
            try
                {
                var userID = HttpContext.Items["UserId"];

                if (userID == null)
                {
                    return Unauthorized("User ID not found in token.");
                }
                int userId = Convert.ToInt32(userID);
                shoppingCart.UserId = userId;
                
                    var status = await _shoppingCartService.UpdateShoppingCart(shoppingCart, shoppingCart.Amount);
                    return Ok(status);
                }
                catch (Exception e)
                {
                    return BadRequest();
                }
           
        }
        [Route("Purchese")]
        [HttpPost]

        public async Task<IActionResult>  Purchese()
        {
            try { 
            var userID = HttpContext.Items["UserId"];

            if (userID == null)
            {
                return Unauthorized("User ID not found in token.");
            }
            int userId = Convert.ToInt32(userID);
           await _shoppingCartService.Purchese(userId);
            return Ok();
        }
            catch (Exception e)
            {
                return BadRequest();
            }  
            
            }




    }
}
