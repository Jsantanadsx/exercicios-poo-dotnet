using System;

public abstract class Veiculo
{
    private string marca;
    private string modelo;

    public string Marca
    {
        get { return marca; }
        set { marca = value; }
    }

    public string Modelo
    {
        get { return modelo; }
        set { modelo = value; }
    }

    public abstract void Mover();
}