internal class Act4_Casa
{
    private static void Main(string[] args)
    {
        double cm, resul;
        int op;
        Console.WriteLine("=====CONVERSOR DE MEDIDAS=====");
        Console.WriteLine("Ingrese la cantidad en centímetros: ");
        cm = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Seleccione a qué desea convertir:");
        Console.WriteLine("METROS: 1");
        Console.WriteLine("PIES: 2");
        Console.WriteLine("PULGADAS: 3");
        op = Convert.ToInt32(Console.ReadLine());

        switch (op)
        {
            case 1:
                resul = cm / 100;
                Console.WriteLine("Equivale a " + resul + " metros");
                break;
            case 2:
                resul = cm / 30.48;
                Console.WriteLine("Equivale a " + resul + " pies");
                break;
            case 3:
                resul = cm / 2.54;
                Console.WriteLine("Equivale a " + resul + "pulgadas");
                break;
            default:
                Console.WriteLine("Opción inválida");
                break;
        }
    }
}