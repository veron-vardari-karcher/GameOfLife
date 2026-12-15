
using GameOfLife.CLI.Game;
namespace GameOfLife.Tests.Game;

public class PlayingFieldTests
{
    [Fact]
    public void CountNeighbors_CenterCell_ShouldCountThreeAliveNeighbors()
    {
         //arrange richtet alles (Grundgerüst)
        var field = new PlayingField(3, 3);
            field.SetCellState(0, 0, true);
            field.SetCellState(0, 1, true);
            field.SetCellState(1, 0, false);
            field.SetCellState(1, 1, false);
        var expected = 2;

        //act Sachen ausführen
        int neighbors = field.CountNeighbors(1, 1);

        //assert hier reagiert man auf das ergebnis
        Assert.Equal(expected, neighbors);
    }
    }


