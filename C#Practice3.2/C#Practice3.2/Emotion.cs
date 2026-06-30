class Emotion : ConsciousnessEntity
{
    public string Type { get; }
    public int Intensity { get; }

    public Emotion(string type, int intensity) : base($"Эмоция:{type}")
    {
        Type = type;
        Intensity = intensity;
    }

    public override void TriggerEffect()
    {
        Console.WriteLine($"{Name} (сила {Intensity})");
    }
}