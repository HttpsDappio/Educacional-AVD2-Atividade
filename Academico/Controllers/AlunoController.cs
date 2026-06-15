using Academico.Data;
using Academico.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Academico.Controllers
{
    public class AlunoController : Controller
    {
        private readonly AcademicoContext _context;

        public AlunoController(AcademicoContext context)
        {
            _context = context;
        }

        // Listar todos os alunos ordenados por Nome
        public async Task<IActionResult> Index()
        {
            return View(await _context.Alunos.OrderBy(a => a.Nome).ToListAsync());
        }

        //GET (Abrir a tela de cadastro)
        public IActionResult Create()
        {
            return View();
        }

        //POST (Salvar o aluno enviado pela tela no Banco de Dados)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AlunoID,Nome,Email,Telefone,Endereco,Complemento,Bairro,Municipio,Uf,Cep")] Aluno aluno)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _context.Add(aluno);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Não foi possível inserir os dados.");
            }
            return View(aluno);
        }

        // GET (Abrir a tela de edição com os dados atuais)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var aluno = await _context.Alunos.FindAsync(id);
            if (aluno == null) return NotFound();

            return View(aluno);
        }

        //POST (Salvar as alterações no Banco de Dados)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AlunoID,Nome,Email,Telefone,Endereco,Complemento,Bairro,Municipio,Uf,Cep")] Aluno aluno)
        {
            if (id != aluno.AlunoID) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(aluno);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Alunos.Any(e => e.AlunoID == id)) return NotFound();
                    else throw;
                }
            }
            return View(aluno);
        }

        //Visualizar detalhes de um aluno específico
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var aluno = await _context.Alunos.SingleOrDefaultAsync(a => a.AlunoID == id);
            if (aluno == null) return NotFound();

            return View(aluno);
        }

        //GET (Tela de confirmação de exclusão)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var aluno = await _context.Alunos.SingleOrDefaultAsync(a => a.AlunoID == id);
            if (aluno == null) return NotFound();

            return View(aluno);
        }

        // POST (Remover fisicamente do Banco de Dados)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var aluno = await _context.Alunos.FindAsync(id);
            if (aluno != null)
            {
                _context.Alunos.Remove(aluno);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}