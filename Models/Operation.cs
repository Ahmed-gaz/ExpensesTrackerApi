using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ExpensesTrackerApi.Models
{
    public class Operation
    {
        public int Id {  get; set; }
        [MaxLength(100)]
        public string Descraption { get; set; }
        public int Amount { get; set; }
        public DateOnly Date { get; set; }   
        public int UserId { get; set; }
        public int BalanceId {  get; set; }
        
        [JsonIgnore]
        public Balance Balance { get; set; }  
    }
}
