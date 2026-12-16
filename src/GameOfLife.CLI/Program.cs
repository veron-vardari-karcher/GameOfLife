using GameOfLife.CLI.CLI;
using GameOfLife.CLI.Game;

Console.WriteLine("Geben Sie die Anzahl der Zeilen ein (max 20):");
var zeilen = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Geben Sie die Anzahl der Spalten ein (max 20):");
var spalten = Convert.ToInt32(Console.ReadLine());

// auf git bei mir bringen 
// und dann auf Github hochladen


var cliHandler = new CliHandler();

/*
var playingField = new PlayingField(playingFieldSettings);
while (true)
{
    playingField.Draw();


    cliHandler.DrawGame();
    cliHandler.NextGeneration();
}

*/