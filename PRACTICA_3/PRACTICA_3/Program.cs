using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICA_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Coloque la cantidad en soles: ");
            double soles = double.Parse(Console.ReadLine());
            double dolares = soles / 3.27;
            // Mostrar con 2 decimales usando interpolación de cadenas
            Console.WriteLine($"La cantidad es: {dolares:N2} dólares");
            Console.ReadKey();
        }
    }
}
