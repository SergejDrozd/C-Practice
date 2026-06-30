abstract class ConsciousnessEntity
{
    public string Name { get; }

    protected ConsciousnessEntity(string name)
    {
        Name = name;
    }

    public abstract void TriggerEffect();
}