internal class Act4_Clases
{
    private static void Main(string[] args)
    {
        //Variable
        int op;
        Console.WriteLine("=====MENÚ DE OPCIONES=====");
        Console.WriteLine("Opciones: ");
        Console.WriteLine("-HAMBURGUESA: 1");
        Console.WriteLine("-PIZZA: 2");
        Console.WriteLine("-POLLO FRITO: 3");
        Console.WriteLine("-ENSALADA: 4");
        //Solicitar datos
        Console.WriteLine("Elija su pedido: ");
        op = Convert.ToInt32(Console.ReadLine());

        //Switch
        switch (op)
        {
            case 1:
                Console.WriteLine("Su pedido es Hamburguesa");
                break;
            case 2:
                Console.WriteLine("Su pedido es Pizza");
                break;
            case 3:
                Console.WriteLine("Su pedido es Pollo Frito");
                break;
            case 4:
                Console.WriteLine("Su pedido es Ensalada");
                break;
            default:
                Console.WriteLine("Opción fuera de los parámetros");
                break;
        }
    }
}