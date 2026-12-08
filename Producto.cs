using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;

namespace Trabajo_de_tieda_escolar
{
    internal class Producto
    {

        private int codigo;

        public int Codigo
        {
            get { return codigo; }
            
        }
        private string nombre;

        public string Nombre
        {

            get { return nombre; }

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {

                    Console.WriteLine("es obligatorio");


                } else
                {

                        nombre = value;
                    
                }


            }
        }

        private int precio;

        public int Precio
        {
            get { return precio; }

            set
            {
                if (value > 0)
                {
                    precio = value;
                }else
                {
                    Console.WriteLine("no se permiten numero negativos");
                }
            }
        }
        private int existencia;

        public int Existencia
        {
            get { return existencia; }
            set
            {

                if (value > 0)
                {
                    existencia = value;
                }
                else
                {
                    Console.WriteLine("no se puede poner numeros negativos");
                }


            }
        }


        public Producto ( int codigo,string nombre, int precio, int existencia)
        {
            this.codigo = codigo;
            Nombre = nombre;
            Precio = precio;
            Existencia = existencia;
        }

        public void Vender(int cantidad)
        {
            if (cantidad > 0 && cantidad <= existencia )
            {
                existencia = existencia - cantidad;
                    Console.WriteLine("Gracias por su compra");
            }
            else {

                Console.WriteLine("Se esta agotando disculpa");
            }

        }
        public void reabastecer (int cantidad)
        {


            if (cantidad > 0)
            {
                existencia = existencia + cantidad;
                Console.WriteLine("Reabastecido");
            }
        }

        public void MostrarInformacion()
        {
            Console.Write("Codigo: " + codigo);
            
            Console.WriteLine();
            Console.Write("NOMBRE: " + nombre);
            
            Console.WriteLine();
            Console.Write("PRECIO: " + "$" + precio);
            
            Console.WriteLine();
            Console.Write("Existencia: " + existencia);
            
            Console.WriteLine();

        }

      
    }
    
}
