using System;

class Program
{
    static void Main(string[] args)
    {
        Gerente gerente = new Gerente();
        gerente.Nome = "Jobson";
        gerente.SalarioBase = 15000;

        Desenvolvedor dev = new Desenvolvedor();
        dev.Nome = "Caio";
        dev.SalarioBase = 7850;

        Estagiario est = new Estagiario();
        est.Nome = "João";
        est.SalarioBase = 2000;

        Console.WriteLine("Funcionário: " + gerente.Nome);
        Console.WriteLine("Salário final: " + gerente.CalcularSalarioFinal());

        Console.WriteLine();

        Console.WriteLine("Funcionário: " + dev.Nome);
        Console.WriteLine("Salário final: " + dev.CalcularSalarioFinal());

        Console.WriteLine();

        Console.WriteLine("Funcionário: " + est.Nome);
        Console.WriteLine("Salário final: " + est.CalcularSalarioFinal());
    }
}