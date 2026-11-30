using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Задача 4
        GameTimer timer = new GameTimer(3);
        timer.TimeUp += PrintTimeUp;
        timer.Tick();
        timer.Tick();
        timer.Tick();

        // Задача 5
        Weapon weapon = new Weapon();
        weapon.DamageModifier = dmg => dmg * 2;
        Console.WriteLine(weapon.Attack(10));
        weapon.DamageModifier = dmg => dmg + 5;
        Console.WriteLine(weapon.Attack(10));

        // Задача 6
        Monster monster = new Monster("Гоблин", 30);
        monster.Died += LogDeath;
        monster.Died += PrintExperience;
        monster.TakeDamage(15);
        monster.TakeDamage(20);

        // Задача 7
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        List<int> even = Filter(numbers, number => number % 2 == 0);
        List<int> greaterThanFive = Filter(numbers, number => number > 5);
        Console.WriteLine(string.Join(", ", even));
        Console.WriteLine(string.Join(", ", greaterThanFive));
    }

    static void PrintTimeUp()
    {
        Console.WriteLine("Время вышло!");
    }

    static void LogDeath(string name)
    {
        Console.WriteLine($"[Лог] Монстр {name} убит");
    }

    static void PrintExperience(string name)
    {
        Console.WriteLine($"[Опыт] +50 за {name}");
    }

    static List<int> Filter(List<int> numbers, Predicate<int> condition)
    {
        List<int> result = new List<int>();
        foreach (int number in numbers)
        {
            if (condition(number))
            {
                result.Add(number);
            }
        }

        return result;
    }
}

class GameTimer
{
    private int seconds;
    public event Action? TimeUp;

    public GameTimer(int seconds)
    {
        this.seconds = seconds;
    }

    public void Tick()
    {
        if (seconds <= 0)
        {
            return;
        }

        seconds--;
        if (seconds == 0)
        {
            TimeUp?.Invoke();
        }
    }
}

class Weapon
{
    public Func<int, int>? DamageModifier;

    public int Attack(int baseDamage)
    {
        return DamageModifier?.Invoke(baseDamage) ?? baseDamage;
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
