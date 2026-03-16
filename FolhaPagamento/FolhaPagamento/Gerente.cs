using System;

public class Gerente : Funcionario
{
    public override double CalcularSalarioFinal()
    {
        return SalarioBase + (SalarioBase * 0.20);
    }
}