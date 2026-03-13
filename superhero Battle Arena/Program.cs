// See https://aka.ms/new-console-template for more information
class program
{
        static void Main(string[] args)
        {
            Warrior w = new Warrior("Thor", 30, 100);
            Mage m = new Mage("Merlin", 25, 80);
            Archer a = new Archer("Robin", 20, 90);

            BaseHero[] heroes = { w, m, a };

            foreach (BaseHero hero in heroes)
            {
                hero.Introduce();
            }

            foreach (BaseHero hero in heroes)
            {
                hero.Attack();
            }

            w.heal();
            m.heal(30);

            if (w.health > 0)
                Console.WriteLine($"{w.name} is still alive");
            else
                Console.WriteLine($"{w.name} has been defeated");
        }
    }
public abstract class BaseHero
{
    public string name { set; get;}
    public int power { set; get;}
    public int health { set; get;}
    public BaseHero(string name, int power, int health)
    {
        this.name = name;
        this.power = power;
        this.health = health;
    }
    public void Introduce()
    {
        Console.WriteLine($"I am {name} with {health} HP and {power} power.");
    }
    public void heal(int amount)
    {
        health += amount;
        Console.WriteLine($"{name} heals for {amount} points. Current health: {health}");
    }
    public void heal()
    {
        health += 20;
        Console.WriteLine($"{name} healthed 20 PH!");
    }
    public abstract void Attack();
}
public class  Warrior : BaseHero
{
    public Warrior(string name, int power, int health):base(name , power , health)
    {
    }
    public override void Attack()
    {
        int damage = power * 2;
        Console.WriteLine($"{name} attacks with a sword causing {damage} damage");
    }
}
public class Mage : BaseHero
{
    public Mage(string name, int power, int health) : base(name, power, health)
    {
    }
    public override void Attack()
    {
        int damage = power * 3;
        Console.WriteLine($"{name} casts a fireball causing {damage} damage");
    }
}
public class Archer : BaseHero
{
   public Archer(string name, int power, int health) : base(name, power, health)
    {
    }
    public override void Attack()
    {
        int damage = power * 3;
        Console.WriteLine($"{name} Archer shoots an arrow causing {damage} damage");
    }
}