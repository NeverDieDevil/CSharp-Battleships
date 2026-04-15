
using BattleshipsLibrary;
using BattleshipsLibrary.Models;

WelcomeMessage();

PlayerInfoModel player1 = CreatedPlayer("Player 1");
PlayerInfoModel player2 = CreatedPlayer("Player 2");

Console.ReadLine();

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