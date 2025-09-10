using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICA_VISUAL_ESTUDIO_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Hola, ¿Cual es tu nombre?");
            string nombre = Console.ReadLine();
            Console.Write("¿Cual es tu edad?");
            int edad = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("¿Cuál es tu estatura?");
            decimal estatura = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine($"Mi nombre es {nombre}, mi edad es de {edad} años y mi estatura es de {estatura:N2} cm");
        }
    }
}
