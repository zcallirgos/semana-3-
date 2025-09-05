using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicios___fundamentos_de_algoritmos
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // que lea e imprima los nombres , edad , estatura 
            // de un alumno y determine su año de nacimiento 

            // entrada ( declarar variables ) 
            string nombres;    // a-z 1-9 
            int edad;          // 18 
            float estatura;    // 1.80 
            int anio;          // 
 // proceso ( logica ) 
            Console.WriteLine("Ingrese sus nombres");
            nombres = Console.ReadLine();// leer lineas en la consola 

           Console.ReadLine(); // leer lineas en la consola 
            Console.Beep(800, 700); // sonido 
            Console.WriteLine("Ingrese su edad ");

            edad = int.Parse(Console.ReadLine());//leer lineas en la consola 
            Console.WriteLine("Ingrese su estatura");

            estatura = float.Parse(Console.ReadLine());// leer ineas en la consola 
           
            anio = 2025 - edad; // 2025 -30 

            // salida ( imprimir los resultados ) 
            Console.WriteLine("Binevendio!!!");
            Console.WriteLine(nombres+ "tu edad es :" + edad+"años");
            Console.WriteLine("y tu año de nacimiento es :" + anio);
        }
    }
}
