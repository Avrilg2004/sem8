using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace ejer1sem8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int suma = suma4();
            Console.WriteLine("\nSuma: " +suma);
        }
        static void suma1(int a, int b)
        {
            //vacio con parametro
            Console.WriteLine("\nSuma: " + (a + b));
        }
        static int suma2(int a, int b)
        {
            //retorno con parametro
            int resul = a + b;
            return resul;
        }
        static void suma3()
        {
            //vacio sin parametro
            Console.WriteLine("Ingrese el primer numero: ");
            int x = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el segundo numero: ");
            int y = int.Parse(Console.ReadLine());
            suma1(x, y);
            Console.WriteLine("\nSuma: " + suma2(x, y));
        }
        static int suma4()
        {
            Console.WriteLine("Ingrese el primer numero: ");
            int x = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el segundo numero: ");
            int y = int.Parse(Console.ReadLine());
            return x + y;
            
        }
    }
}
