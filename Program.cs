// ReSharper disable All
namespace Hangman;

class Program {
    static async Task Main(string[] args) {

        
        bool stillPlaying;
        var hangman = new Game();
        
        Console.Write("Would you like to try playing online? (y/n): ");
        ConsoleKey keyInput = Console.ReadKey().Key;
        bool playingOnline = keyInput == ConsoleKey.Y;
        Console.WriteLine();
        if (playingOnline) {
            hangman.UsingApi = true;
            
        }
        else {
            hangman.UsingApi = false;
        }

        do {
            await hangman.NewGame();
            Console.Write("Would you like to play again? (y/n): ");
            keyInput = Console.ReadKey().Key;
            stillPlaying = keyInput == ConsoleKey.Y;
            Console.WriteLine();
        } while (stillPlaying);
    }
}