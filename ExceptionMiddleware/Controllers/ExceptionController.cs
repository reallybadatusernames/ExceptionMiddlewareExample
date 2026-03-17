using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace ExceptionMiddlewareExample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExceptionController : ControllerBase
    {
        // GET: api/TestExceptions/sql
        [HttpGet("sql")]
        public IActionResult ThrowSqlException()
        {
            // Force a SqlException by opening a connection to an invalid server
            using var connection = new SqlConnection("Server=NonExistant;Database=BigBadDatabase;User Id=IDontExist;Password=DefinetlyNotARealPassword;");
            connection.Open(); 

            return Ok();
        }

        // GET: api/TestExceptions/argument
        [HttpGet("argument")]
        public IActionResult ThrowArgumentNullException()
        {
            string? value = null;
            if (value is null)
                throw new ArgumentNullException(nameof(value), "Value cannot be null.");

            return Ok();
        }

        // GET: api/TestExceptions/generic
        [HttpGet("generic")]
        public IActionResult ThrowGenericException()
        {
            throw new Exception("Something generically unexpected happened.");
        }
    }
}
