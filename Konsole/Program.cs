using GameOfLife;



int zeilen;
int spalten;

Console.WriteLine("Geben Sie die Anzahl der Zeilen ein (max 20):");
zeilen = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Geben Sie die Anzahl der Spalten ein (max 20):");
spalten = Convert.ToInt32(Console.ReadLine());

var feld = new Spielfeld(zeilen, spalten);

for(int z =0; z < zeilen; z++)
{
    
Console.Write($"Zeile {z}: ");

string eingabe = Console.ReadLine();

    for(int s =0; s < spalten; s++)

    {
        
        feld.Matrix[z][s] = eingabe[s];
    }

    
}



feld.Draw();

// auf git bei mir bringen 
// und dann auf Github hochladen

