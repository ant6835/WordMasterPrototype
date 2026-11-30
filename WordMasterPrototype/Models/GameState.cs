namespace WordMasterPrototype.Models
{
    public class GameState
    {
        // game settings set by home
        public int WordLength { get; set; }
        public int GuessAttempts { get; set; }
        public bool RequireGuessedLetters { get; set; }

        // game state
        public string? CurrentGuess { get; set; }
        public string? TargetWord { get; set; }
        public string? CorrectLetters { get; set; }
        public int TotalGuesses { get; set; }

        public bool WonGame { get; set; }
        public bool LostGame { get; set; }
        
        public List<string> PreviousGuesses { get; set; } = new();

        public bool GameIsSaved { get; set; } = false;
    }
}
