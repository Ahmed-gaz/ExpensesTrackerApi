using System.ComponentModel.DataAnnotations;

namespace ExpensesTrackerApi.Dtos
{
    public class OperationDto
    {
        [MaxLength(100)]
        public string Descraption { get; set; }
        public int Amount { get; set; }
        public int UserId { get; set; }
        public int BalanceId { get; set; }
        public DateOnly Date { get; set; }

    }
}
