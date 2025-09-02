using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TallerdeCsharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Escribir mensaje 
            Console.WriteLine("Bienvenido a C#");

            //-- Definir variables --
            int a, b, producto;
            // --Entrada de datos -- 
            Console.WriteLine("Ingrese primer numero:");
            //Guardar un valor de la consola
            //a= int.Parse(Console.ReadLine());
            a=Convert.ToInt32(Console.ReadLine());
            //a=int.TryParse(Console.ReadLine()); // Boolean True o False 
            Console.WriteLine("Ingrese segundo numero:");
            //Guardar un valor de la consola
            //b = int.Parse(Console.ReadLine());
            b = Convert.ToInt32(Console.ReadLine());
            //a = int.TryParse(Console.ReadLine()); // Boolean True o False 

            //--Proceso -- 
            producto = a * b;
            Console.WriteLine("El producto es: ");
            //-- Salida Datos --
            Console.WriteLine("El producto es: " + producto);
            Console.WriteLine($"El  producto de {a} * {b} ={producto}");


            //Detener la pantalla para mostrar el resultado
            Console.ReadKey();
        }
    }
}
