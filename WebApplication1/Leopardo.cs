using System;

public class Leopardo : Animal
{
    public Leopardo(string nombre) : base (nombre)
    {}

    public override void Comer()
    {
        Console.WriteLine($"{Nombre}esta comiendo carne.");
    }
    public override void Dormir()
    {
        Console.WriteLine($"{Nombre} esta durmiendo en un arbol.");
    }

    public override void HacerSonido()
    {
        Console.WriteLine($"{Nombre} hace un rugido fuerte");
    }
}