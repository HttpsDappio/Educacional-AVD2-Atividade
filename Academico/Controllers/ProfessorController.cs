using Academico.Models;
using Academico.Repositories;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Academico.Controllers
{
    public class ProfessorController : Controller
    {
        private readonly IProfessorRepository _professorRepository;
        private readonly IHttpClientFactory _httpClientFactory;

        public ProfessorController(IProfessorRepository repository, IHttpClientFactory httpClientFactory)
        {
            _professorRepository = repository ?? throw new ArgumentNullException(nameof(repository));
            _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
        }

        public async Task<IActionResult> Index()
        {
            var professores = await _professorRepository.GetAll();
            return View(professores);
        }

        public IActionResult Create()
        {
            return View(new Professor());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Professor professor)
        {
            if (!ModelState.IsValid)
                return View(professor);

            await _professorRepository.Create(professor);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var professor = await _professorRepository.GetById(id);
            if (professor == null)
                return NotFound();

            return View(professor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Professor professor)
        {
            if (id != professor.ProfessorID)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(professor);

            await _professorRepository.Edit(professor);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var professor = await _professorRepository.GetById(id);
            if (professor == null)
                return NotFound();

            return View(professor);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var professor = await _professorRepository.GetById(id);
            if (professor == null)
                return NotFound();

            return View(professor);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _professorRepository.Delete(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> BuscarCep(string cep)
        {
            if (string.IsNullOrWhiteSpace(cep))
                return BadRequest("CEP inválido.");

            var cepLimpo = cep.Replace("-", "").Trim();

            if (cepLimpo.Length != 8)
                return BadRequest("CEP deve ter 8 dígitos.");

            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"https://viacep.com.br/ws/{cepLimpo}/json/");

            if (!response.IsSuccessStatusCode)
                return StatusCode(502, "Erro ao consultar o ViaCEP.");

            var content = await response.Content.ReadAsStringAsync();

            if (content.Contains("\"erro\""))
                return NotFound("CEP não encontrado.");

            return Content(content, "application/json");
        }
    }
}