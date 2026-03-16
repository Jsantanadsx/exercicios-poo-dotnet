using System;

public abstract class Produto
{
    private string nome;
    private double precoBase;

    public string Nome
    {
        get { return nome; }
        set { nome = value; }
    }

    public double PrecoBase
    {
        get { return precoBase; }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("O preço não pode ser negativo.");
            }
            else
            {
                precoBase = value;
            }
        }
    }

    public abstract double CalcularDesconto();
}