using System;

public class ProdutoEletronico : Produto
{
    public override double CalcularDesconto()
    {
        return PrecoBase * 0.10;
    }
}