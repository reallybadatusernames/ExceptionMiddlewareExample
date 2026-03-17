namespace ExceptionMiddlewareExample.Middleware.Exceptions
{
    /// <summary>
    /// Defines a handler capable of processing a specific exception type. 
    /// </summary>
    /// <typeparam name="TException">The type of exception this handler is responsible for</typeparam>
    public interface IExceptionHandler<TException> where TException : Exception
    {
        object Handle(TException exception);
    }
}
