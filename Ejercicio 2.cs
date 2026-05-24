using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== DIVISIÓN SEGURA ===");

            Console.WriteLine("Ingrese el dividendo: ");
            double dividendo = double.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese el divisor");
            double divisor = double.Parse(Console.ReadLine());

            double resultado;

            bool valido = Dividirseguro(dividendo,divisor, out resultado);

            if (valido)
            {
                Console.WriteLine($"Resultado: {resultado:F2}");
            }
            else
            {
                Console.WriteLine("No se puede dividir entre cero");
            }
        }
        static bool Dividirseguro(double dividendo, double divisor, out double resultado)
        {
            if (divisor == 0)
            {
                resultado = 0;
                return false;
            }
            resultado = dividendo / divisor;
            return true;
        }
    }
}
