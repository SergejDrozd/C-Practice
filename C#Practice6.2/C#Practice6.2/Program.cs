class Program
{
    static void Main()
    {
        List<Movie> movies = new List<Movie>
        {
            new Movie("Interstellar", "Sci-Fi", 8.7),
            new Movie("The Matrix", "Sci-Fi", 8.7),
            new Movie("Gravity", "Sci-Fi", 7.7),
            new Movie("Parasite", "Drama", 8.5),
            new Movie("Arrival", "Sci-Fi", 7.9),
            new Movie("Blade Runner 2049", "Sci-Fi", 8.0),
        };

        var result = movies
            .Where(m => m.Genre == "Sci-Fi" && m.Rating > 8.0)
            .Select(m => m.Title.ToUpper());

        Console.WriteLine("Фильмы Sci-Fi с рейтингом > 8.0:");
        foreach (string title in result)
            Console.WriteLine($"  {title}");
    }
}
