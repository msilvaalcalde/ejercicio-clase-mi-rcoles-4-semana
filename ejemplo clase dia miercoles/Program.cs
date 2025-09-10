using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejemplo_clase_dia_miercoles
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Elabore un programa que calculque el IMC( indice de masa corporal)
            //el peso y la altura y determine si es o no optimo para
            //Interpretacion del IMC es optimo si se encuentra


            //Entrada( declara datos necesarios para resolver el problema )

            float peso, altu, IMC; //87.5
            Console.WriteLine("Ingrese su peso:");
            peso = float.Parse(Console.ReadLine());       //Leer strings
            Console.WriteLine("Ingrese su altura");
            altu=float.Parse(Console.ReadLine());    //Leer strings

            
            //Proceso(logica de programacion para resolver problemas)
            IMC=peso / (altu*altu); //imc= 40.7

            //Salida (Mostrar el resultado)
            Console.WriteLine("Tu IMC es:" + IMC);
            if (IMC>=30) //IMC>30
            {
                Console.ForegroundColor=ConsoleColor.Red;
                Console.WriteLine("Obesidad");
                Console.ResetColor();  

            }
            else if (IMC >= 25) //IMC>25
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Sobrepeso");
                Console.ResetColor();
            }
            else if (IMC >= 18.5) //IMC>18.5
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Peso normal");
                Console.ResetColor();
            }
            else if (IMC <= 18.5) //IMC>30
            {
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                Console.WriteLine("Bajo Peso");
                Console.ResetColor();
            }

            
        }
    }
}
