using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Biblioteca;
namespace ejer1sem8
{
    internal class ejer5
    {
        static void main(string[] args)
        {
            sem8 s = new sem8(); //intancia
            int opc;
            string conti;

            do
            {
                Console.Clear();
                Console.WriteLine("BIENVENIDOS AL SISTEMAS DE CALCULADORA BASICA\n");
                Console.WriteLine("1. Sumar");
                Console.WriteLine("2. Restar");
                Console.WriteLine("3. Multiplicación ");
                Console.WriteLine("4. División ");
                Console.WriteLine("0. Salir\n ");

                do
                {
                    Console.WriteLine("Ingrese una opción: ");
                    opc = int.Parse(Console.ReadLine());
                    if (opc < 0 || opc > 4)
                        Console.WriteLine("ERROR. Opción no valida. Vuelve a ingresar\n");
                } while (opc < 0 || opc > 4);
                Console.WriteLine("Ingrese el primer número: ");
                int a = int.Parse(Console.ReadLine());
                Console.WriteLine("Ingrese el segundo número: ");
                int b = int.Parse(Console.ReadLine());
                switch (opc)
                {
                    case 0: Environment.Exit(0); break;
                    case 1:s.suma(a, b); break;
                    case 2: s.resta(a, b); break;
                    case 3: s.multi(a, b); break;
                    case 4: s.divi(a, b); break;
                }

                Console.WriteLine("\nDesea continuar? (y):");
                conti = Console.ReadLine();
            } while (conti == "y");
        }
        
    }
}
