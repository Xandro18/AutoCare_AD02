
using AutoCare_AD02.Data;
using AutoCare_AD02.Models;
using Microsoft.Data.SqlClient;

namespace AutoCare_AD02.Repositories
{
    public class MantenimientoRepository
    {
        private readonly ConexionBD _conexionBD;

        public MantenimientoRepository(ConexionBD conexionBD)
        {
            _conexionBD = conexionBD;
        }

        // LISTAR TODOS LOS MANTENIMIENTOS
        public async Task<List<Mantenimiento>> Listar()
        {
            var lista = new List<Mantenimiento>();

            using SqlConnection conexion = _conexionBD.ObtenerConexion();

            string sql = @"
                SELECT
                    M.Id,
                    M.IdVehiculo,
                    M.IdTipoMantenimiento,
                    M.Fecha,
                    M.Hora,
                    M.Kilometraje,
                    M.Estado,
                    M.Observaciones,
                    V.Placa,
                    T.Nombre
                FROM Mantenimientos M
                INNER JOIN Vehiculos V
                    ON M.IdVehiculo = V.Id
                INNER JOIN TiposMantenimiento T
                    ON M.IdTipoMantenimiento = T.Id
                ORDER BY M.Fecha DESC, M.Hora DESC";

            using SqlCommand comando = new SqlCommand(sql, conexion);

            await conexion.OpenAsync();

            using SqlDataReader reader = await comando.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(MapearMantenimiento(reader));
            }

            return lista;
        }

        // BUSCAR MANTENIMIENTO POR ID
        public async Task<Mantenimiento?> ObtenerPorId(int id)
        {
            using SqlConnection conexion = _conexionBD.ObtenerConexion();

            string sql = @"
                SELECT
                    M.Id,
                    M.IdVehiculo,
                    M.IdTipoMantenimiento,
                    M.Fecha,
                    M.Hora,
                    M.Kilometraje,
                    M.Estado,
                    M.Observaciones,
                    V.Placa,
                    T.Nombre
                FROM Mantenimientos M
                INNER JOIN Vehiculos V
                    ON M.IdVehiculo = V.Id
                INNER JOIN TiposMantenimiento T
                    ON M.IdTipoMantenimiento = T.Id
                WHERE M.Id = @Id";

            using SqlCommand comando = new SqlCommand(sql, conexion);

            comando.Parameters.AddWithValue("@Id", id);

            await conexion.OpenAsync();

            using SqlDataReader reader = await comando.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return MapearMantenimiento(reader);
            }

            return null;
        }

        // REGISTRAR MANTENIMIENTO
        public async Task<bool> Crear(Mantenimiento mantenimiento)
        {
            using SqlConnection conexion = _conexionBD.ObtenerConexion();

            string sql = @"
                INSERT INTO Mantenimientos
                (
                    IdVehiculo,
                    IdTipoMantenimiento,
                    Fecha,
                    Hora,
                    Kilometraje,
                    Estado,
                    Observaciones
                )
                VALUES
                (
                    @IdVehiculo,
                    @IdTipoMantenimiento,
                    @Fecha,
                    @Hora,
                    @Kilometraje,
                    @Estado,
                    @Observaciones
                )";

            using SqlCommand comando = new SqlCommand(sql, conexion);

            AgregarParametros(comando, mantenimiento);

            await conexion.OpenAsync();

            return await comando.ExecuteNonQueryAsync() > 0;
        }

        // ACTUALIZAR MANTENIMIENTO
        public async Task<bool> Actualizar(Mantenimiento mantenimiento)
        {
            using SqlConnection conexion = _conexionBD.ObtenerConexion();

            string sql = @"
                UPDATE Mantenimientos
                SET
                    IdVehiculo = @IdVehiculo,
                    IdTipoMantenimiento = @IdTipoMantenimiento,
                    Fecha = @Fecha,
                    Hora = @Hora,
                    Kilometraje = @Kilometraje,
                    Estado = @Estado,
                    Observaciones = @Observaciones
                WHERE Id = @Id";

            using SqlCommand comando = new SqlCommand(sql, conexion);

            AgregarParametros(comando, mantenimiento);

            comando.Parameters.AddWithValue("@Id", mantenimiento.Id);

            await conexion.OpenAsync();

            return await comando.ExecuteNonQueryAsync() > 0;
        }

        // ELIMINAR MANTENIMIENTO
        public async Task<bool> Eliminar(int id)
        {
            using SqlConnection conexion = _conexionBD.ObtenerConexion();

            string sql = @"
                DELETE FROM Mantenimientos
                WHERE Id = @Id";

            using SqlCommand comando = new SqlCommand(sql, conexion);

            comando.Parameters.AddWithValue("@Id", id);

            await conexion.OpenAsync();

            return await comando.ExecuteNonQueryAsync() > 0;
        }

        // CAMBIAR ESTADO DEL MANTENIMIENTO
        public async Task<bool> CambiarEstado(int id, string estado)
        {
            using SqlConnection conexion = _conexionBD.ObtenerConexion();

            string sql = @"
                UPDATE Mantenimientos
                SET Estado = @Estado
                WHERE Id = @Id";

            using SqlCommand comando = new SqlCommand(sql, conexion);

            comando.Parameters.AddWithValue("@Id", id);
            comando.Parameters.AddWithValue("@Estado", estado);

            await conexion.OpenAsync();

            return await comando.ExecuteNonQueryAsync() > 0;
        }

        // AGREGAR PARAMETROS SQL
        private void AgregarParametros(
            SqlCommand comando,
            Mantenimiento mantenimiento)
        {
            comando.Parameters.AddWithValue(
                "@IdVehiculo", mantenimiento.IdVehiculo);

            comando.Parameters.AddWithValue(
                "@IdTipoMantenimiento",
                mantenimiento.IdTipoMantenimiento);

            comando.Parameters.AddWithValue(
                "@Fecha", mantenimiento.Fecha.Date);

            comando.Parameters.AddWithValue(
                "@Hora", mantenimiento.Hora);

            comando.Parameters.AddWithValue(
                "@Kilometraje", mantenimiento.Kilometraje);

            comando.Parameters.AddWithValue(
                "@Estado", mantenimiento.Estado);

            comando.Parameters.AddWithValue(
                "@Observaciones",
                (object?)mantenimiento.Observaciones ?? DBNull.Value);
        }

        // CONVERTIR LOS DATOS DE SQL SERVER A UN MODELO
        private Mantenimiento MapearMantenimiento(SqlDataReader reader)
        {
            return new Mantenimiento
            {
                Id = reader.GetInt32(0),
                IdVehiculo = reader.GetInt32(1),
                IdTipoMantenimiento = reader.GetInt32(2),
                Fecha = reader.GetDateTime(3),
                Hora = reader.GetTimeSpan(4),
                Kilometraje = reader.GetInt32(5),
                Estado = reader.GetString(6),
                Observaciones = reader.IsDBNull(7)
                    ? null
                    : reader.GetString(7),
                PlacaVehiculo = reader.GetString(8),
                NombreTipoMantenimiento = reader.GetString(9)
            };
        }
    }
}
