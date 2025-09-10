using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace PRACTICA_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double total;
            Console.Write("Cuál es la densidad: ");
            double densidad = double.Parse(Console.ReadLine());
            Console.Write("Cuál es la gravedad: ");
            double gravedad = double.Parse(Console.ReadLine());
            Console.Write("Cuál es la altura: ");
            double altura = double.Parse(Console.ReadLine());
            total = densidad * gravedad * altura;
            Console.WriteLine("El resultado es: " + total);
            Console.ReadKey();
        }
    }
}
