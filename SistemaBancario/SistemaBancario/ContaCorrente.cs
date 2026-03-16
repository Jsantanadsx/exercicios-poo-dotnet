using System;

public class ContaCorrente : ContaBancaria
{
    public override void Sacar(double valor)
    {
        double taxa = 15;
        double total = valor + taxa;

        if (total <= saldo)
        {
            saldo -= total;
            Console.WriteLine($"Saque de R$ {valor} realizado com taxa de R$ {taxa}.");
        }
        else
        {
            Console.WriteLine("Saldo insuficiente para saque com taxa.");
        }
    }
}