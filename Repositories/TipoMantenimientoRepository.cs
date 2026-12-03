
using AutoCare_AD02.Data;
using AutoCare_AD02.Models;
using Microsoft.Data.SqlClient;

namespace AutoCare_AD02.Repositories
{
    public class TipoMantenimientoRepository
    {
        private readonly ConexionBD _conexionBD;

        public TipoMantenimientoRepository(ConexionBD conexionBD)
        {
            _conexionBD = conexionBD;
        }

        // LISTAR TIPOS DE MANTENIMIENTO
        public async Task<List<TipoMantenimiento>> Listar()
        {
            var lista = new List<TipoMantenimiento>();

            using SqlConnection conexion = _conexionBD.ObtenerConexion();

            string sql = @"
                SELECT Id, Nombre, Descripcion
                FROM TiposMantenimiento
                ORDER BY Nombre";

            using SqlCommand comando = new SqlCommand(sql, conexion);

            await conexion.OpenAsync();

            using SqlDataReader reader = await comando.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new TipoMantenimiento
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Descripcion = reader.IsDBNull(2)
                        ? null
                        : reader.GetString(2)
                });
            }

            return lista;
        }

        // BUSCAR TIPO DE MANTENIMIENTO POR ID
        public async Task<TipoMantenimiento?> ObtenerPorId(int id)
        {
            using SqlConnection conexion = _conexionBD.ObtenerConexion();

            string sql = @"
                SELECT Id, Nombre, Descripcion
                FROM TiposMantenimiento
                WHERE Id = @Id";

            using SqlCommand comando = new SqlCommand(sql, conexion);

            comando.Parameters.AddWithValue("@Id", id);

            await conexion.OpenAsync();

            using SqlDataReader reader = await comando.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new TipoMantenimiento
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Descripcion = reader.IsDBNull(2)
                        ? null
                        : reader.GetString(2)
                };
            }

            return null;
        }
    }
}
