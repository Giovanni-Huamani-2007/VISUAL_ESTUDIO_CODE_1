using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICA_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double PreAuto, Impuesto, PreFinal;
            Console.WriteLine("Coloque el precio del auto: ");
            PreAuto = double.Parse(Console.ReadLine());
            Impuesto = PreAuto * 0.18;
            PreFinal = PreAuto + Impuesto;
            Console.WriteLine("El impuesto es de : " + Impuesto);
            Console.WriteLine("El precio final del auto es de: " + PreFinal);
            Console.ReadKey();
        }
    }
}
