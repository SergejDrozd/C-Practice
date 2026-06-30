class Program
{
    static void Main()
    {
        ConsciousnessEntity[] entities =
        {
            new Emotion("Радость", 10),
            new Emotion("Грусть", 5),
            new Emotion("Гнев", 8),
            new MemoryOrb("Запах утреннего кофе", 21),
        };

        foreach (ConsciousnessEntity entity in entities)
        {
            entity.TriggerEffect();
        }
    }
}
