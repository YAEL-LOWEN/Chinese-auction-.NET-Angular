
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Server.Models;
using Server.Services;
using System.Data;


namespace Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly JwtTokenService _jwtTokenService;
        private readonly IUserService _UserService;
       
        public AuthController(JwtTokenService jwtTokenService, IUserService UserService)
        {
            _UserService = UserService;
            _jwtTokenService = jwtTokenService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> login([FromBody] Login request)
        {
            try { 
            var user =await _UserService.LoginUser(request.Password, request.UserName);
            var roles = new List<string> ();
            if (user != null)
            {
                if (user.Role == "Admin")
                    roles.Add("Admin"); 
                else
                    roles.Add("User"); 
                var token = _jwtTokenService.GenerateJwtToken(user.Id, request.UserName, roles);
                                return Ok(new { Token = token });
            }
            return Unauthorized("Invalid credentials");
        }
            catch (Exception e)
            {
                return BadRequest();
            }
        }
        [Route("register")]
        [HttpPost]

      
        public async Task<IActionResult> createUser(User user)
        {
            try { 
            var status =await _UserService.AddUser(user);
            if (true == status)
                return Ok(true);
            else
                return  BadRequest( false ) ;
        }
            catch (Exception e)
            {
                return BadRequest();
            }
        }
    }
}
