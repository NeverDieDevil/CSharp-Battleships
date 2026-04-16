
using BattleshipsLibrary;
using BattleshipsLibrary.Models;
using System.Data;

WelcomeMessage();

PlayerInfoModel activePlayer = CreatedPlayer("Player 1");
PlayerInfoModel opponent = CreatedPlayer("Player 2");
PlayerInfoModel winner = null;

do
{
    DisplayShotGrid(activePlayer);


    RecordPlayerShot(activePlayer, opponent);

    bool doesGameContinue = GameLogic.PlayerStillActive(opponent);

    if (doesGameContinue)
    {
        // Swap positions
        (activePlayer, opponent) = (opponent, activePlayer);
    }
    else
    {
        winner = activePlayer;
    }

} while (winner == null);

IdentifyWinner(winner);

Console.ReadLine();


static void IdentifyWinner(PlayerInfoModel winner)
{
    Console.WriteLine($"Congratulations to { winner.UserName }");
    Console.WriteLine($"{ winner.UserName } took { GameLogic.GetShotCount(winner) }");
}


static void RecordPlayerShot(PlayerInfoModel activePlayer, PlayerInfoModel opponent)
{
    bool isValidShot = false;
    string row = "";
    int column = 0;

    do
    {
        string shot = AskForShot();
        (row, column) = GameLogic.SplitShotIntoRowAndColumn(shot);
        isValidShot = GameLogic.ValidateShot(activePlayer, row, column);
        if (!isValidShot)
        {
            Console.WriteLine("Invalid Shot Location. Try again.");
        }
    } while (!isValidShot);

    // Determine shot results
    bool isAHit = GameLogic.IdentifyShotResult(opponent, row, column);
    // Record results
    GameLogic.MarkShotResult(activePlayer, row, column, isAHit);
}

static string AskForShot()
{
    Console.Write("Please enter your shot selection: ");
    string output = Console.ReadLine();
    return output;
}

static void DisplayShotGrid(PlayerInfoModel activePlayer)
{
    string currentRow = activePlayer.ShotGrid[0].SpotLetter;

    foreach (var gridSpot in activePlayer.ShotGrid)
    {
        if (gridSpot.SpotLetter != currentRow)
        {
            Console.WriteLine();
            currentRow = gridSpot.SpotLetter;
        }
        if (gridSpot.Status == GridSpotStatus.Empty)
        {
            Console.Write($" {gridSpot.SpotLetter}{gridSpot.SpotNumber} ");

        }
        else if (gridSpot.Status == GridSpotStatus.Hit)
        {
            Console.Write(" X ");
        }
        else if (gridSpot.Status == GridSpotStatus.Miss)
        {
            Console.Write(" O ");
        }
        else
        {
            Console.WriteLine(" ? ");
        }
    }
}
static void WelcomeMessage()
{
    Console.WriteLine("Welcome to Battleships!");
    Console.WriteLine("created by Sherocky");
    Console.WriteLine();
}

static PlayerInfoModel CreatedPlayer(string playerTitle)
{
    PlayerInfoModel output = new PlayerInfoModel();

    Console.WriteLine($"Player information for {playerTitle}");

    output.UserName = AskForUsersName();
    
    GameLogic.InitializeGrid(output);

    PlaceShips(output);

    Console.Clear();

    return output;
}

static string AskForUsersName()
{
    Console.Write("What is your name?: ");
    string output = Console.ReadLine();
    return output;
}

static void PlaceShips(PlayerInfoModel model)
{
    do
    {
        Console.Write($"Where do you want to place your ship number {model.ShipLocations.Count + 1}: ");
        string location = Console.ReadLine();

        bool isValidLocation = GameLogic.PlaceShip(model, location);

        if (!isValidLocation)
        {
            Console.WriteLine("That was not a valid location. Please try again.");
        }
    }
    while (model.ShipLocations.Count < 5);
}