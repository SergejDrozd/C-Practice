class UserAccount
{
    private string? _password;

    public void SetPassword(string pwd)
    {
        if (pwd.Length < 6)
            throw new WeakPasswordException("Пароль короче 6 символов");

        if (!pwd.Any(char.IsDigit))
            throw new WeakPasswordException("Пароль не содержит цифр");

        _password = pwd;
        Console.WriteLine("Пароль успешно установлен");
    }
}