internal class Act1_Casa
{
    private static void Main(string[] args)
    {
        double rd;
        double ang;
        int op;

        Console.WriteLine("Ingrese el ángulo en grados: ");
        ang = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Opciones:");
        Console.WriteLine("-SENO: 1");
        Console.WriteLine("-COSENO: 2");
        Console.WriteLine("-TANGENTE: 3");
        Console.WriteLine("Seleccione una opción");
        op = Convert.ToInt32(Console.ReadLine());

        rd = ang * Math.PI / 180;

        switch (op)
        {
            case 1:
                Console.WriteLine("Seno: " + Math.Sin(rd));
                break;
            case 2:
                Console.WriteLine("Coseno: " + Math.Cos(rd));
                break;
            case 3:
                Console.WriteLine("Tangente: " + Math.Tan(rd));
                break;
            default:
                Console.WriteLine("Opción inválida");
                break;
        }
    }
}