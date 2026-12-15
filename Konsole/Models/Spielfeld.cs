namespace GameOfLife;

public class Spielfeld
{
    public char[][] Matrix {get; set;}

    private int Zeilen { get;}
    private int Spalten { get;}

    public Spielfeld(int anzahlZeilen, int anzahlSpalten)
    {
        Zeilen = anzahlZeilen;
        Spalten = anzahlSpalten;

        Matrix = new char[anzahlZeilen][];

        for (int z = 0; z < anzahlZeilen; z++)
        {
           
            Matrix[z] = new char[anzahlSpalten];

            for (int s = 0; s < anzahlSpalten; s++)
            {
              
                Matrix[z][s] = '.';

            }
        }
    }
        


        public bool IsInField(int zeile, int spalte)
    {
        if (zeile < 0 || spalte < 0 || spalte >= Spalten || zeile >= Zeilen)
        {
            return false;
        }
        return true;
    }



    public bool IsAlive(int zeile, int spalte)
    {
    

        if (Matrix[zeile][spalte]== '#')
        {
            return true;


        }

        return false;
    }


    public int CountNeighbors(int zeile, int spalte)
    {
        int anzahl =0;

        if(IsAlive(zeile -1, spalte -1) )
        {
            anzahl++;
        }

        if(IsAlive(zeile -1, spalte))
        {
            anzahl++;
        }


        if(IsAlive(zeile -1, spalte +1))
        {
            anzahl++;
        }

        if(IsAlive(zeile, spalte -1))
        {
            anzahl++;
        }

        if(IsAlive(zeile, spalte +1))
        {
            anzahl++;
        }

        if(IsAlive(zeile +1, spalte -1))
        {
            anzahl++;
        }

        if(IsAlive(zeile +1, spalte))
        {
            anzahl++;
        }

        if(IsAlive(zeile +1, spalte +1))
        {
            anzahl++;
        }


       return anzahl;
    }

    
    public void nextGeneration()
    {

    char [][] neueMatrix = new char[Zeilen][];

    for (int z = 0; z < Zeilen; z++)
    {
        neueMatrix[z] = new char[Spalten];

        for (int s = 0; s < Spalten; s++)
        {
            
            bool alive = IsAlive(z, s);
            int neighbors = CountNeighbors(z, s);


            if (alive && (neighbors == 2 || neighbors == 3))
            {
                neueMatrix[z][s] = '#';
            }
            else if (!alive && neighbors == 3)
            {
                neueMatrix[z][s] = '#';
            }
            else
            {
                neueMatrix[z][s] = '.';
            }

        
           
            
    }

    }}




     public void Draw()
    {
        for (int z = 0; z < Zeilen; z++)
        {
            for (int s = 0; s < Spalten; s++)
            {
                Console.Write(Matrix[z][s]);
            }
            Console.WriteLine();
        }
    }




    public char[][] Export ()
    {
        return Matrix;
    }

  
}
// die Regeln noch definieren, wie die nächste Generation erstellt wird
// Start wie groß soll das Spielfeld sein max 20, in der Konsole eingeben können
// Benutzer soll die Möglichkeit haben, die Anfangsgeneration selber in der Konsole eingeben zu können also # oder . 
// Von der Ausgangsgeneration immer weiter die nächste Generation berechnen und in der Konsole ausgeben, bis der Benutzer das Programm beendet.
