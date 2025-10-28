using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SegundaHora
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] num = new int[5];

            for (int i = 0; i < num.Length; i++)
            {
                Console.Write($"Ingrese numero {i + 1}:");
                num[i]=int.Parse(Console.ReadLine());
            }
            Console.WriteLine("\nLista de numeros ingresados: ");
            foreach (int i in num) { Console.WriteLine(i+" "); }
            Console.ReadKey();
        }
    }
}
