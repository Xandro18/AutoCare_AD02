
using AutoCare_AD02.Models;
using AutoCare_AD02.Repositories;

namespace AutoCare_AD02.Services
{
    public class MantenimientoService
    {
        private readonly MantenimientoRepository _mantenimientoRepository;
        private readonly VehiculoRepository _vehiculoRepository;
        private readonly TipoMantenimientoRepository _tipoRepository;

        public MantenimientoService(
            MantenimientoRepository mantenimientoRepository,
            VehiculoRepository vehiculoRepository,
            TipoMantenimientoRepository tipoRepository)
        {
            _mantenimientoRepository = mantenimientoRepository;
            _vehiculoRepository = vehiculoRepository;
            _tipoRepository = tipoRepository;
        }

        // Listar los mantenimientos registrados
        public async Task<List<Mantenimiento>> Listar()
        {
            return await _mantenimientoRepository.Listar();
        }

        // Obtener un mantenimiento por su ID
        public async Task<Mantenimiento?> ObtenerPorId(int id)
        {
            if (id <= 0)
                return null;

            return await _mantenimientoRepository.ObtenerPorId(id);
        }

        // Registrar un nuevo mantenimiento
        public async Task Crear(Mantenimiento mantenimiento)
        {
            await ValidarMantenimiento(mantenimiento);

            await _mantenimientoRepository.Crear(mantenimiento);
        }

        // Actualizar un mantenimiento existente
        public async Task Actualizar(Mantenimiento mantenimiento)
        {
            if (mantenimiento.Id <= 0 ||
                await _mantenimientoRepository.ObtenerPorId(mantenimiento.Id) == null)
            {
                throw new InvalidOperationException(
                    "El mantenimiento que intenta actualizar no existe.");
            }

            await ValidarMantenimiento(mantenimiento);

            await _mantenimientoRepository.Actualizar(mantenimiento);
        }

        // Eliminar un mantenimiento
        public async Task Eliminar(int id)
        {
            if (id <= 0 ||
                await _mantenimientoRepository.ObtenerPorId(id) == null)
            {
                throw new InvalidOperationException(
                    "El mantenimiento que intenta eliminar no existe.");
            }

            await _mantenimientoRepository.Eliminar(id);
        }

        // Cambiar el estado de un mantenimiento
        public async Task CambiarEstado(int id, string estado)
        {
            string[] estadosPermitidos =
            {
                "Pendiente",
                "En proceso",
                "Finalizado",
                "Cancelado"
            };

            if (id <= 0 ||
                await _mantenimientoRepository.ObtenerPorId(id) == null)
            {
                throw new InvalidOperationException(
                    "El mantenimiento no existe.");
            }

            if (string.IsNullOrWhiteSpace(estado) ||
                !estadosPermitidos.Contains(estado))
            {
                throw new InvalidOperationException(
                    "El estado seleccionado no es válido.");
            }

            await _mantenimientoRepository.CambiarEstado(id, estado);
        }

        // Validar los datos antes de guardar
        private async Task ValidarMantenimiento(Mantenimiento mantenimiento)
        {
            if (mantenimiento == null)
            {
                throw new InvalidOperationException(
                    "No se recibieron los datos del mantenimiento.");
            }

            if (mantenimiento.IdVehiculo <= 0)
            {
                throw new InvalidOperationException(
                    "Debe seleccionar un vehículo.");
            }

            if (await _vehiculoRepository.ObtenerPorId(
                mantenimiento.IdVehiculo) == null)
            {
                throw new InvalidOperationException(
                    "El vehículo seleccionado no existe.");
            }

            if (mantenimiento.IdTipoMantenimiento <= 0)
            {
                throw new InvalidOperationException(
                    "Debe seleccionar un tipo de mantenimiento.");
            }

            if (await _tipoRepository.ObtenerPorId(
                mantenimiento.IdTipoMantenimiento) == null)
            {
                throw new InvalidOperationException(
                    "El tipo de mantenimiento seleccionado no existe.");
            }

            if (mantenimiento.Fecha == default)
            {
                throw new InvalidOperationException(
                    "Debe ingresar una fecha válida.");
            }

            if (mantenimiento.Hora < TimeSpan.Zero ||
                mantenimiento.Hora >= TimeSpan.FromDays(1))
            {
                throw new InvalidOperationException(
                    "Debe ingresar una hora válida.");
            }

            if (mantenimiento.Kilometraje < 0)
            {
                throw new InvalidOperationException(
                    "El kilometraje no puede ser negativo.");
            }

            string[] estadosPermitidos =
            {
                "Pendiente",
                "En proceso",
                "Finalizado",
                "Cancelado"
            };

            if (string.IsNullOrWhiteSpace(mantenimiento.Estado) ||
                !estadosPermitidos.Contains(mantenimiento.Estado))
            {
                throw new InvalidOperationException(
                    "El estado seleccionado no es válido.");
            }

            if (mantenimiento.Observaciones?.Length > 500)
            {
                throw new InvalidOperationException(
                    "Las observaciones no pueden superar los 500 caracteres.");
            }
        }
    }
}
