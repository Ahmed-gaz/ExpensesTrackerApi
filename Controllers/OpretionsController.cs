using ExpensesTrackerApi.Dtos;
using ExpensesTrackerApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpensesTrackerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OpretionsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public OpretionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetByUserId(int userId)
        {
            var operations = await _context.Operations.Where(o => o.UserId == userId).ToListAsync();

            if(operations == null || operations.Count == 0)
                return NotFound("yok");
            
            return Ok(operations);
        }

        [HttpGet]
        public async Task<IActionResult> GetByDate([FromQuery] DateOnly date)
        {
            var operations = await _context.Operations.Where(d => d.Date == date).ToListAsync();

            if (operations == null || operations.Count == 0)
                return NotFound("yok");

            return Ok(operations);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OperationDto operationDto)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            var newOperation = new Operation()
            {
                Descraption = operationDto.Descraption,
                Amount = operationDto.Amount,
                UserId = operationDto.UserId,
                BalanceId = operationDto.BalanceId,
                Date = operationDto.Date == default ? DateOnly.FromDateTime(DateTime.Now) : operationDto.Date
            };

            _context.Operations.Add(newOperation);

            var userBalance = _context.Balances.FirstOrDefault(a => a.Id == newOperation.BalanceId);

            if (userBalance == null)
                return BadRequest("hesap yoook");

            if (userBalance != null && userBalance.balanceAmount < operationDto.Amount)
                return BadRequest("yetersiz");

            userBalance.balanceAmount -= operationDto.Amount;


            await _context.SaveChangesAsync();

            return Ok(newOperation);
        }



        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id , [FromBody] OperationDto OperationDto)
        {
            var updatedOperation = _context.Operations.FirstOrDefault(a => a.Id == id);

            updatedOperation.Descraption = OperationDto.Descraption;
            updatedOperation.Amount = OperationDto.Amount; 
            updatedOperation.UserId = OperationDto.UserId;
            updatedOperation.Date = OperationDto.Date;
            updatedOperation.BalanceId = OperationDto.BalanceId;

            await _context.SaveChangesAsync();

            return Ok(updatedOperation);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id,int userId)
        {
            var deletedOperation = await _context.Operations.FirstOrDefaultAsync(o => o.Id == id);
            var userBalance = await _context.Balances.FirstOrDefaultAsync(u => u.UserId == userId);

            userBalance.balanceAmount += deletedOperation.Amount;

            _context.Operations.Remove(deletedOperation);
            await _context.SaveChangesAsync();

            return Ok(deletedOperation);

        }
    }
}
