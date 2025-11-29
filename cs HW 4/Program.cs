using System;
using System.Collections.Generic;

public interface ISpell : IComparable { void Cast(); int GetPower(); }
public interface IDarkMagic { }

public class Fireball : ISpell
{
    int p = new Random().Next(20, 60);
    public void Cast() => Console.WriteLine("fireball " + p);
    public int GetPower() => p;
    public int CompareTo(object o) => p.CompareTo(((ISpell)o).GetPower());
}

public class HealingWave : ISpell
{
    int p = new Random().Next(10, 40);
    public void Cast() => Console.WriteLine("heal " + p);
    public int GetPower() => p;
    public int CompareTo(object o) => p.CompareTo(((ISpell)o).GetPower());
}

public class SpecialSpell : ISpell, IDarkMagic
{
    int p = 100;
    public void Cast() => Console.WriteLine("special " + p);
    public int GetPower() => p;
    public int CompareTo(object o) => p.CompareTo(((ISpell)o).GetPower());
}

public class Spellbook<T> where T : class, ISpell, IComparable, new()
{
    List<T> s = new();
    public void LearnSpell(T sp)
    {
        foreach (var x in s) if (x.CompareTo(sp) == 0) return;
        s.Add(sp);
    }
    public void Sort() => s.Sort();
    public T Strongest() => s[^1];
    public void InvokeRitual()
    {
        if (!typeof(IDarkMagic).IsAssignableFrom(typeof(T)))
            throw new Exception("wrong (need dark)");
        Console.WriteLine("casted");
    }
}

class Program
{
    static void Main()
    {
        var b = new Spellbook<Fireball>();
        for (int i = 0; i < 5; i++) b.LearnSpell(new Fireball());
        b.Sort();
        b.Strongest().Cast();

        var d = new Spellbook<SpecialSpell>();
        d.LearnSpell(new SpecialSpell());
        d.InvokeRitual();

        try { new Spellbook<HealingWave>().InvokeRitual(); }
        catch (Exception e) { Console.WriteLine(e.Message); }

        try { new Spellbook<SpecialSpell>().InvokeRitual(); }
        catch (Exception e) { Console.WriteLine(e.Message); }
    }
}
