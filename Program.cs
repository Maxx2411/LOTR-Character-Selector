using System.Security.Cryptography.X509Certificates;
using System.Xml;

public class Character
{
    public string Name { get; set; }
    public int Health { get; set; } public int Power { get; set; }

    public Character(string name, int health, int power)
    {
        Name = name;
        Health = health;
        Power = power;
     } 
}
public class Aragorn : Character
{
    public Aragorn() : base("Aragorn", 100, 100) { }
    public string Skill()
    {
        return "Aragorn uses sword strike!";
    }
    
}
public class Gandalf : Character
{
    public Gandalf() : base("Gandalf", 80, 80) { }
    public string Skill()
    {
        return "Gandalf casts a lightning bolt!";
    }
}
public class Frodo : Character
{
    public Frodo() : base("Frodo", 60, 40) { }
    public string Skill()
    {
        return "Frodo uses the ring and becomes invisible!";
    }
}


class Program
{
    public static int ReadInt(string message)
    {
        int output;
        Console.WriteLine(message);
        string input = Console.ReadLine() ?? "";
        while (!int.TryParse(input, out output))
        {
            Console.WriteLine("Choose a hero:");
            input = Console.ReadLine() ?? "";
        }
        return output;
    }
    static void Main()
    {
        Aragorn Aragorn = new Aragorn();
        Gandalf Gandalf = new Gandalf();
        Frodo Frodo = new Frodo();
        int output;
        
        do
        {
            output = ReadInt("Choose a hero:\n1. Aragorn\n2. Gandalf\n3. Frodo");
        }
        while (output<1||output>3);
        string menu = output switch
        {
        1 => $"Aragorn, son of Arathorn, heir to the throne\n{Aragorn.Skill()}" +
        $"\nHealth:{Aragorn.Health}\nPower:{Aragorn.Power}",
        2=>$"Gandalf the Grey, the ancient spirit of the Maiar\n{Gandalf.Skill()}" +
        $"\nHealth:{Gandalf.Health}\nPower:{Gandalf.Power}",
        3=>$"Frodo Baggins, a Hobbit from the Shire\n{Frodo.Skill()}" +
        $"\nHealth:{Frodo.Health}\nPower:{Frodo.Power}",
        _ => "Choose a hero"
                };
        Console.WriteLine(menu);
    }
}