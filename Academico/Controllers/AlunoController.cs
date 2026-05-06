using Academico.Models;
using Microsoft.AspNetCore.Mvc;

namespace Academico.Controllers
{
    public class AlunoController : Controller
    {
        private static List<Aluno> alunos = new List<Aluno>()
        {
            new Aluno()
            {
                AlunoID = 1,
                Nome = "Aluno Teste",
                Email = "aluno@mail.com",
                Telefone = "(99)99999-9999",
                Endereco = "Rua X, numero 1000",
                Complemento = "apto 1001",
                Bairro = "Bairro do Aluno",
                Municipio = "Cidade do Aluno",
                Uf = "RJ",
                Cep = "27100-000"
            }
        };

        // READ - lista todos
        public IActionResult Index()
        {
            return View(alunos);
        }

        // CREATE - exibe formulário
        public IActionResult Create()
        {
            return View();
        }

        // CREATE - salva novo aluno
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Nome,Email,Telefone,Endereco,Complemento,Bairro,Municipio,Uf,Cep")] Aluno aluno)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    aluno.AlunoID = alunos.Select(a => a.AlunoID).DefaultIfEmpty(0).Max() + 1;
                    alunos.Add(aluno);
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Ocorreu um erro ao cadastrar o aluno: {ex.Message}");
            }
            return View(aluno);
        }

        // READ - detalhes de um aluno
        public IActionResult Details(int id)
        {
            var aluno = alunos.FirstOrDefault(a => a.AlunoID == id);
            if (aluno == null) return NotFound();
            return View(aluno);
        }

        // UPDATE - exibe formulário de edição
        public IActionResult Edit(int id)
        {
            var aluno = alunos.FirstOrDefault(a => a.AlunoID == id);
            if (aluno == null) return NotFound();
            return View(aluno);
        }

        // UPDATE - salva edição
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("AlunoID,Nome,Email,Telefone,Endereco,Complemento,Bairro,Municipio,Uf,Cep")] Aluno aluno)
        {
            try
            {
                if (id != aluno.AlunoID) return NotFound();

                if (ModelState.IsValid)
                {
                    var existingAluno = alunos.FirstOrDefault(a => a.AlunoID == id);
                    if (existingAluno == null) return NotFound();

                    existingAluno.Nome = aluno.Nome;
                    existingAluno.Email = aluno.Email;
                    existingAluno.Telefone = aluno.Telefone;
                    existingAluno.Endereco = aluno.Endereco;
                    existingAluno.Complemento = aluno.Complemento;
                    existingAluno.Bairro = aluno.Bairro;
                    existingAluno.Municipio = aluno.Municipio;
                    existingAluno.Uf = aluno.Uf;
                    existingAluno.Cep = aluno.Cep;

                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Ocorreu um erro ao editar o aluno: {ex.Message}");
            }
            return View(aluno);
        }

        // DELETE - exibe confirmação
        public IActionResult Delete(int id)
        {
            var aluno = alunos.FirstOrDefault(a => a.AlunoID == id);
            if (aluno == null) return NotFound();
            return View(aluno);
        }

        // DELETE - confirma exclusão
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                var aluno = alunos.FirstOrDefault(a => a.AlunoID == id);
                if (aluno == null) return NotFound();
                alunos.Remove(aluno);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Não foi possível excluir o aluno: {ex.Message}");
            }
            return View(alunos);
        }
    }
}