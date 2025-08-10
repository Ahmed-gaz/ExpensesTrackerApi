using System.Text.Json.Serialization;

namespace ExpensesTrackerApi.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Password { get; set; } = null!;
        public int? UserBalanceID { get; set; }
        [JsonIgnore]
        public ICollection<Balance> Balances { get; set; }

    }
}
