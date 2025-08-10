using ExpensesTrackerApi.Dtos;
using ExpensesTrackerApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpensesTrackerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            if (await _context.Users.AnyAsync(u => u.Name == registerDto.Name))
                return BadRequest(ModelState);

            var newUser = new User()
            {
                Name = registerDto.Name, 
                Password = registerDto.password
            };
            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            var newBalance = new Balance()
            {
                UserId = newUser.Id,
                balanceAmount = 0,
                Type = "TR"
                
            };

            _context.Balances.Add(newBalance);
            newUser.UserBalanceID = newBalance.Id;
            await _context.SaveChangesAsync();

            
            return Ok("User registered successfully");
        }


        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Name == loginDto.Name);
            if(user == null)
                return Unauthorized("Invalid username or password");


            if (user.Password != loginDto.password)            
                return Unauthorized("Invalid username or password");

            return Ok("Login successful");
        }
    }
}
