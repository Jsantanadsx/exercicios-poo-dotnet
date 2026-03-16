using System;

public class ProdutoAlimenticio : Produto
{
    public override double CalcularDesconto()
    {
        return PrecoBase * 0.05;
    }
}