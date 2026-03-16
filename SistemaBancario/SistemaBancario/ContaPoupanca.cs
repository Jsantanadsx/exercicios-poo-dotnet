using System;

public class ContaPoupanca : ContaBancaria
{
    public override void Sacar(double valor)
    {
        if (valor <= saldo)
        {
            saldo -= valor;
            Console.WriteLine($"Saque de R$ {valor} realizado na poupança.");
        }
        else
        {
            Console.WriteLine("Saldo insuficiente na poupança.");
        }
    }
}