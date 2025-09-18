using Microsoft.AspNetCore.Mvc;
using CatalogoApi.Models;
using CatalogoApi.Services;

namespace CatalogoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TravelPackageController : ControllerBase
    {
        private readonly TravelPackageService _service;

        public TravelPackageController(TravelPackageService service)
        {
            _service = service;
        }

        // GET: api/TravelPackage
        [HttpGet]
        public ActionResult<List<TravelPackage>> GetAll()
        {
            var packages = _service.GetAll();
            return Ok(packages);
        }

        // GET: api/TravelPackage/{id}
        [HttpGet("{id}")]
        public ActionResult<TravelPackage> GetById(int id)
        {
            var package = _service.GetById(id);
            if (package == null)
                return NotFound();

            return Ok(package);
        }

        // POST: api/TravelPackage
        [HttpPost]
        public ActionResult<TravelPackage> Create([FromBody] TravelPackage package)
        {
            var created = _service.Create(package);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT: api/TravelPackage/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] TravelPackage updated)
        {
            var success = _service.Update(id, updated);
            if (!success)
                return NotFound();

            return NoContent();
        }

        // DELETE: api/TravelPackage/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var success = _service.Delete(id);
            if (!success)
                return NotFound();

            return NoContent();
        }
    }
}
