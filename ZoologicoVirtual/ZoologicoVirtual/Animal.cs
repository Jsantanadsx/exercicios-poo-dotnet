using System;

public class Animal
{
    public string Nome { get; private set; }

    public Animal(string nome)
    {
        Nome = nome;
    }

    public virtual void EmitirSom()
    {
        Console.WriteLine("O animal faz um som.");
    }
}