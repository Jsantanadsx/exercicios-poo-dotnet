using System;

public class Desenvolvedor : Funcionario
{
    public override double CalcularSalarioFinal()
    {
        return SalarioBase + (SalarioBase * 0.10);
    }
}