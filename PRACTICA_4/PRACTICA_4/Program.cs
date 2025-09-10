using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICA_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Coloque la cantidad de metros de la pared: ");
            double metros = double.Parse(Console.ReadLine());
            double cm = metros * 100;
            Console.WriteLine("La cantidad de cm es : " + cm);
            Console.ReadKey();
        }
    }
}