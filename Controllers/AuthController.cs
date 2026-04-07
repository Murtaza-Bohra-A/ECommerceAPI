using ECommerceAPI.Interface;
using ECommerceAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ITokenService _tokenService;

        public AuthController(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            try
            {
                var user = new Entities.User
                {
                    Id = 1,
                    Email = "murtaza@gmail.com",
                    Password = _tokenService.HashPassword("fjhdljka123"),
                };

                return Ok(new
                {
                    Token = _tokenService.GenerateToken(user)
                });

            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }

        }



    }
}
  