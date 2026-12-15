using GameOfLife.Game;

namespace GameOfLife.Tests.Game;

public class CellTests
{
    [Fact]
    public void Cell_DefaultInitialization_ShouldNotBeAlive()
    {
        //arrange richtet alles Hin, Spielfeld wird erstellt
        Cell cell = null;
        var expected = false;

        //act Sachen ausführen
        cell = new Cell(0, 0);

        //assert hier reagiert man auf das ergebnis 
        Assert.Equal(expected, cell.IsAlive);

    }
}


