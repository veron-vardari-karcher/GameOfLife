using System;

namespace GameOfLife.CLI.Game;

public class PlayingField
{
    private readonly Cell[][] field;
    public int Rows;
    public int Columns;

    public PlayingField(PlayingFieldInitialSettings settings)
    {
        Rows = settings.Rows;
        Columns = settings.Columns;


        field = new Cell[Rows][];
        for (int i = 0; i < Rows; i++)
        {
            field[i] = new Cell[Columns];
            for (int j = 0; j < Columns; j++)
            {
                field[i][j] = new Cell((uint)i, (uint)j);
                field[i][j].IsAlive = settings.IsAlive[i][j];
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



    public void NextGeneration()
    {

        int rows = field.Length;
        int columns = field[0].Length;

        bool[][] newFieldState = new bool[rows][];

        for (int i = 0; i < rows; i++)
        {
            newFieldState[i] = new bool[columns];
            for (int j = 0; j < columns; j++)
            {
                bool isAlive = IsCellAlive(i, j);
                int neighbors = CountNeighbors(i, j);
                if (isAlive)
                {

                    if (neighbors == 2 || neighbors == 3)
                    {
                        newFieldState[i][j] = true;
                    }
                    else
                    {
                        newFieldState[i][j] = false;
                    }

                }
                if (!isAlive)
                {
                    if (neighbors == 3)
                    {
                        newFieldState[i][j] = true;
                    }
                    else
                    {
                        newFieldState[i][j] = false;
                    }


                }

            }

        }

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                field[i][j].IsAlive = newFieldState[i][j];





            }
        }
    }

    public void DrawGame()
    {
        for (int i = 0; i < field.Length; i++)
        {
            for (int j = 0; j < field[i].Length; j++)
            {
                if (field[i][j].IsAlive)
                {
                    Console.Write("#");
                }
                else
                {
                    Console.Write(".");
                }
            }
            Console.WriteLine();
        }

    }














}


