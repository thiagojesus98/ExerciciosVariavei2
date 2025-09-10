using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace variável2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1) Variáveis inteiras e string
            int Idade = 25;
            string NomeCompleto = "João Silva"; 
            Console.WriteLine("Olá, meu nome é " + NomeCompleto + " e tenho " + Idade + " anos.");

            // 2) Alteração de valores em variáveis
            string Cidade = "São Paulo";
            Console.WriteLine("Cidade: " + Cidade);

            Cidade = "Rio de Janeiro"; 
            Console.WriteLine("Cidade: " + Cidade);

            // 3) Conversão de tipos
            string anoTexto = "2025";
            int ano = Convert.ToInt32(anoTexto);
            int nascimento = 2000;
            int idadeCalculada = ano - nascimento;

            Console.WriteLine("Idade calculada: " + idadeCalculada);

            // 4) Uso do DateTime
            DateTime hoje = DateTime.Now;
            Console.WriteLine("Ano: " + hoje.Year);
            Console.WriteLine("Mês: " + hoje.Month);
            Console.WriteLine("Dia: " + hoje.Day);

            // 5) Exercício misto (var, tipos e conversão)
            var Salario = 2500.75;
            var Empresa = "Sesi Itaquera"; 
            int SalarioInteiro = (int)Salario; 

            Console.WriteLine("Funcionário da empresa " + Empresa + " tem salário de " + Salario +
                              " (aproximadamente " + SalarioInteiro + " em inteiro).");

            Console.ReadKey();
        }
    }
}