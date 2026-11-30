namespace WordMasterPrototype.Models
{
    public class Account
    {
        public int AccountId { get; set; }

        public string Username { get; set; } = "";
        public string Password { get; set; } = "";

        public ICollection<GameStats> GameStats { get; set; }
            = new List<GameStats>();
    }
}
