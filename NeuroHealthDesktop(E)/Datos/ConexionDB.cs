using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace NeuroHealthDesktop
{
    public static class ConexionDB
    {
        private const string CadenaPorDefecto =
            "Server=(localdb)\\MSSQLLocalDB;Database=NeuroHealthDB;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=3;";

        public static string ObtenerModoPersistencia()
        {
            try
            {
                string rutaConfig = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
                if (File.Exists(rutaConfig))
                {
                    using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(rutaConfig));
                    if (doc.RootElement.TryGetProperty("Persistencia", out JsonElement seccion) &&
                        seccion.TryGetProperty("Modo", out JsonElement modoProp))
                    {
                        string? modo = modoProp.GetString();
                        if (!string.IsNullOrWhiteSpace(modo))
                        {
                            return modo.Trim();
                        }
                    }
                }
            }
            catch
            {
                // Si el archivo JSON no existe o tiene formato inválido, operamos en modo Auto
            }

            return "Auto";
        }

        public static string ObtenerCadenaConexion()
        {
            try
            {
                string rutaConfig = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
                if (File.Exists(rutaConfig))
                {
                    using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(rutaConfig));
                    if (doc.RootElement.TryGetProperty("Persistencia", out JsonElement seccion) &&
                        seccion.TryGetProperty("ConnectionString", out JsonElement connProp))
                    {
                        string? cadena = connProp.GetString();
                        if (!string.IsNullOrWhiteSpace(cadena))
                        {
                            return cadena;
                        }
                    }
                }
            }
            catch
            {
                // Fallback a la instancia local por defecto
            }

            return CadenaPorDefecto;
        }

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(ObtenerCadenaConexion());
        }

        public static bool ProbarConexion(out string detalleError)
        {
            try
            {
                using SqlConnection conexion = ObtenerConexion();
                conexion.Open();
                using SqlCommand cmd = new SqlCommand("SELECT 1;", conexion);
                cmd.ExecuteScalar();
                detalleError = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                detalleError = ex.Message;
                return false;
            }
        }
    }
}
