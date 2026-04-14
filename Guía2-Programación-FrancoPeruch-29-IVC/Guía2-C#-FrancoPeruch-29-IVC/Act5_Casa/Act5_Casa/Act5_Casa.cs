internal class Act5_Casa
{
    private static void Main(string[] args)
    {
        int cant, op;
        double pb, piv, t, desc, tp;
        string fp;

        pb = 650;

        Console.WriteLine("=====VENTA DE IMPRESORAS=====");
        Console.WriteLine("Ingrese la cantidad de impresoras a comprar: ");
        cant = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Seleccione forma de pago:");
        Console.WriteLine("EFECTIVO (10%): 1");
        Console.WriteLine("TARJETA DE CRÉDITO (5%): 2");
        Console.WriteLine("VALE DE REGALO (15%): 3");
        op = Convert.ToInt32(Console.ReadLine());

        piv = pb * 1.12;

        t = piv * cant;

        switch (op)
        {
            case 1:
                desc = t * 0.10;
                fp = "Efectivo";
                break;

            case 2:
                desc = t * 0.05;
                fp = "Tarjeta de crédito";
                break;

            case 3:
                desc = t * 0.15;
                fp = "Vale de regalo";
                break;

            default:
                Console.WriteLine("Opción inválida");
                return;
        }

        tp = t - desc;

        Console.WriteLine("=====T&S, S.A.=====");
        Console.WriteLine("Cantidad: " + cant);
        Console.WriteLine("Precio unitario con IVA: Q" + piv);
        Console.WriteLine("Total sin descuento: Q" + t);
        Console.WriteLine("Forma de pago: " + fp);
        Console.WriteLine("Descuento: Q" + desc);
        Console.WriteLine("Total a pagar: Q" + tp);
        Console.WriteLine("=====GRACIAS POR SU COMPRA=====");
    }
}
