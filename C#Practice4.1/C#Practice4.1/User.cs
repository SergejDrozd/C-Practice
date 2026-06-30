class User
{
    public string Name { get; set; }
    public string Status { get; set; }

    public User(string name, string status)
    {
        Name = name;
        Status = status;
    }

    public override string ToString() => $"{Name}: {Status}";
}