using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace marcoslista3ex2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double valor1, valor2;

            Console.Write("Digite o primeiro valor: ");
            valor1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite o segundo valor: ");
            valor2 = Convert.ToDouble(Console.ReadLine());

            while (valor2 <= valor1)
            {
                Console.WriteLine("Erro! O segundo valor deve ser maior que o primeiro.");
                Console.Write("Digite novamente o segundo valor: ");
                valor2 = Convert.ToDouble(Console.ReadLine());
            }

            Console.WriteLine("Valores aceitos!");
            Console.WriteLine($"Primeiro valor: {valor1}");
            Console.WriteLine($"Segundo valor: {valor2}");
        }
    }
}
