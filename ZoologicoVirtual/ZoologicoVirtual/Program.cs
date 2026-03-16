using System;

class Program
{
    static void Main(string[] args)
    {
        Cachorro cachorro = new Cachorro("Bolt");
        Gato gato = new Gato("Zacarias");

        cachorro.EmitirSom();
        gato.EmitirSom();
    }
}