using System;

public abstract class Funcionario
{
    public string Nome { get; set; }
    public double SalarioBase { get; set; }

    public abstract double CalcularSalarioFinal();
}