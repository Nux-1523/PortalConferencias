using Microsoft.AspNetCore.Mvc;
using PortalConferencias.Data;
using PortalConferencias.Models;

namespace PortalConferencias.Controllers
{
    public class AsistentesController : Controller
    {
        private readonly AsistenteDAO _asistenteDAO;

        public AsistentesController(AsistenteDAO asistenteDAO)
        {
            _asistenteDAO = asistenteDAO;
        }

        // LISTAR
        public IActionResult Index()
        {
            var lista = _asistenteDAO.ListarAsistentes();

            return View(lista);
        }

        // CREATE GET
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // CREATE POST
        [HttpPost]
        public IActionResult Create(Asistente asistente)
        {
            bool respuesta = _asistenteDAO.Insertar(asistente);

            if (respuesta)
            {
                return RedirectToAction("Index");
            }

            return View(asistente);
        }

        // EDIT GET
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var asistente = _asistenteDAO.ObtenerPorId(id);

            return View(asistente);
        }

        // EDIT POST
        [HttpPost]
        public IActionResult Edit(Asistente asistente)
        {
            bool respuesta = _asistenteDAO.Actualizar(asistente);

            if (respuesta)
            {
                return RedirectToAction("Index");
            }

            return View(asistente);
        }

        // DELETE GET
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var asistente = _asistenteDAO.ObtenerPorId(id);

            return View(asistente);
        }

        // DELETE POST
        [HttpPost]
        public IActionResult Delete(Asistente asistente)
        {
            bool respuesta = _asistenteDAO.Eliminar(asistente.AsistenteId);

            if (respuesta)
            {
                return RedirectToAction("Index");
            }

            return View(asistente);
        }
    }
}