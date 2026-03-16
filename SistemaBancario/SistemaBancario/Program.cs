using System;

class Program
{
    static void Main(string[] args)
    {
        ContaCorrente cc = new ContaCorrente();
        ContaPoupanca cp = new ContaPoupanca();

        Console.WriteLine("=== Conta Corrente ===");
        cc.Depositar(1000);
        cc.Sacar(500);
        Console.WriteLine("Saldo: " + cc.Saldo);

        Console.WriteLine();

        Console.WriteLine("=== Conta Poupança ===");
        cp.Depositar(1000);
        cp.Sacar(500);
        Console.WriteLine("Saldo: " + cp.Saldo);
    }
}