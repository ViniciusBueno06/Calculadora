using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculadora
{
    internal class Program
    {
        static public void Main(string[] args)
        {
            Console.WriteLine("Qual operação deseja fazer\n");

            Console.WriteLine("1-Adição");
            Console.WriteLine("2-Subtração");
            Console.WriteLine("3-Multiplicação");
            Console.WriteLine("4-Divisão");
            int operation = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite o primeiro numero da operação");
            int num1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Digite o segundo numero da operação");
            int num2 = int.Parse(Console.ReadLine());
            int result=0;
            Calculation calculo = new Calculation(); // Usando um acessador para extrair os metodos da classe Calculation

            switch (operation)
            {
                case 1:
                    result = calculo.Sum(num1, num2);
                    
                    break;
                case 2:
                    result = calculo.Subt(num1, num2);
                    break;
                case 3:
                    result = calculo.Mult(num1, num2);
                    break;
                case 4:
                    result = calculo.Div(num1, num2);
                    break;
            }
            Console.WriteLine("Resultado da Operação: "+result);
        }
        public class Calculation
        {
            public int result;
            public int Sum(int num1, int num2)
            {
                result = num1 + num2;
                return result;
            }
            public int Subt(int num1, int num2)
            {
                return num1 - num2;
            }
            public int Mult(int num1, int num2)
            {
                return num1 * num2;
            }
            public int Div(int num1, int num2)
            {
                return num1 / num2;
            }

        }


    }
}
