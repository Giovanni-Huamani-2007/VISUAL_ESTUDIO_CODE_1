using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICA_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string ventas, result;
            double SueldoMensual, SueldoFinal;
            Console.WriteLine("¿Cuanto ganas al mes?:");
            SueldoMensual = double.Parse(Console.ReadLine());
            Console.WriteLine("¿Vendio mas de 3 productos?: ");
            Console.WriteLine("Si");
            Console.WriteLine("No");
            ventas = Console.ReadLine();
            if (ventas == "Si")
            {
                result = "Felicidades tendra un 10% adicional";
                SueldoFinal = SueldoMensual * 1.10;
                Console.WriteLine("Tiene un sueldo de : " + SueldoFinal);
                Console.ReadKey();
            }
            else
            {
                result = "No tiene descuento";
                SueldoFinal = SueldoMensual;
                Console.WriteLine("Tiene un sueldo de : " + SueldoFinal);
                Console.ReadKey();
            }
        }
    }
}
