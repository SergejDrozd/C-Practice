class NetworkServiceException : Exception
{
    public NetworkServiceException(string message, Exception inner)
        : base(message, inner) { }
}