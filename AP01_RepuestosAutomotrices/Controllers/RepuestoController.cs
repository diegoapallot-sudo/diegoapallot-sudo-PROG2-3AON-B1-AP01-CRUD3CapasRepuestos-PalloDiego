
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using AP01_RepuestosAutomotrices.Models;
using AP01_RepuestosAutomotrices.Negocio;

namespace AP01_RepuestosAutomotrices.Controllers
{
    public class RepuestoController : Controller
    {
        private readonly RepuestoServicio _repuestoServicio;
        private readonly CategoriaServicio _categoriaServicio;

        public RepuestoController(
            RepuestoServicio repuestoServicio,
            CategoriaServicio categoriaServicio)
        {
            _repuestoServicio = repuestoServicio;
            _categoriaServicio = categoriaServicio;
        }

        // CARGAR CATEGORIAS EN EL COMBOBOX
        private void CargarCategorias(int? categoriaSeleccionada = null)
        {
            ViewBag.Categorias = new SelectList(
                _categoriaServicio.Listar(),
                "Id",
                "Nombre",
                categoriaSeleccionada
            );
        }

        // LISTAR Y BUSCAR REPUESTOS
        public IActionResult Index(string busqueda = "")
        {
            ViewBag.Busqueda = busqueda;

            var repuestos = _repuestoServicio.Listar(busqueda);

            return View(repuestos);
        }

        // FORMULARIO DE REGISTRO
        [HttpGet]
        public IActionResult Crear()
        {
            CargarCategorias();

            return View();
        }

        // GUARDAR REPUESTO
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Repuesto repuesto)
        {
            if (!ModelState.IsValid)
            {
                CargarCategorias(repuesto.IdCategoria);
                return View(repuesto);
            }

            if (_repuestoServicio.Crear(repuesto, out string mensaje))
            {
                TempData["Mensaje"] = mensaje;
                TempData["TipoMensaje"] = "success";

                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, mensaje);

            CargarCategorias(repuesto.IdCategoria);

            return View(repuesto);
        }

        // CONSULTAR REPUESTO
        public IActionResult Detalles(int id)
        {
            var repuesto = _repuestoServicio.ObtenerPorId(id);

            if (repuesto == null)
                return NotFound();

            return View(repuesto);
        }

        // FORMULARIO DE EDICION
        [HttpGet]
        public IActionResult Editar(int id)
        {
            var repuesto = _repuestoServicio.ObtenerPorId(id);

            if (repuesto == null)
                return NotFound();

            CargarCategorias(repuesto.IdCategoria);

            return View(repuesto);
        }

        // ACTUALIZAR REPUESTO
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(Repuesto repuesto)
        {
            if (!ModelState.IsValid)
            {
                CargarCategorias(repuesto.IdCategoria);
                return View(repuesto);
            }

            if (_repuestoServicio.Actualizar(repuesto, out string mensaje))
            {
                TempData["Mensaje"] = mensaje;
                TempData["TipoMensaje"] = "success";

                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, mensaje);

            CargarCategorias(repuesto.IdCategoria);

            return View(repuesto);
        }

        // CONFIRMAR ELIMINACION
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(int id)
        {
            if (_repuestoServicio.Eliminar(id, out string mensaje))
            {
                TempData["Mensaje"] = mensaje;
                TempData["TipoMensaje"] = "success";
            }
            else
            {
                TempData["Mensaje"] = mensaje;
                TempData["TipoMensaje"] = "danger";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
