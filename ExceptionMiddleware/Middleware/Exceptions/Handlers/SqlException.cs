using System.Data.SqlClient;

namespace ExceptionMiddlewareExample.Middleware.Exceptions.Handlers
{
    /// <summary>
    /// Handles SqlExceptions that could occur while processing database queries.
    /// </summary>
    public class SqlExceptionHandler : IExceptionHandler<SqlException>
    {
        public object Handle(SqlException ex)
        {
            //Interogate the SqlException for particular database errors to create custom messages
            //i.e. Underlying Connection => Contact IT
            //Some constraint violated => Possible user intervention required.
            return new { Message = "A database error occurred." };
        }
    }
}
