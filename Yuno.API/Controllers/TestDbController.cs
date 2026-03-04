using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Yuno.Repository.Abstractions;

namespace Yuno.API.Controllers
{
    [ApiController]
    [Route("api/test-db")]
    public class TestDbController : ControllerBase
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public TestDbController(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        [HttpGet]
        public IActionResult Test()
        {
            using var connection = _connectionFactory.CreateConnection();
            connection.Open();

            return Ok("Conexión a la base de datos exitosa 🚀");
        }
    }
}
