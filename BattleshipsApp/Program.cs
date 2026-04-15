
using BattleshipsLibrary.Models;

WelcomeMessage();
Console.ReadLine();

static void WelcomeMessage()
{
    Console.WriteLine("Welcome to Battleships!");
    Console.WriteLine("created by Sherocky");
    Console.WriteLine();
}

static PlayerInfoModel CreatedPlayer()
{
    PlayerInfoModel output = new PlayerInfoModel();
    output.UserName = AskForUsersName();
    
    output.ShotGrid = new List<GridSpotModel>();
    return output;
}

static string AskForUsersName()
{
    Console.Write("What is your name?: ");
    string output = Console.ReadLine();
    return output;
}