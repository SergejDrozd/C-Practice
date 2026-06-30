class Program
{
    static async Task Main()
    {
        await HtmlParser.CountDivTagsAsync("https://example.com");
    }
}
