internal class Act2_Clases
{
    private static void Main(string[] args)
    {
        //Variable
        int n1;
        int n2;
        int op;
        Console.WriteLine("=====MENÚ DE OPCIONES=====");
        Console.WriteLine("Opciones: ");
        Console.WriteLine("-SUMA: 1");
        Console.WriteLine("-RESTA: 2");
        Console.WriteLine("-MULTIPLICACIÓN: 3");
        Console.WriteLine("-DIVISIÓN: 4");
        //Solicitar datos
        Console.WriteLine("Escriba un número: ");
        n1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Escriba otro número: ");
        n2 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Elija una opción: ");
        op = Convert.ToInt32(Console.ReadLine());

        //Switch
        switch (op)
        {
            case 1:
                Console.WriteLine("La suma es: "+(n1+n2));
                break;
            case 2:
                Console.WriteLine("La resta es: "+(n1-n2));
                break;
            case 3:
                Console.WriteLine("La multiplicación es: " + (n1*n2));
                break;
            case 4:
                Console.WriteLine("La división es: " + (n1/n2));
                break;
            default:
                Console.WriteLine("Opción fuera de los parámetros");
                break;
        }
    }
}