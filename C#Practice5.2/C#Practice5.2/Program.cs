class Program
{
    static void Main()
    {
        UserAccount user = new UserAccount();
        string[] testPasswords = { "qwe", "qwerty", "qwerty123" };

        foreach (string pwd in testPasswords)
        {
            Console.Write($"Пароль: \"{pwd}\" — ");
            try
            {
                user.SetPassword(pwd);
            }
            catch (WeakPasswordException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}
