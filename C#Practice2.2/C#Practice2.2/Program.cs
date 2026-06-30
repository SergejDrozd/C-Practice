class Program
{
    static void Main()
    {
        string HTTPCode = Console.ReadLine() ?? string.Empty;
        AnswerHTTP HTTPStatus = new AnswerHTTP();
        HTTPStatus.FindAnswerHTTP(HTTPCode);
    }
}