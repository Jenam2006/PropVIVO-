//Character hero1 = new Character();
//hero1.Name = "Arjun";
//Character hero2 = new Character();
//hero2.Name = "Maya";
//Console.WriteLine($"{hero1.Name} -HP:{hero1.Health}");
//Console.WriteLine($"{hero2.Name} -HP:{hero2.Health}");
//Character hero1 = new Character("Arjun");
//Console.WriteLine($"{hero1.Name} joined! HP:{hero1.Health}");
//
//class Character
//{
//    public string Nmae;
//    public int Health = 100;
//}
class Character
{
    public string Name;
    //public int Health = 100;
    public Character(string name)
    {
        Name = name;
    }

    public int Health = 100;
    public int Health { get; private set; } = 100;
    public void TakeDamage(int damage)
    {
        if (damage <= 0) return;
        Health -= damage;
    }
}
