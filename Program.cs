using System.Net;
using System.Reflection.Emit;
using System.Security.Cryptography.X509Certificates;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Trabajo_de_tieda_escolar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("  TIENDA ESCOLAR  ");
            Console.WriteLine();
            Console.WriteLine("  Producto1 ");

            string nombre = "";
            for (; string.IsNullOrWhiteSpace(nombre);)
            {
                Console.Write("Nombre: ");
                nombre = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    Console.WriteLine("El nombre es obligatorio");
                }
            }
            int precio = 0;
            for (; precio <= 0;)
            {
                Console.Write("Precio: ");
                precio = int.Parse(Console.ReadLine());
                if (precio <= 0)
                {
                    Console.WriteLine("precio de ser positivo");
                }
            }
            Console.Write("Codigo: ");
            int codigo = int.Parse(Console.ReadLine());
            int existencia = -1;
            for (; existencia < 0;)
            {
                Console.Write("Existencia: ");
                existencia = int.Parse(Console.ReadLine());
                if (existencia < 0)
                {
                    Console.WriteLine("La existencia nopuede ser negativa");
                }
            }




            Producto p1 = new Producto(codigo, nombre, precio, existencia);
            Console.WriteLine();







            Console.WriteLine("  Producto2 ");


            string nombre1 = "";
            for (; string.IsNullOrWhiteSpace(nombre1);)
            {
                Console.Write("Nombre: ");
                nombre1 = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(nombre1))
                {
                    Console.WriteLine("El nombre es obligatorio");
                }
            }
            int precio1 = 0;
            for (; precio1 <= 0;)
            {
                Console.Write("Precio: ");
                precio1 = int.Parse(Console.ReadLine());
                if (precio1 <= 0)
                {
                    Console.WriteLine("precio de ser positivo");
                }
            }
            Console.Write("Codigo: ");
            int codigo1 = int.Parse(Console.ReadLine());
            int existencia1 = -1;
            for (; existencia1 < 0;)
            {
                Console.Write("Existencia: ");
                existencia1 = int.Parse(Console.ReadLine());
                if (existencia1 < 0)
                {
                    Console.WriteLine("La existencia nopuede ser negativa");
                }
            }


            Producto p2 = new Producto(codigo1, nombre1, precio1, existencia1);


            Console.WriteLine();
            Console.WriteLine("  Producto3 ");


            string nombre3 = "";
            for (; string.IsNullOrWhiteSpace(nombre3);)
            {
                Console.Write("Nombre: ");
                nombre3 = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(nombre3))
                {
                    Console.WriteLine("El nombre es obligatorio");
                }
            }
            int precio3 = 0;
            for (; precio3 <= 0;)
            {
                Console.Write("Precio: ");
                precio3 = int.Parse(Console.ReadLine());
                if (precio3 <= 0)
                {
                    Console.WriteLine("precio de ser positivo");
                }
            }
            Console.Write("Codigo: ");
            int codigo3 = int.Parse(Console.ReadLine());
            int existencia3 = -1;
            for (; existencia3 < 0;)
            {
                Console.Write("Existencia: ");
                existencia3 = int.Parse(Console.ReadLine());
                if (existencia3 < 0)
                {
                    Console.WriteLine("La existencia nopuede ser negativa");
                }
            }


            Producto p3 = new Producto(codigo3, nombre3, precio3, existencia3);

            Console.WriteLine();
            Console.WriteLine(" Historial de productos");


            Console.WriteLine();

            p1.MostrarInformacion();

            Console.WriteLine();

            p2.MostrarInformacion();

            Console.WriteLine();

            p3.MostrarInformacion();


            Console.WriteLine();
            int elige = 0;
            while (elige != 4  && elige != 5)
            {


                Console.WriteLine("Elige que quieres comprar");

                Console.WriteLine();
                Console.WriteLine("1. Producto 1");
                Console.WriteLine("2. Producto 2");
                Console.WriteLine("3. Producto 3");
                Console.WriteLine("4. seguir con rebastecimiento 4");
                Console.WriteLine("5. salir ");


                Console.WriteLine();
                elige = int.Parse(Console.ReadLine());

                switch (elige)
                {


                    case 1:

                        p1.Vender(10);
                        Console.WriteLine();
                    
                        p1.MostrarInformacion();

                        break;

                    case 2:

                        p2.Vender(10);
                        Console.WriteLine();
                       
                        p2.MostrarInformacion();

                        break;

                    case 3:

                        p3.Vender(10);
                        Console.WriteLine();
                       
                        p3.MostrarInformacion();
                        Console.WriteLine();

                        break;

                    case 4:
                        Console.WriteLine("Pasando al reabastecimiento");
                        break;
                    case 5:
                        Console.WriteLine("Saliendo del programa");
                        break;
                    default:
                        Console.WriteLine("no hay");
                        break;

                }
            }
            
            int opciones = 0;

                while (elige == 4 && opciones != 4)
                {
                    Console.WriteLine();
                    Console.WriteLine(" REABASTECER");
                    Console.WriteLine();
                    Console.WriteLine("1. Producto 1");
                    Console.WriteLine("2. Producto 2");
                    Console.WriteLine("3. Producto 3");
                    Console.WriteLine("4. salir 4");


                    Console.WriteLine();
                opciones = int.Parse(Console.ReadLine());


                switch (opciones)
                    {


                        case 1:

                            p1.reabastecer(5);
                            Console.WriteLine();
             
                        p1.MostrarInformacion();

                            break;

                        case 2:

                            p2.reabastecer(5);
                            Console.WriteLine();
                        

                        p2.MostrarInformacion();

                            break;

                        case 3:

                            p3.reabastecer(5);
                            Console.WriteLine();
                      
                        p3.MostrarInformacion();

                            break;

                        case 4:

                            break;

                        default:
                            Console.WriteLine("no hay");
                            break;

                    
                }

                }
        }

    }
}
