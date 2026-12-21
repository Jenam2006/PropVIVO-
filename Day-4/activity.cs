class Character{
  public virtual void Attack(){
    Console.WriteLine("character attack");

    
  }
}
interface Ifly {
    void fly();
    }

class warrior:Character{
    public override void Attack(){
        Console.WriteLine("attack with sword");
    }
}

class mage:Character{
    public override void Attack(){
        Console.WriteLine("mage Attack");
    }
}

class Abc : Ifly
{
    public void fly()
    {
        Console.WriteLine("i can fly");
    }
}

class Activity{

static void Main(){
Character p1 = new warrior();
Character p2 = new mage();

p1.Attack();
p2.Attack();

        Ifly obj = new Abc();
        obj.fly();

}
}