using Microsoft.AspNetCore.Mvc;
using PortalConferencias.Data;
using PortalConferencias.Models;

namespace PortalConferencias.Controllers
{
    public class ConferenciasController : Controller
    {
        private readonly ConferenciaDAO _conferenciaDAO;

        public ConferenciasController(ConferenciaDAO conferenciaDAO)
        {
            _conferenciaDAO = conferenciaDAO;
        }

        // LISTAR
        public IActionResult Index()
        {
            var lista = _conferenciaDAO.ListarConferencias();

            return View(lista);
        }

        // FORMULARIO CREAR
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // GUARDAR
        [HttpPost]
        public IActionResult Create(Conferencia conferencia)
        {
            bool respuesta = _conferenciaDAO.Insertar(conferencia);

            if (respuesta)
            {
                return RedirectToAction("Index");
            }

            return View(conferencia);
        }
        // MOSTRAR FORMULARIO EDITAR
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var conferencia = _conferenciaDAO.ObtenerPorId(id);

            return View(conferencia);
        }

        // GUARDAR CAMBIOS
        [HttpPost]
        public IActionResult Edit(Conferencia conferencia)
        {
            bool respuesta = _conferenciaDAO.Actualizar(conferencia);

            if (respuesta)
            {
                return RedirectToAction("Index");
            }

            return View(conferencia);
        }
        // MOSTRAR CONFIRMACIÓN
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var conferencia = _conferenciaDAO.ObtenerPorId(id);

            return View(conferencia);
        }

        // ELIMINAR
        [HttpPost]
        public IActionResult Delete(Conferencia conferencia)
        {
            bool respuesta = _conferenciaDAO.Eliminar(conferencia.ConferenciaId);

            if (respuesta)
            {
                return RedirectToAction("Index");
            }

            return View(conferencia);
        }
    }
}