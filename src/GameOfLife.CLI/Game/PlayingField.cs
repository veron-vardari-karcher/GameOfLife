using System;

namespace GameOfLife.CLI.Game;

public class PlayingField
{
    private readonly Cell[][] field;

    public PlayingField(int rows, int columns)
    {

        if (rows > 20 || columns > 20)
        {
            throw new ArgumentException("Rows and columns must be less than or equal to 20.");
        }

        field = new Cell[rows][];
        for (int i = 0; i < rows; i++)
        {
            field[i] = new Cell[columns];
            for (int j = 0; j < columns; j++)
            {
                field[i][j] = new Cell((uint)i, (uint)j);
            }
        }


    }

    public bool IsCellAlive(int zeile, int spalte)
    {
        if (zeile < 0 || zeile >= field.Length ||
        spalte < 0 || spalte >= field[0].Length)
        {
            return false;
        }

        return field[zeile][spalte].IsAlive;
    }


    public void SetCellState(int row, int column, bool isAlive)
    {
        if (row < 0 || row >= field.Length || column < 0 || column >= field[0].Length)
        {
            throw new ArgumentOutOfRangeException("Row or column is out of range.");
        }

        field[row][column].IsAlive = isAlive;
    }



    public int CountNeighbors(int row, int column)
    {
        int count = 0;

        

        if (IsCellAlive(row - 1, column - 1))
        {
            count++;
        }

        if (IsCellAlive(row - 1, column))
        {
            count++;
        }


        if (IsCellAlive(row - 1, column + 1))
        {
            count++;
        }

        if (IsCellAlive(row, column - 1))
        {
            count++;
        }

        if (IsCellAlive(row, column + 1))
        {
            count++;
        }

        if (IsCellAlive(row + 1, column - 1))
        {
            count++;
        }

        if (IsCellAlive(row + 1, column))
        {
            count++;
        }

        if (IsCellAlive(row + 1, column + 1))
        {
            count++;
        }


        return count;
    }




}