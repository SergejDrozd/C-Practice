class Program
{
    static void ProcessUsers(User[] users, Action<User> action)
    {
        foreach (User user in users)
            action(user);
    }

    static void Main()
    {
        User[] users =
        {
            new User("Alice", "Неактивен"),
            new User("Bob", "Неактивен"),
            new User("Charlie", "Неактивен"),
        };

        Console.WriteLine("До обработки:");
        foreach (User u in users)
            Console.WriteLine($"  {u}");

        ProcessUsers(users, u => u.Status = "Активен");

        Console.WriteLine("После обработки:");
        foreach (User u in users)
            Console.WriteLine($"  {u}");
    }
}
