using System;

public class ContaBancaria
{
    protected double saldo;

    public double Saldo
    {
        get { return saldo; }
    }

    public void Depositar(double valor)
    {
        if (valor > 0)
        {
            saldo += valor;
            Console.WriteLine($"Depósito de R$ {valor} realizado.");
        }
        else
        {
            Console.WriteLine("Valor inválido para depósito.");
        }
    }

    public virtual void Sacar(double valor)
    {
        if (valor <= saldo)
        {
            saldo -= valor;
            Console.WriteLine($"Saque de R$ {valor} realizado.");
        }
        else
        {
            Console.WriteLine("Saldo insuficiente.");
        }
    }
}