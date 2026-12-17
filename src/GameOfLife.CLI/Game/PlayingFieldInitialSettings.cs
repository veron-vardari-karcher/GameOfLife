namespace GameOfLife.CLI.Game;

public class PlayingFieldInitialSettings
{
    public int Rows { get; set; }
    public int Columns { get; set; }

    public int MaxSize=20;
    public int MinSze=1;

    public bool[][] IsAlive { get; }

    public PlayingFieldInitialSettings(int rows, int columns, bool[][] isAlive)
    {
        Rows= rows;
        Columns=columns;
        IsAlive = isAlive;

        if(rows < MinSze || rows > MaxSize || columns < MinSze || columns > MaxSize)
        {
            throw new ArgumentException($"Rows and columns must be between {MinSze} and {MaxSize}.");
        }


    }

 




}