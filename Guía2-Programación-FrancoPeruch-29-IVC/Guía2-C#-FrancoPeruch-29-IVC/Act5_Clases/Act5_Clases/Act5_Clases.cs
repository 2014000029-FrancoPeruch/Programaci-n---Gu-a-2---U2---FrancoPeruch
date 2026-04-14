internal class Act5_Clases
{
    private static void Main(string[] args)
    {
        //Variable
        int m;

        //Solicitar datos
        Console.WriteLine("Escriba un número de un mes: ");
        m = Convert.ToInt32(Console.ReadLine());

        //Switch
        switch (m)
        {
            case 1:
                Console.WriteLine("ENERO - 31 Días");
                break;
            case 2:
                Console.WriteLine("FEBRERO - 28 Días");
                break;
            case 3:
                Console.WriteLine("MARZO - 31 Días");
                break;
            case 4:
                Console.WriteLine("ABRIL - 30 Días");
                break;
            case 5:
                Console.WriteLine("MAYO - 31 Días");
                break;
            case 6:
                Console.WriteLine("JUNIO - 30 Días");
                break;
            case 7:
                Console.WriteLine("JULIO - 31 Días");
                break;
            case 8:
                Console.WriteLine("AGOSTO - 31 Días");
                break;
            case 9:
                Console.WriteLine("SEPTIEMBRE - 30 Días");
                break;
            case 10:
                Console.WriteLine("OCTUBRE - 31 Días");
                break;
            case 11:
                Console.WriteLine("NOVIEMBRE - 30 Días");
                break;
            case 12:
                Console.WriteLine("DICIEMBRE - 31 Días");
                break;
            default:
                Console.WriteLine("Número fuera de 1 al 12");
                break;

        }
    }
}