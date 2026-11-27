using Microsoft.AspNetCore.Mvc;
using WordMasterPrototype.Models;

namespace WordMasterPrototype.Controllers
{
    public class GameController : Controller
    {
        public IActionResult Index(GameState gameState)
        {
            // get target word from database
            gameState.TargetWord = "guess";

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
            if (gameState is null || gameState.TargetWord is null || gameState.CurrentGuess is null)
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

            // check if game is won
            if (gameState.TargetWord == gameState.CurrentGuess)
            {
                gameState.WonGame = true;
            }

            return View("Index", gameState);
        }
    }
}
