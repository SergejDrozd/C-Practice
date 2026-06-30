class VisitorTracker
{
    private HashSet<int> visitors = new HashSet<int>();

    public void Add(int id)
    {
        if (this.visitors.Add(id))
            Console.WriteLine($"  Посетитель {id} добавлен");
        else
            Console.WriteLine($"  Посетитель {id} уже существует (пропущен)");
    }

    public bool Remove(int id) => this.visitors.Remove(id);

    public bool Contains(int id) => this.visitors.Contains(id);

    public void PrintAll()
    {
        Console.Write("  Уникальные посетители: ");
        Console.WriteLine(string.Join(", ", this.visitors));
    }

    public int Count => this.visitors.Count;
}