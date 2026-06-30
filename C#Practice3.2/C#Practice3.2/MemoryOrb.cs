class MemoryOrb : ConsciousnessEntity
{
    public string Fragment { get; }
    public int Age { get; }

    public MemoryOrb(string fragment, int age) : base("Сфера памяти")
    {
        Fragment = fragment;
        Age = age;
    }

    public override void TriggerEffect()
    {
        Console.WriteLine($"{Name} ({Age} лет) — воспроизводит воспоминание: \"{Fragment}\"");
    }
}