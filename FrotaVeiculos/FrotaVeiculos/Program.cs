using System;

class Program
{
    static void Main(string[] args)
    {
        Carro carro = new Carro();
        carro.Marca = "Honda";
        carro.Modelo = "NSX";

        Moto moto = new Moto();
        moto.Marca = "Honda";
        moto.Modelo = "GC160";

        Console.WriteLine($"Carro: {carro.Marca} {carro.Modelo}");
        carro.Mover();

        Console.WriteLine();

        Console.WriteLine($"Moto: {moto.Marca} {moto.Modelo}");
        moto.Mover();
    }
}