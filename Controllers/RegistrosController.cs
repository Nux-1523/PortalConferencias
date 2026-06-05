using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PortalConferencias.Data;
using PortalConferencias.Models;

namespace PortalConferencias.Controllers
{
    public class RegistrosController : Controller
    {
        private readonly RegistroDAO _registroDAO;
        private readonly ConferenciaDAO _conferenciaDAO;
        private readonly AsistenteDAO _asistenteDAO;

        public RegistrosController(
            RegistroDAO registroDAO,
            ConferenciaDAO conferenciaDAO,
            AsistenteDAO asistenteDAO)
        {
            _registroDAO = registroDAO;
            _conferenciaDAO = conferenciaDAO;
            _asistenteDAO = asistenteDAO;
        }

        // LISTAR
        public IActionResult Index()
        {
            var lista = _registroDAO.ListarRegistros();

            return View(lista);
        }

        // CREATE GET
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Conferencias =
                new SelectList(
                    _conferenciaDAO.ListarConferencias(),
                    "ConferenciaId",
                    "Nombre");

            ViewBag.Asistentes =
                new SelectList(
                    _asistenteDAO.ListarAsistentes(),
                    "AsistenteId",
                    "Nombre");

            return View();
        }

        // CREATE POST
        [HttpPost]
        public IActionResult Create(Registro registro)
        {
            bool respuesta = _registroDAO.Insertar(registro);

            if (respuesta)
            {
                return RedirectToAction("Index");
            }

            return View(registro);
        }
    }
}