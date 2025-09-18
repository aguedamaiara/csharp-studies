using ClientesAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClientesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        private readonly List<Cliente> _clientes = new List<Cliente>
        {
            new Cliente { Id = 1, Name = "John Doe", Email = "johny@email.com" },
            new Cliente { Id = 2, Name = "Jane Smith", Email = "jane@email.com" }
        };

        // GET: api/clientes
        [HttpGet]
        public ActionResult<IEnumerable<Cliente>> GetClientes()
        {
            return Ok(_clientes);
        }
    }
}
