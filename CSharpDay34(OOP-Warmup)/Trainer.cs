using System;

namespace CSharpDay34_OOP_Warmup_;

internal class Trainer
{
    public string Name { get; set; }
    public string Specialty { get; set; }

    public Trainer(string name, string specialty)
    {
        Name = name;
        Specialty = specialty;
    }

    void ShowProfile()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Specialty: {Specialty}");
    }

}
