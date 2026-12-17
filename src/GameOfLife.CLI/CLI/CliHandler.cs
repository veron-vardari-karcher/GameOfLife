using GameOfLife.CLI.Game;

namespace GameOfLife.CLI.CLI;


public class CliHandler

{
    public PlayingFieldInitialSettings InitializePlayingField()
    {
        Console.WriteLine("Geben Sie die Anzahl der Zeilen ein (max 20):");
        var rows = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Geben Sie die Anzahl der Spalten ein (max 20):");
        var columns = Convert.ToInt32(Console.ReadLine());

        
        bool[][] isAlive = new bool[rows][];


        for (int row = 0; row < rows; row++)
        {
            Console.Write($"Zeile {row}: ");
            string input = Console.ReadLine();

            isAlive[row] = new bool[columns];

        

        for (int column = 0; column < columns; column++)
        { 
            isAlive[row][column] = input[column] == '#';
        }

       }

           return new PlayingFieldInitialSettings(rows, columns,isAlive);
    }




}