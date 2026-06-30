class AnswerHTTP
{
    public void FindAnswerHTTP(string HTTPStatus)
    {
        switch (HTTPStatus[0])
        {
            case '1':
                Console.WriteLine("Статус информации");
                break;
            case '2':
                Console.WriteLine("Статус: Успешно");
                break;
            case '3':
                Console.WriteLine("Статус: Перенаправление");
                break;
            case '4':
                Console.WriteLine("Статус: Ошибка пользователя");
                break;
            case '5':
                Console.WriteLine("Статус: Ошибка Сервера");
                break;
            default:
                Console.WriteLine("Неверный запрос");
                break;
        }
    }
}