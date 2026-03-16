using System;

class Program
{
    static void Main(string[] args)
    {
        ProdutoEletronico celular = new ProdutoEletronico();
        celular.Nome = "Notebook";
        celular.PrecoBase = 4500;

        ProdutoAlimenticio arroz = new ProdutoAlimenticio();
        arroz.Nome = "Arroz";
        arroz.PrecoBase = 30;

        Console.WriteLine("Produto: " + celular.Nome);
        Console.WriteLine("Desconto: R$ " + celular.CalcularDesconto());

        Console.WriteLine();

        Console.WriteLine("Produto: " + arroz.Nome);
        Console.WriteLine("Desconto: R$ " + arroz.CalcularDesconto());
    }
}