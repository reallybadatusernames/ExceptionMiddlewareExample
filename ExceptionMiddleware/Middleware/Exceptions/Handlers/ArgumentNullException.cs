using System.Data.SqlClient;

namespace ExceptionMiddlewareExample.Middleware.Exceptions.Handlers
{
    /// <summary>
    /// Handles when an AgurmentNullException is thrown when proccessing requests.
    /// </summary>
    public class ArgumentHandler : IExceptionHandler<ArgumentNullException>
    {
        public object Handle(ArgumentNullException ex)
        {
            //interogate the exception and create custom messaging for the front end.
            return new { Message = "A missing argument was passed." };
        }
    }
}
