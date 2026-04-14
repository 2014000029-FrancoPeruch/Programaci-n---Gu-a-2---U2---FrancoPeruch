internal class Act3_Clases
{
    private static void Main(string[] args)
    {
        //Variable
        string l;

        //Solicitar datos
        Console.WriteLine("Elija una letra: ");
        l = Console.ReadLine();

        //Switch
        switch (l)
        {
            case "A":
                Console.WriteLine("EXCELENTE");
                break;
            case "B":
                Console.WriteLine("BUENO");
                break;
            case "C":
                Console.WriteLine("REGULAR");
                break;
            case "D":
                Console.WriteLine("DEFICIENTE");
                break;
            case "F":
                Console.WriteLine("REPROBADO");
                break;
            default:
                Console.WriteLine("Opción fuera de los parámetros");
                break;
        }
    }
}