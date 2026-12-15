namespace GameOfLife.CLI.Game;

public class Cell
{

    public bool IsAlive { get; set; } = false;
    private readonly uint row;
    private readonly uint column;


    public Cell(uint row, uint column)
    {
        this.row = row;
        this.column = column;
    }




}




