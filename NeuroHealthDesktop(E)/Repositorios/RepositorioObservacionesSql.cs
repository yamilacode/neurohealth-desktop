using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace NeuroHealthDesktop.Repositorios
{
    public class RepositorioObservacionesSql : IRepositorioObservaciones
    {
        public void Agregar(Observacion observacion)
        {
            const string sql = @"
                INSERT INTO Observaciones (DniPaciente, Fecha, Texto)
                OUTPUT INSERTED.IdObservacion
                VALUES (@DniPaciente, @Fecha, @Texto);";

            using SqlConnection conexion = ConexionDB.ObtenerConexion();
            conexion.Open();

            using SqlCommand comando = new SqlCommand(sql, conexion);
            comando.Parameters.Add("@DniPaciente", SqlDbType.Int).Value = checked((int)observacion.DniPaciente);
            comando.Parameters.Add("@Fecha", SqlDbType.DateTime2).Value = observacion.Fecha;

            string textoLimpio = observacion.Texto.Trim();
            if (textoLimpio.Length > 500)
            {
                textoLimpio = textoLimpio.Substring(0, 500);
            }
            comando.Parameters.Add("@Texto", SqlDbType.NVarChar, 500).Value = textoLimpio;

            object? idGenerado = comando.ExecuteScalar();
            if (idGenerado != null && idGenerado != DBNull.Value)
            {
                observacion.Id = Convert.ToInt32(idGenerado);
            }
        }

        public List<Observacion> ObtenerTodas()
        {
            List<Observacion> observaciones = new List<Observacion>();
            const string sql = @"
                SELECT IdObservacion, DniPaciente, Fecha, Texto
                FROM Observaciones
                ORDER BY Fecha DESC, IdObservacion DESC;";

            using SqlConnection conexion = ConexionDB.ObtenerConexion();
            conexion.Open();

            using SqlCommand comando = new SqlCommand(sql, conexion);
            using SqlDataReader reader = comando.ExecuteReader();

            while (reader.Read())
            {
                observaciones.Add(MapearObservacion(reader));
            }

            return observaciones;
        }

        public List<Observacion> ObtenerPorDniPaciente(long dniPaciente)
        {
            List<Observacion> observaciones = new List<Observacion>();
            if (dniPaciente <= 0 || dniPaciente > int.MaxValue)
            {
                return observaciones;
            }

            const string sql = @"
                SELECT IdObservacion, DniPaciente, Fecha, Texto
                FROM Observaciones
                WHERE DniPaciente = @DniPaciente
                ORDER BY Fecha DESC, IdObservacion DESC;";

            using SqlConnection conexion = ConexionDB.ObtenerConexion();
            conexion.Open();

            using SqlCommand comando = new SqlCommand(sql, conexion);
            comando.Parameters.Add("@DniPaciente", SqlDbType.Int).Value = (int)dniPaciente;

            using SqlDataReader reader = comando.ExecuteReader();
            while (reader.Read())
            {
                observaciones.Add(MapearObservacion(reader));
            }

            return observaciones;
        }

        public int ObtenerProximoId()
        {
            const string sql = "SELECT ISNULL(MAX(IdObservacion), 0) + 1 FROM Observaciones;";

            using SqlConnection conexion = ConexionDB.ObtenerConexion();
            conexion.Open();

            using SqlCommand comando = new SqlCommand(sql, conexion);
            return Convert.ToInt32(comando.ExecuteScalar());
        }

        private static Observacion MapearObservacion(SqlDataReader reader)
        {
            int id = reader.GetInt32(0);
            long dni = reader.GetInt32(1);
            DateTime fecha = reader.GetDateTime(2);
            string texto = reader.GetString(3);

            return new Observacion(id, dni, fecha, texto);
        }
    }
}
