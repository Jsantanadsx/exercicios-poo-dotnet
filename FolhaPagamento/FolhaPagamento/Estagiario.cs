using System;

public class Estagiario : Funcionario
{
    public override double CalcularSalarioFinal()
    {
        return SalarioBase + 150;
    }
}