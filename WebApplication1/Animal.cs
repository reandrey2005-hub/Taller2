using System;

public abstract class Animal : Iservivo
{
    public string Nombre { get; set; }
    public Animal(string nombre)
    {
        Nombre = nombre;
    }


public abstract void Comer();
public abstract void Dormir();

public abstract void HacerSonido();

public void Respirar()
{
    Console.WriteLine($"{Nombre} está respirando.");
    }
}