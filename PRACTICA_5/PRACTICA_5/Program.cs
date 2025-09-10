using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICA_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("¿Cual es tu sueldo? : ");
            double sueldo = double.Parse (Console.ReadLine());
            double descuento = sueldo * 0.15;
            double sueldoFinal = sueldo + descuento;
            Console.WriteLine("Te aumentamos el 15% por lo cual se agrego: " + descuento);
            Console.WriteLine("Tu sueldo final es: " + sueldoFinal);
            Console.ReadKey();
        }
    }
}
