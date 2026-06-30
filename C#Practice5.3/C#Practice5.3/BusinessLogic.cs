class BusinessLogic
{
    private DataAccess _data = new DataAccess();

    public void Process()
    {
        try
        {
            _data.FetchData();
        }
        catch (HttpRequestException ex)
        {
            throw new NetworkServiceException("Сетевая ошибка при обработке запроса", ex);
        }
    }
}