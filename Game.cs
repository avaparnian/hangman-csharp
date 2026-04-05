using System.Text.Json;

namespace Hangman;

public class Game {
    
    private string _word;
    private string _currentGuess;
    private string[] _playerWord;

    private int _misses;
    private bool _correctGuess;
        
    private string _rope, _head, _body, _lArm, _rArm, _lLeg, _rLeg;
    
    // The API does not always work, usingApi being false uses a local array instead
    public bool UsingApi;

    public Game() {
        Init();
    }

    private void Init() {
        _word = "";
        _currentGuess = "";
        _playerWord = ["_", "_", "_", "_", "_"];
        
        _misses = 0;
        _correctGuess = false;
        
        _rope = _head = _body = _lArm = _rArm = _lLeg = _rLeg = " ";
    }
    
    private string GetPlayerWord() {
        string playerWordString = "";
        foreach (var letter in _playerWord) {
            playerWordString += letter;
        }
        return playerWordString;
    }
    
    private void DrawBoard() {
        switch (_misses) {
            case 1: _rope = "|"; break;
            case 2: _head = "o"; break;
            case 3: _body = "|"; break;
            case 4: _lArm = "/"; break;
            case 5: _rArm = "\\"; break;
            case 6: _lLeg = "/"; break;
            case 7: _rLeg = "\\"; break;
        }

        Console.WriteLine(" __________");
        Console.WriteLine($" |/    {_rope}");
        Console.WriteLine($" |     {_head}");
        Console.WriteLine($" |    {_lArm}{_body}{_rArm}");
        Console.WriteLine($" |    {_lLeg} {_rLeg}");
        Console.WriteLine(" |\\            ");
        Console.WriteLine("==============");
    }
    
    private async Task AssignWord() {
        if (!UsingApi) {
            string[] words = [
                "PLANT", "BRUSH", "CLOUD", "FLAME", "GHOST", "KNIFE", "LEMON", "MUSIC", "OCEAN", "PILOT", "QUEEN",
                "RIVER", "SNAKE", "TIGER", "WITCH"
            ];
            Random random = new Random();
            _word = words[random.Next(0,words.Length)];
        }
        else {
            try {
                HttpClient api = new HttpClient();
                string response = await api.GetStringAsync("https://random-word-api.herokuapp.com/word?length=5&diff=1");
                _word = JsonSerializer.Deserialize<string[]>(response)[0].ToUpper(); 
                Console.WriteLine("Playing online.");
            }
            catch (Exception) {
                Console.WriteLine("There was an error contacting the API; now playing offline.");
                UsingApi = false;
                // Calling the method again as the fallback has already been passed
                await AssignWord();
            }
        }
    }

    private void GameLogic() {
        while (_misses < 7 && GetPlayerWord() != _word) {
            DrawBoard();
            Console.WriteLine(GetPlayerWord());

            do {
                Console.Write("Please enter a letter: ");
                _currentGuess = Console.ReadLine();
            } while (_currentGuess == null || _currentGuess.Length > 1 || _currentGuess.Length < 1);

            _currentGuess = _currentGuess.ToUpper();

            for (int i = 0; i < _word.Length; i++) {
                if (_word[i] == _currentGuess[0]) {
                    _correctGuess = true;
                    _playerWord[i] = _currentGuess;
                }
            }

            if (!_correctGuess) {
                _misses++;
                Console.WriteLine("INCORRECT");
            }
            else {
                Console.WriteLine("CORRECT");
            }

            _correctGuess = false;
        }
    }

    private void ShowResult() {
        if (_misses == 7) {
            DrawBoard();
            Console.WriteLine("You Lose");
            Console.WriteLine($"The word was: {_word}");
        }
        else {
            DrawBoard();
            Console.WriteLine(_word);
            Console.WriteLine("You Win!");
        }
    }

    public async Task NewGame() {
        Init();
        await AssignWord();
        GameLogic();
        ShowResult();
    }
        
}