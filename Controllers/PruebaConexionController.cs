using AutoCare_AD02.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace AutoCare_AD02.Controllers
{
    public class PruebaConexionController : Controller
    {
        private readonly ConexionBD _conexionBD;

        public PruebaConexionController(ConexionBD conexionBD)
        {
            _conexionBD = conexionBD;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                using SqlConnection conexion =
                    _conexionBD.ObtenerConexion();

                await conexion.OpenAsync();

                string consulta = "SELECT COUNT(*) FROM Vehiculos";

                using SqlCommand comando =
                    new SqlCommand(consulta, conexion);

                int totalVehiculos = Convert.ToInt32(
                    await comando.ExecuteScalarAsync()
                );

                return Content(
                    "CONEXION EXITOSA CON AUTOCARE_AD02. " +
                    "Total de vehiculos: " + totalVehiculos
                );
            }
            catch (Exception ex)
            {
                return Content("ERROR DE CONEXION: " + ex.Message);
            }
        }
    }
}