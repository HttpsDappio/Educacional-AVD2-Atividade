using Microsoft.AspNetCore.Mvc;

namespace Academico.Controllers
{
    public class AcademicoController : Controller
    {
        public IActionResult Aluno()
        {
            return View();
        }
    }
}
