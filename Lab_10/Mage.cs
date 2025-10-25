using Lab_10;

public class Mage : IUnit
{
    public string Name { get; private set; }
    public int Health { get; private set; }

    public Mage(string name)
    {
        Name = name;
        Health = 75;
    }

    public void Attack(IUnit target)
    {
        Console.WriteLine($"{Name} взмахивает посохом {target.Name}!");
    }
}