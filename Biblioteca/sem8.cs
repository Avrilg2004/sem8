using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    public class sem8
    {
        public void suma(int a, int b)
        {
            Console.WriteLine("Suma: " + (a+b));
        }
        public void resta(int a, int b)
        {
            Console.WriteLine("Suma: " + (a - b));
        }
        public void multi(int a, int b)
        {
            Console.WriteLine("Multiplicación: " + (a * b));
        }
        public void divi(int a, int b)
        {
            Console.WriteLine("División: " + (a / b));
            if (b != 0) 
            Console.WriteLine("\nDivisión: " + (a/b) );
            else 
            Console.WriteLine("ERROR, No se puede dividir entre 0 ");
        }
    }
}
