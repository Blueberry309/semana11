using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioVocales
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string Letra;
            string[] Vocales = new string[5]{ "a","e","i","o","u"};
            Console.WriteLine("Ingrese una letra: ");
            Letra = Console.ReadLine().ToLower();
            if (Letra == Vocales[0] || Letra == Vocales[1] || Letra == Vocales[2] || Letra == Vocales[3] || Letra == Vocales[4])
            {
                Console.WriteLine("La letra ingresada es una vocal");
            }
            else {
                Console.WriteLine("La letra no es una vocal");
            }
            
            
        }
    }
}
