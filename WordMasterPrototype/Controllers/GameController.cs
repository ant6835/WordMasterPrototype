using Microsoft.AspNetCore.Mvc;
using WordMasterPrototype.Data;
using WordMasterPrototype.Models;

namespace WordMasterPrototype.Controllers
{
    public class GameController : Controller
    {
        GameContext context { get; set; }
        Random random { get; set; }

        public GameController(GameContext ctx)
        {
            context = ctx;
            random = new Random();
        }

        public IActionResult Index(GameState gameState)
        {
            gameState.TargetWord = context.Words
                .Where(w => w.Length == gameState.WordLength)
                .OrderBy(w => Guid.NewGuid())
                .Select(w => w.Value)
                .FirstOrDefault();
            if (string.IsNullOrEmpty(gameState.TargetWord))
            {
                return RedirectToAction("Index", "Home");
            }

            TempData.Clear();

            return View(gameState);
        }

        [HttpPost]
        public IActionResult Quit()
        {
            TempData.Clear();
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult Guess(GameState gameState)
        {
            TempData.Keep();

            // ensure data is valid
            if (gameState is null || gameState.TargetWord is null)
                return RedirectToAction("Index", "Home");
            if (string.IsNullOrWhiteSpace(gameState.CurrentGuess))
            {
                ModelState.AddModelError("Guess", "Must enter a value for your guess.");
                return View("Index", gameState);
            }

            gameState.CurrentGuess = gameState.CurrentGuess.Trim().ToLowerInvariant();
            if (gameState.CurrentGuess.Length != gameState.WordLength)
            {
                ModelState.AddModelError("Guess", $"Guess must be exactly {gameState.WordLength} letters long.");
                return View("Index", gameState);
            }

            // enforce optional rule
            if (gameState.RequireGuessedLetters)
            {
                for (int i = 0; i < gameState.WordLength; i++)
                {
                    char check = ' ';

                    foreach (var guess in gameState.PreviousGuesses)
                    {
                        if (guess[i] == gameState.TargetWord[i])
                        {
                            check = gameState.TargetWord[i];
                            break;
                        }
                    }

                    if (check != ' ' && gameState.CurrentGuess[i] != check)
                    {
                        ModelState.AddModelError("Guess", $"Guess must include previously correct letters.");
                        return View("Index", gameState);
                    }
                }
            }

            // store previous guess
            gameState.PreviousGuesses.Add(gameState.CurrentGuess);
            gameState.TotalGuesses++;
            ModelState.Remove(nameof(gameState.TotalGuesses));

            // check if game is concluded
            bool gotWord = gameState.TargetWord == gameState.CurrentGuess;
            if (gotWord || gameState.TotalGuesses >= gameState.GuessAttempts)
            {
                gameState.WonGame = gotWord;
                gameState.LostGame = !gameState.WonGame;
                SaveGameStats(gameState);
            }

            return View("Index", gameState);
        }

        public void SaveGameStats(GameState gameState)
        {
            // if logged in, save this game's stats

            if (gameState.GameIsSaved) return;

            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return;
            }

            GameStats stats = new GameStats
            {
                AccountId = userId.Value,
                Word = gameState.TargetWord,
                WordLength = gameState.WordLength,
                GuessAttempts = gameState.GuessAttempts,
                GuessesUsed = gameState.TotalGuesses,
                PackedGuesses = string.Join(",", gameState.PreviousGuesses),
                WonGame = gameState.WonGame,
                GameDate = DateTime.Now,
            };

            gameState.GameIsSaved = true;

            context.GameStats.Add(stats);
            context.SaveChanges();
        }
    }
}
