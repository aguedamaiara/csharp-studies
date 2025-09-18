using ClinicaApp.Data;
using ClinicaApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicaApp.Controllers
{
    public class ClientesController : Controller
    {

        //campo privado para criar o contexto do banco de dados
        private readonly ClinicaContext _context;

        //construtor que recebe o contexto do banco de dados
        public ClientesController(ClinicaContext context)
        {
            _context = context;
        }



        //GET
        public async Task<IActionResult> Index()
        {

            var clientes = await _context.Clientes.ToListAsync();
            return View(clientes);
        }


        public IActionResult Editar()
        { 
            return View();
        }


        public IActionResult Create()
        {
            return View();
        }

        // POST: Clientes/Create
        // Ação que recebe os dados do formulário e os salva no banco.

        //public async Task<IActionResult> Create(Cliente cliente)
        //{
        //    _context.Clientes.Add(cliente); // Adiciona o cliente ao contexto do banco de dados
        //    await _context.SaveChangesAsync(); // Salva as alterações no banco de dados
        //    return RedirectToAction(nameof(Index)); // Redireciona para a lista de clientes
        //}

        [HttpPost] // Este atributo especifica que a ação responde apenas a requisições POST.
        [ValidateAntiForgeryToken] // Atributo de segurança para previnir ataques CSRF.
        public async Task<IActionResult> Create([Bind("Nome, Dtnasc, Salario")] Cliente cliente)
        {
            _context.Add(cliente); // Adiciona o cliente ao contexto do banco de dados
            await _context.SaveChangesAsync(); // Salva as alterações no banco de dados
            return RedirectToAction(nameof(Index)); // Redireciona para a lista de clientes
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound(); // Retorna um erro 404 se o id for nulo
            }
            var cliente = await _context.Clientes.FindAsync(id); // Busca o cliente pelo id
            if (cliente == null)
            {
                return NotFound(); // Retorna um erro 404 se o cliente não for encontrado
            }
            return View(cliente); // Retorna a view de edição com o cliente encontrado
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ClienteId,Nome,DtNasc,Salario")] Cliente cliente)
        {

            if (!ClienteExists(cliente.ClienteId))
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Clientes.Update(cliente); // Atualiza o cliente no contexto do banco de dados  
                    await _context.SaveChangesAsync(); // Salva as alterações no banco de dados
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClienteExists(cliente.ClienteId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return RedirectToAction(nameof(Index)); // Redireciona para a lista de clientes
        }

        private bool ClienteExists(int id)
        {
            return _context.Clientes.Any(e => e.ClienteId == id);
        }

        
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound(); // Retorna um erro 404 se o id for nulo
            }
            var cliente = await _context.Clientes.FindAsync(id); // Busca o cliente pelo id
            if (cliente == null)
            {
                return NotFound(); // Retorna um erro 404 se o cliente não for encontrado
            }
            return View(cliente); // Retorna a view de exclusão com o cliente encontrado
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id); // Busca o cliente pelo id
            if (cliente != null)
            {
                _context.Clientes.Remove(cliente); // Remove o cliente do contexto do banco de dados
                await _context.SaveChangesAsync(); // Salva as alterações no banco de dados
            }
            await _context.SaveChangesAsync(); // Salva as alterações no banco de dados
            return RedirectToAction(nameof(Index)); // Redireciona para a lista de clientes
        }

    }
}

