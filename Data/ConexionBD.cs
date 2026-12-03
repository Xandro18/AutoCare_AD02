
using Microsoft.Data.SqlClient;

namespace AutoCare_AD02.Data
{
    public class ConexionBD
    {
        private readonly IConfiguration _configuration;

        public ConexionBD(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // Obtener la conexion a SQL Server
        public SqlConnection ObtenerConexion()
        {
            string cadenaConexion = _configuration
                .GetConnectionString("ConexionAutoCare")
                ?? throw new InvalidOperationException(
                    "No se encontro la cadena de conexion ConexionAutoCare."
                );

            return new SqlConnection(cadenaConexion);
        }
    }
}
