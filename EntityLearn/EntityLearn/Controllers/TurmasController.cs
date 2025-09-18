using Microsoft.AspNetCore.Mvc;
using EntityLearn.Data;
using Microsoft.EntityFrameworkCore;


namespace EntityLearn.Controllers
{
    public class TurmasController : Controller
    {
        private readonly EntityLearnContext _context;

        public TurmasController(EntityLearnContext context)
        {
            _context = context;
        }
        public IActionResult AlunosPorTurma(int id)
        {
            var turma = _context.Grade
                .Include(g => g.Students)
                .FirstOrDefault(g => g.GradeId == id);
            if (turma == null)
            {
                return NotFound();
            }
            return View(turma);
        }


        public IActionResult Index()
        {
            return View();
        }
    }
}