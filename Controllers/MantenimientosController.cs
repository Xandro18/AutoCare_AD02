
using AutoCare_AD02.Models;
using AutoCare_AD02.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AutoCare_AD02.Controllers
{
    public class MantenimientosController : Controller
    {
        private readonly MantenimientoService _mantenimientoService;
        private readonly VehiculoService _vehiculoService;
        private readonly TipoMantenimientoService _tipoService;

        public MantenimientosController(
            MantenimientoService mantenimientoService,
            VehiculoService vehiculoService,
            TipoMantenimientoService tipoService)
        {
            _mantenimientoService = mantenimientoService;
            _vehiculoService = vehiculoService;
            _tipoService = tipoService;
        }

        // Listar todos los mantenimientos
        public async Task<IActionResult> Index()
        {
            var mantenimientos = await _mantenimientoService.Listar();
            return View(mantenimientos);
        }

        // Mostrar formulario para registrar
        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            await CargarCombobox();
            return View();
        }

        // Registrar un mantenimiento
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Mantenimiento mantenimiento)
        {
            if (!ModelState.IsValid)
            {
                await CargarCombobox(mantenimiento);
                return View(mantenimiento);
            }

            try
            {
                await _mantenimientoService.Crear(mantenimiento);

                TempData["Mensaje"] = "Mantenimiento registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await CargarCombobox(mantenimiento);
                return View(mantenimiento);
            }
        }

        // Mostrar formulario para editar
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var mantenimiento = await _mantenimientoService.ObtenerPorId(id);

            if (mantenimiento == null)
                return NotFound();

            await CargarCombobox(mantenimiento);
            return View(mantenimiento);
        }

        // Guardar cambios del mantenimiento
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(
            int id, Mantenimiento mantenimiento)
        {
            if (id != mantenimiento.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                await CargarCombobox(mantenimiento);
                return View(mantenimiento);
            }

            try
            {
                await _mantenimientoService.Actualizar(mantenimiento);

                TempData["Mensaje"] = "Mantenimiento actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await CargarCombobox(mantenimiento);
                return View(mantenimiento);
            }
        }

        // Mostrar confirmación antes de eliminar
        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            var mantenimiento = await _mantenimientoService.ObtenerPorId(id);

            if (mantenimiento == null)
                return NotFound();

            return View(mantenimiento);
        }

        // Eliminar el mantenimiento
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminar(int id)
        {
            try
            {
                await _mantenimientoService.Eliminar(id);

                TempData["Mensaje"] = "Mantenimiento eliminado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        // Cargar los datos de los combobox desde SQL Server
        private async Task CargarCombobox(Mantenimiento? mantenimiento = null)
        {
            var vehiculos = await _vehiculoService.Listar();
            var tipos = await _tipoService.Listar();

            ViewBag.Vehiculos = new SelectList(
                vehiculos,
                "Id",
                "Placa",
                mantenimiento?.IdVehiculo
            );

            ViewBag.TiposMantenimiento = new SelectList(
                tipos,
                "Id",
                "Nombre",
                mantenimiento?.IdTipoMantenimiento
            );
        }
    }
}
