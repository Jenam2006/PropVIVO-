using System.Reflection.PortableExecutable;
//class Character
//{
//    public string Nmae;
//    public int Health = 100;
//}
//class Character
//{
//    public string Name;
//    public int Health = 100;
//    public Character(string name)
//    {
//        Name = name;
//    }
//}
//public int Health= 100;
//public int Health { get; private set;}= 100;
//public void TakeDamage(int damage)
//{
//    if (damage <= 0) return;
//    Health -= damage;
//}
//Character hero = new Character("Arjun");
//hero.TakeDamage(20);
//Console.WriteLine(hero.Health);
warrior w = new("Thor");
Mage m = new("Merlin");
w.Heavyslash();
m.CastFireball();
