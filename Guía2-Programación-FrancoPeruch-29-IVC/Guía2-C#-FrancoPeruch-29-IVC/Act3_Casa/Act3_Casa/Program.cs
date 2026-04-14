internal class Program
{
    private static void Main(string[] args)
    {
        int p, t, cant, sec;
        Console.WriteLine("=====ESTADIO DOROTEO GUAMUCH FLORES=====");
        Console.WriteLine("Seleccione sector:");
        Console.WriteLine("PALCO (Q300): 1");
        Console.WriteLine("TRIBUNA (Q115): 2");
        Console.WriteLine("PREFERENCIA (Q60): 3");
        Console.WriteLine("GENERALES (Q40): 4");
        sec = Convert.ToInt32(Console.ReadLine());
        Console.Write("Ingrese cantidad de entradas: ");
        cant = Convert.ToInt32(Console.ReadLine());


        switch (sec)
        {
            case 1: 
                p = 300; 
                break;
            case 2: 
                p = 115; 
                break;
            case 3: 
                p = 60; 
                break;
            case 4: 
                p = 40; 
                break;
            default:
                Console.WriteLine("Sector inválido");
                return;
        }

        t = p * cant;
        Console.WriteLine("Total a pagar es: Q" + t);

    }
}