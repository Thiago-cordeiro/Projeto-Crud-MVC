using Microsoft.AspNetCore.Mvc;

namespace appChamados.Controllers
{
    public class FuncionariosController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
