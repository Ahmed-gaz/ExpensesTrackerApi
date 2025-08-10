using ExpensesTrackerApi.Dtos;
using ExpensesTrackerApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpensesTrackerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var users = await _context.Users.ToListAsync();
          

            return Ok(users);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UserDto userDto)
        {
            var newUser = new User()
            {
                Name = userDto.Name,
                Password = userDto.Password,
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
            await _context.SaveChangesAsync();

            newUser.UserBalanceID = newBalance.Id;
            await _context.SaveChangesAsync();

            return Ok(newUser);
        }
    }
}
