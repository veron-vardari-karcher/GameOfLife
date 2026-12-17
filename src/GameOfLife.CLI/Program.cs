using GameOfLife.CLI.CLI;
using GameOfLife.CLI.Game;

var cliHandler = new CliHandler();

var playingfieldSettings =
  cliHandler.InitializePlayingField();

var playingField = new PlayingField(playingfieldSettings);



playingField.DrawGame();

Console.WriteLine("Nächste Generation");
playingField.NextGeneration();
playingField.DrawGame();
