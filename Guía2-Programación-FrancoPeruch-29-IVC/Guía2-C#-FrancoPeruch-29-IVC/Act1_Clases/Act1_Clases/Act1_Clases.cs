internal class Act1_Clases
{
    private static void Main(string[] args)
    {
        //Variable
        int d;

        //Solicitar datos
        Console.WriteLine("Escriba un número de un día de la semana: ");
        d = Convert.ToInt32(Console.ReadLine());

        //Switch
        switch (d)
        {
            case 1:
                Console.WriteLine("Lunes");
                break;
            case 2:
                Console.WriteLine("Martes");
                break;
            case 3:
                Console.WriteLine("Miércoles");
                break;
            case 4:
                Console.WriteLine("Jueves");
                break;
            case 5:
                Console.WriteLine("Viernes");
                break;
            case 6:
                Console.WriteLine("Sábado");
                break;
            case 7:
                Console.WriteLine("Domingo");
                break;
            default:
                Console.WriteLine("Número fuera de 1 al 7");
                break;

        } 
    }
}