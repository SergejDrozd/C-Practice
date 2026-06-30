class HtmlParser
{
    public static async Task CountDivTagsAsync(string url)
    {
        using HttpClient client = new HttpClient();

        Console.WriteLine($"Загрузка: {url}");
        string html = await client.GetStringAsync(url);

        int count = 0;
        int index = 0;
        while ((index = html.IndexOf("<div", index, StringComparison.OrdinalIgnoreCase)) != -1)
        {
            count++;
            index++;
        }

        Console.WriteLine($"Загружено символов: {html.Length}");
        Console.WriteLine($"Найдено тегов <div>: {count}");
    }
}