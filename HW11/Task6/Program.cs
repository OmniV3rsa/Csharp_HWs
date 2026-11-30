class Program
{
    static void Main()
    {
        Monster monster = new Monster("Гоблин", 30);
        monster.Died += LogDeath;
        monster.Died += PrintExperience;
        monster.TakeDamage(15);
        monster.TakeDamage(20);
    }

    static void LogDeath(string name)
    {
        Console.WriteLine($"[Лог] Монстр {name} убит");
    }

    static void PrintExperience(string name)
    {
        Console.WriteLine($"[Опыт] +50 за {name}");
    }
}

class Monster
{
    public string Name;
    public int HP;
    public event Action<string>? Died;

    public Monster(string name, int hp)
    {
        Name = name;
        HP = hp;
    }

    public void TakeDamage(int damage)
    {
        if (HP == 0)
        {
            return;
        }

        HP = Math.Max(0, HP - damage);
        if (HP == 0)
        {
            Died?.Invoke(Name);
        }
    }
}
