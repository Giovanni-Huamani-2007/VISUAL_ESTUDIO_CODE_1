using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICA_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Coloque el precio del televisor: ");
            double precio = double.Parse(Console.ReadLine());
            double descuento = precio * 0.02;
            double precioFinal = precio - descuento;
            Console.WriteLine("Tienes un 2% de descuento, por lo cual se descuenta el : " + descuento);
            Console.WriteLine("Precio final del televisor es: " + precioFinal);
            Console.ReadKey();
        }
    }
}
