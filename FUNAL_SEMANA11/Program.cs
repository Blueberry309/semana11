using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FUNAL_SEMANA11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*byte edad;
            //Declarar arreglo
            //  |
            //  v
            byte[] Edades;
            // Asignar tamaño al arreglo
            Edades = new byte[5];
            //De esta forma es en una sola linea
            string[] nombres = new string[5];

            /* Si se pide dato al usuario: 
            int CantidadPersonas
            Console.Write ("Ingrese cantidad de perosnas");
            CantidadPersonas = Convert.ToInt32(Console.ReadLine);
            Edades = new bye [CantidadPersonas]
            */
            //Dar nosotros las variables:
            string[] nombres = new string[5] { "Juan", "Ricardo", "Maria", "Job", "Lucia" };
            //Asi el programa interpreta solo la cantidad:
            int[] edades = new int[] { 1, 2, 3, 4, 5 };
            double [] Precio = {25.5, 20, 15.30, 41};
            /*
            //Ingresar los datos al arreglo de solo uno en especifico Ejem Ricardo:
            string[] Apellidos = new string[5];
            Console.WriteLine("Ingrese su apellido");
            Apellidos[1] = Console.ReadLine();
            */
            string[] Apellidos = new string[5];
            /*
             or for (int i = 0; i < 5; i++)
             */
            for (int i = 0; i < Apellidos.Length; i++)
            {
                Console.WriteLine("Ingresa apellido {0}:", i);
                Apellidos[i]=Console.ReadLine();
            }
            //Para datos mas grandes: 
            // o for (int r = 0; r < 5;r++)
            // Console.WriteLine($"Nombre y apellido: {nombres[r]} {Apellidos[r]}");
            Console.WriteLine($"Nombre y apellido: {nombres[0]} {Apellidos[0]}");
            Console.WriteLine($"Nombre y apellido: {nombres[1]} {Apellidos[1]}");
            Console.WriteLine($"Nombre y apellido: {nombres[2]} {Apellidos[2]}");
            Console.WriteLine($"Nombre y apellido: {nombres[3]} {Apellidos[3]}");
            Console.WriteLine($"Nombre y apellido: {nombres[4]} {Apellidos[4]}");




        }
    }
}
