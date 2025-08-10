using ExpensesTrackerApi.Dtos;
using ExpensesTrackerApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;

namespace ExpensesTrackerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BalansesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BalansesController(ApplicationDbContext context)
        {

            _context = context;

        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var balance = await _context.Balances.FindAsync(id);

            return Ok(balance);
        }

        [HttpGet]
        public async Task<IActionResult> GetByUserId([FromQuery] int userId)
        {
            var balanses = await _context.Balances.Where(b => b.UserId == userId).ToListAsync();

            if (balanses == null || balanses.Count == 0)
                return NotFound("yok");

            return Ok(balanses);
        }

        [HttpPost("{userId}")]
        public async Task<IActionResult> Create(int userId,[FromBody] BalanceDto balanceDto)
        {
            var newBalance = new Balance()
            {
                balanceAmount = balanceDto.balanceAmount,
                Type = balanceDto.Type,
                UserId = userId
            };

            var userExist = await _context.Users.AnyAsync(u => u.Id == userId);

            if (!userExist)
                return NotFound("user id yok");

            _context.Balances.Add(newBalance);
            await _context.SaveChangesAsync();

            return Ok(newBalance);
        }
    }
}
