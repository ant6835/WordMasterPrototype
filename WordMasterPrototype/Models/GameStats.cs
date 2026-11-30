using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WordMasterPrototype.Models
{
    public class GameStats
    {
        [Key]
        public int GameId { get; set; }

        public int AccountId { get; set; }
        public Account Account { get; set; } = null!;

        public string? Word { get; set; }
        public int WordLength { get; set; }
        public int GuessAttempts { get; set; }
        public int GuessesUsed { get; set; }
        public string? PackedGuesses { get; set; }
        public bool WonGame { get; set; }

        public DateTime GameDate { get; set; }
    }
}
