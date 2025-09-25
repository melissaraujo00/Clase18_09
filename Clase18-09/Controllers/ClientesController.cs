using Microsoft.AspNetCore.Mvc;
using Clase18_09.Models;
using Clase18_09.Data;

namespace Clase18_09.Controllers
{
    public class ClientesController : Controller
    {
        private readonly AppRepositorio _repo;

        public ClientesController(AppRepositorio repo)
        {
            _repo = repo;
        }

        public IActionResult Index()
        {
            var clientes = _repo.GetClientes();
            return View(clientes);
        }

        //Crear GET
        public IActionResult Create()
        {
            return View();
        }

        //Crear post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                _repo.InsertCliente(cliente);
                return RedirectToAction(nameof(Index));
            }

            return View(cliente);
        }

        //Edit Get
        public IActionResult Edit(int id)
        {
            var cliente = _repo.GetClienteById(id);
            if (cliente == null) return NotFound();
            return View(cliente);
        }

        //Edit Post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                _repo.UpdateCliente(cliente);
                return RedirectToAction(nameof(Index));
            }
            return View(cliente);
        }

        //Eliminar Get
        public IActionResult Delete(int id)
        {
            var cliente = _repo.GetClienteById(id);
            if (cliente == null) return NotFound();
            return View(cliente);
        }

        //Eliminar Post
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            string mensajeError;
            bool eliminado = _repo.DeleteCliente(id, out mensajeError);
            if (!eliminado)
            {
                TempData["ErrorMessage"] = mensajeError;
            }
            else
            {
                TempData["SuccessMessage"] = "Cliente eliminado Correctamente";
            }

            return RedirectToAction("Index");
        }

        //Detalles
        public IActionResult Details(int id)
        {
            var cliente = _repo.GetClienteById(id);
            if (cliente == null) return NotFound();
            return View(cliente);
        }
    }
}
