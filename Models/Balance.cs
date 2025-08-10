using System.Text.Json.Serialization;

namespace ExpensesTrackerApi.Models
{
    public class Balance
    {
        public int Id { get; set; }
        public int UserId{ get; set; }
        public int balanceAmount { get; set; }
        public string Type { get; set; }
        public ICollection<Operation> Operations { get; set; }

        [JsonIgnore]
        public User User { get; set; }
    }
}
