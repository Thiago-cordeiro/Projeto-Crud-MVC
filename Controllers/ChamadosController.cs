using appChamados.Models;
using appChamados.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Linq;

namespace appChamados.Controllers
{
    public class ChamadosController : Controller
    {
        private readonly IChamadoService _service;

        public ChamadosController(IChamadoService service)
        {
            _service = service;
        }

        // GET: /Chamados   //view feita
        public async Task<IActionResult> Index()
        {
            var chamados = await _service.GetAllAsync();
            return View(chamados);
        }

        // GET: /Chamados/Details/5   //view feita
        public async Task<IActionResult> Details(int id)
        {
            var chamado = await _service.GetByIdAsync(id);
            if (chamado == null)
                return NotFound();

            return View(chamado);
        }

        // GET: /Chamados/Create  //view feita
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Chamados/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Chamado chamado)
        {
            if (ModelState.IsValid)
            {
                // Salva e captura o chamado criado para pegar o Id
                var chamadoCriado = await _service.AddAsync(chamado);

                // Redireciona para os detalhes do chamado criado
                return RedirectToAction(nameof(Details), new { id = chamadoCriado.Id });
            }

            return View(chamado);
        }

        // GET: /Chamados/Edit/5 //view feita
        public async Task<IActionResult> Edit(int id)
        {
            var chamado = await _service.GetByIdAsync(id);
            if (chamado == null)
                return NotFound();

            return View(chamado);
        }

        // POST: /Chamados/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Chamado chamado)
        {
            if (id != chamado.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                await _service.UpdateAsync(chamado);
                return RedirectToAction(nameof(Index));
            }

            return View(chamado);
        }

        // GET: /Chamados/Delete/5 // view feita
        public async Task<IActionResult> Delete(int id)
        {
            var chamado = await _service.GetByIdAsync(id);
            if (chamado == null)
                return NotFound();

            return View(chamado);
        }

        // POST: /Chamados/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
