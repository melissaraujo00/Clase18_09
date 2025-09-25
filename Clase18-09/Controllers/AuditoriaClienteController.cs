using Clase18_09.Data;
using Microsoft.AspNetCore.Mvc;

namespace Clase18_09.Controllers
{
    public class AuditoriaClienteController : Controller
    {
        private readonly AuditoriaRepositorio _repo;

        public AuditoriaClienteController(AuditoriaRepositorio repo)
        {
            _repo = repo;
        }

        public IActionResult AuditoriaCliente()
        {
            var auditoriaClientes = _repo.GetAuditoriaClientes();
            return View(auditoriaClientes);
        }

        public IActionResult LogCorreos()
        {
            var logCorreos = _repo.GetLogCorreos();
            return View(logCorreos);
        }
    }
}
