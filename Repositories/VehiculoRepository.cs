
using AutoCare_AD02.Data;
using AutoCare_AD02.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AutoCare_AD02.Repositories
{
    public class VehiculoRepository
    {
        private readonly ConexionBD _conexionBD;

        public VehiculoRepository(ConexionBD conexionBD)
        {
            _conexionBD = conexionBD;
        }

        // LISTAR TODOS LOS VEHICULOS
        public async Task<List<Vehiculo>> Listar()
        {
            var lista = new List<Vehiculo>();

            using SqlConnection conexion = _conexionBD.ObtenerConexion();

            string sql = @"
                SELECT Id, Placa, Marca, Modelo, Anio, Kilometraje, Color
                FROM Vehiculos
                ORDER BY Placa";

            using SqlCommand comando = new SqlCommand(sql, conexion);

            await conexion.OpenAsync();

            using SqlDataReader reader = await comando.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new Vehiculo
                {
                    Id = reader.GetInt32(0),
                    Placa = reader.GetString(1),
                    Marca = reader.GetString(2),
                    Modelo = reader.GetString(3),
                    Anio = reader.GetInt32(4),
                    Kilometraje = reader.GetInt32(5),
                    Color = reader.IsDBNull(6) ? null : reader.GetString(6)
                });
            }

            return lista;
        }

        // BUSCAR VEHICULO POR ID
        public async Task<Vehiculo?> ObtenerPorId(int id)
        {
            using SqlConnection conexion = _conexionBD.ObtenerConexion();

            string sql = @"
                SELECT Id, Placa, Marca, Modelo, Anio, Kilometraje, Color
                FROM Vehiculos
                WHERE Id = @Id";

            using SqlCommand comando = new SqlCommand(sql, conexion);

            comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await conexion.OpenAsync();

            using SqlDataReader reader = await comando.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Vehiculo
                {
                    Id = reader.GetInt32(0),
                    Placa = reader.GetString(1),
                    Marca = reader.GetString(2),
                    Modelo = reader.GetString(3),
                    Anio = reader.GetInt32(4),
                    Kilometraje = reader.GetInt32(5),
                    Color = reader.IsDBNull(6) ? null : reader.GetString(6)
                };
            }

            return null;
        }

        // VERIFICAR SI LA PLACA YA EXISTE
        public async Task<bool> ExistePlaca(string placa, int? idExcluir = null)
        {
            using SqlConnection conexion = _conexionBD.ObtenerConexion();

            string sql = @"
                SELECT COUNT(1)
                FROM Vehiculos
                WHERE Placa = @Placa
                AND (@IdExcluir IS NULL OR Id <> @IdExcluir)";

            using SqlCommand comando = new SqlCommand(sql, conexion);

            comando.Parameters.Add("@Placa", SqlDbType.NVarChar, 20).Value = placa;
            comando.Parameters.Add("@IdExcluir", SqlDbType.Int).Value =
                (object?)idExcluir ?? DBNull.Value;

            await conexion.OpenAsync();

            int cantidad = Convert.ToInt32(await comando.ExecuteScalarAsync());

            return cantidad > 0;
        }

        // REGISTRAR UN VEHICULO
        public async Task<int> Crear(Vehiculo vehiculo)
        {
            using SqlConnection conexion = _conexionBD.ObtenerConexion();

            string sql = @"
                INSERT INTO Vehiculos
                (Placa, Marca, Modelo, Anio, Kilometraje, Color)
                OUTPUT INSERTED.Id
                VALUES
                (@Placa, @Marca, @Modelo, @Anio, @Kilometraje, @Color)";

            using SqlCommand comando = new SqlCommand(sql, conexion);

            comando.Parameters.Add("@Placa", SqlDbType.NVarChar, 20).Value = vehiculo.Placa;
            comando.Parameters.Add("@Marca", SqlDbType.NVarChar, 50).Value = vehiculo.Marca;
            comando.Parameters.Add("@Modelo", SqlDbType.NVarChar, 50).Value = vehiculo.Modelo;
            comando.Parameters.Add("@Anio", SqlDbType.Int).Value = vehiculo.Anio;
            comando.Parameters.Add("@Kilometraje", SqlDbType.Int).Value = vehiculo.Kilometraje;
            comando.Parameters.Add("@Color", SqlDbType.NVarChar, 30).Value =
                (object?)vehiculo.Color ?? DBNull.Value;

            await conexion.OpenAsync();

            return Convert.ToInt32(await comando.ExecuteScalarAsync());
        }

        // MODIFICAR UN VEHICULO
        public async Task<bool> Actualizar(Vehiculo vehiculo)
        {
            using SqlConnection conexion = _conexionBD.ObtenerConexion();

            string sql = @"
                UPDATE Vehiculos
                SET Placa = @Placa,
                    Marca = @Marca,
                    Modelo = @Modelo,
                    Anio = @Anio,
                    Kilometraje = @Kilometraje,
                    Color = @Color
                WHERE Id = @Id";

            using SqlCommand comando = new SqlCommand(sql, conexion);

            comando.Parameters.Add("@Id", SqlDbType.Int).Value = vehiculo.Id;
            comando.Parameters.Add("@Placa", SqlDbType.NVarChar, 20).Value = vehiculo.Placa;
            comando.Parameters.Add("@Marca", SqlDbType.NVarChar, 50).Value = vehiculo.Marca;
            comando.Parameters.Add("@Modelo", SqlDbType.NVarChar, 50).Value = vehiculo.Modelo;
            comando.Parameters.Add("@Anio", SqlDbType.Int).Value = vehiculo.Anio;
            comando.Parameters.Add("@Kilometraje", SqlDbType.Int).Value = vehiculo.Kilometraje;
            comando.Parameters.Add("@Color", SqlDbType.NVarChar, 30).Value =
                (object?)vehiculo.Color ?? DBNull.Value;

            await conexion.OpenAsync();

            return await comando.ExecuteNonQueryAsync() > 0;
        }

        // ELIMINAR UN VEHICULO
        public async Task<bool> Eliminar(int id)
        {
            using SqlConnection conexion = _conexionBD.ObtenerConexion();

            string sql = @"
                DELETE FROM Vehiculos
                WHERE Id = @Id";

            using SqlCommand comando = new SqlCommand(sql, conexion);

            comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await conexion.OpenAsync();

            return await comando.ExecuteNonQueryAsync() > 0;
        }
    }
}
