using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICA_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double PagoFinal, Habitación, Baño, Patio;
            string respuesta;
            Console.WriteLine("¿vive aqui?: ");
            respuesta = Console.ReadLine();
            if (respuesta == "Si")
            {
                Habitación = 30;
                Baño = 10;
                Patio = 15;
                PagoFinal = 55;
                Console.WriteLine("El pago final es de: " + PagoFinal);
                Console.ReadKey();
            }
            else
                Console.WriteLine("Usted no paga nd");
            Console.ReadKey();
        }
    }
}
