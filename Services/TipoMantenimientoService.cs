
using AutoCare_AD02.Models;
using AutoCare_AD02.Repositories;

namespace AutoCare_AD02.Services
{
    public class TipoMantenimientoService
    {
        private readonly TipoMantenimientoRepository _tipoRepository;

        public TipoMantenimientoService(
            TipoMantenimientoRepository tipoRepository)
        {
            _tipoRepository = tipoRepository;
        }

        // Obtener todos los tipos de mantenimiento
        public async Task<List<TipoMantenimiento>> Listar()
        {
            return await _tipoRepository.Listar();
        }

        // Buscar un tipo de mantenimiento por su identificador
        public async Task<TipoMantenimiento?> ObtenerPorId(int id)
        {
            if (id <= 0)
                return null;

            return await _tipoRepository.ObtenerPorId(id);
        }
    }
}
