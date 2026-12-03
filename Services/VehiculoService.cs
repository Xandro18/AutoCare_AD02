
using AutoCare_AD02.Models;
using AutoCare_AD02.Repositories;

namespace AutoCare_AD02.Services
{
    public class VehiculoService
    {
        private readonly VehiculoRepository _vehiculoRepository;

        public VehiculoService(VehiculoRepository vehiculoRepository)
        {
            _vehiculoRepository = vehiculoRepository;
        }

        // Obtener todos los vehículos registrados
        public async Task<List<Vehiculo>> Listar()
        {
            return await _vehiculoRepository.Listar();
        }

        // Buscar un vehículo por su identificador
        public async Task<Vehiculo?> ObtenerPorId(int id)
        {
            if (id <= 0)
                return null;

            return await _vehiculoRepository.ObtenerPorId(id);
        }
    }
}
