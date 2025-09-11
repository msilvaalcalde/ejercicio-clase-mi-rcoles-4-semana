using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ejercicio2_semana_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int NumeroGenerado = rnd.Next(1, 6);
            Console.WriteLine("Ingrese su nombre");
            string nombre=Console.ReadLine();//nombre=juan
            if (nombre.All(char.IsLetter))
            {
                Console.WriteLine("el premio se mostrara en...");
                Thread.Sleep(800);//Detiene el proceso del tiempo en ms
                Console.WriteLine("3");
                Thread.Sleep(800);
                Console.WriteLine("2");
                Thread.Sleep(800);
                Console.WriteLine("1");
                Thread.Sleep(800);           
                Console.WriteLine("El N es:" + NumeroGenerado);
                switch (NumeroGenerado)// numerogenerado=2
                {
                    case 1:
                        Console.WriteLine(" 0 soles");
                        break;
                    case 2:
                        Console.WriteLine(" 5 soles");
                        break;
                    case 3:
                        Console.WriteLine("10 soles");
                        break;
                    case 4:
                        Console.WriteLine(" 20 soles");
                        break;
                    case 5:
                        Console.WriteLine("50 soles");
                        break;
                    default: //elso, alternativo
                        break;
                }
            }
            else { Console.WriteLine("NOMBRE NO VALIDO"); }
        }
    }
}
