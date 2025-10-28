using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese la cantidad de numeros: ");
            int cant = int.Parse(Console.ReadLine());

            int[] num = new int[cant];
            int suma = 0;

            for (int i = 0; i < cant; i++)
            {
                Console.WriteLine($"Ingrese numero {i + 1}: ");
                num[i]= int.Parse(Console.ReadLine());
                suma += num[i];
            }
            Console.Write("Numeros ingresados: ");
            foreach (int i in num) 
                Console.Write(i + "");

            Console.WriteLine("\n\nSuma total: "+suma);

        }
    }
}
