class Program
{
    static void Main()
    {
        try
        {
            BusinessLogic logic = new BusinessLogic();
            logic.Process();
        }
        catch (NetworkServiceException ex)
        {
            Logger.Log(ex);
        }
    }
}
