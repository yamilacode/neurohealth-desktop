using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace NeuroHealthDesktop.Repositorios
{
    public class RepositorioPacientesSql : IRepositorioPacientes
    {
        private const string ColumnasSelect = @"
            TipoPaciente, Dni, NombreApellido, Edad, Motivo,
            Pulso, Temperatura, Presion, Saturacion, Dolor,
            FechaIngreso, Nivel, RequiereCamilla, AdultoResponsable";

        public void Agregar(Paciente paciente)
        {
            if (ExisteDni(paciente.Dni))
            {
                Actualizar(paciente);
                return;
            }

            const string sql = @"
                INSERT INTO Pacientes
                (
                    TipoPaciente, Dni, NombreApellido, Edad, Motivo,
                    Pulso, Temperatura, Presion, Saturacion, Dolor,
                    FechaIngreso, Nivel, RequiereCamilla, AdultoResponsable
                )
                VALUES
                (
                    @TipoPaciente, @Dni, @NombreApellido, @Edad, @Motivo,
                    @Pulso, @Temperatura, @Presion, @Saturacion, @Dolor,
                    @FechaIngreso, @Nivel, @RequiereCamilla, @AdultoResponsable
                );";

            using SqlConnection conexion = ConexionDB.ObtenerConexion();
            conexion.Open();

            using SqlCommand comando = new SqlCommand(sql, conexion);
            CargarParametrosPaciente(comando, paciente);
            comando.ExecuteNonQuery();
        }

        public List<Paciente> ObtenerTodos()
        {
            List<Paciente> pacientes = new List<Paciente>();
            string sql = $"SELECT {ColumnasSelect} FROM Pacientes ORDER BY IdPaciente ASC;";

            using SqlConnection conexion = ConexionDB.ObtenerConexion();
            conexion.Open();

            using SqlCommand comando = new SqlCommand(sql, conexion);
            using SqlDataReader reader = comando.ExecuteReader();

            while (reader.Read())
            {
                Paciente? paciente = MapearPaciente(reader);
                if (paciente != null)
                {
                    pacientes.Add(paciente);
                }
            }

            return pacientes;
        }

        public Paciente? BuscarPorDni(long dni)
        {
            if (dni <= 0 || dni > int.MaxValue)
            {
                return null;
            }

            string sql = $"SELECT {ColumnasSelect} FROM Pacientes WHERE Dni = @Dni;";

            using SqlConnection conexion = ConexionDB.ObtenerConexion();
            conexion.Open();

            using SqlCommand comando = new SqlCommand(sql, conexion);
            comando.Parameters.Add("@Dni", SqlDbType.Int).Value = (int)dni;

            using SqlDataReader reader = comando.ExecuteReader();
            if (reader.Read())
            {
                return MapearPaciente(reader);
            }

            return null;
        }

        public bool ExisteDni(long dni)
        {
            if (dni <= 0 || dni > int.MaxValue)
            {
                return false;
            }

            const string sql = "SELECT COUNT(1) FROM Pacientes WHERE Dni = @Dni;";

            using SqlConnection conexion = ConexionDB.ObtenerConexion();
            conexion.Open();

            using SqlCommand comando = new SqlCommand(sql, conexion);
            comando.Parameters.Add("@Dni", SqlDbType.Int).Value = (int)dni;

            int cantidad = Convert.ToInt32(comando.ExecuteScalar());
            return cantidad > 0;
        }

        public void Actualizar(Paciente paciente)
        {
            const string sql = @"
                UPDATE Pacientes
                SET
                    TipoPaciente = @TipoPaciente,
                    NombreApellido = @NombreApellido,
                    Edad = @Edad,
                    Motivo = @Motivo,
                    Pulso = @Pulso,
                    Temperatura = @Temperatura,
                    Presion = @Presion,
                    Saturacion = @Saturacion,
                    Dolor = @Dolor,
                    FechaIngreso = @FechaIngreso,
                    Nivel = @Nivel,
                    RequiereCamilla = @RequiereCamilla,
                    AdultoResponsable = @AdultoResponsable
                WHERE Dni = @Dni;";

            using SqlConnection conexion = ConexionDB.ObtenerConexion();
            conexion.Open();

            using SqlCommand comando = new SqlCommand(sql, conexion);
            CargarParametrosPaciente(comando, paciente);
            int filasAfectadas = comando.ExecuteNonQuery();

            if (filasAfectadas == 0)
            {
                Agregar(paciente);
            }
        }

        public List<Paciente> FiltrarPorNivel(NivelUrgencia nivel)
        {
            List<Paciente> pacientes = new List<Paciente>();
            string sql = $"SELECT {ColumnasSelect} FROM Pacientes WHERE Nivel = @Nivel ORDER BY IdPaciente ASC;";

            using SqlConnection conexion = ConexionDB.ObtenerConexion();
            conexion.Open();

            using SqlCommand comando = new SqlCommand(sql, conexion);
            comando.Parameters.Add("@Nivel", SqlDbType.NVarChar, 20).Value = nivel.ToString();

            using SqlDataReader reader = comando.ExecuteReader();
            while (reader.Read())
            {
                Paciente? paciente = MapearPaciente(reader);
                if (paciente != null)
                {
                    pacientes.Add(paciente);
                }
            }

            return pacientes;
        }

        private static void CargarParametrosPaciente(SqlCommand comando, Paciente paciente)
        {
            comando.Parameters.Add("@TipoPaciente", SqlDbType.NVarChar, 20).Value = paciente.Tipo.ToString();
            comando.Parameters.Add("@Dni", SqlDbType.Int).Value = checked((int)paciente.Dni);
            comando.Parameters.Add("@NombreApellido", SqlDbType.NVarChar, 100).Value = Recortar(paciente.NombreApellido, 100);
            comando.Parameters.Add("@Edad", SqlDbType.Int).Value = Math.Max(0, paciente.Edad);
            comando.Parameters.Add("@Motivo", SqlDbType.NVarChar, 50).Value = paciente.Motivo.ToString();
            comando.Parameters.Add("@Pulso", SqlDbType.Int).Value = Math.Max(1, paciente.Signos.Pulso);

            SqlParameter paramTemp = comando.Parameters.Add("@Temperatura", SqlDbType.Decimal);
            paramTemp.Precision = 4;
            paramTemp.Scale = 1;
            paramTemp.Value = Math.Clamp(Math.Round((decimal)paciente.Signos.Temperatura, 1), 30.0m, 45.0m);

            comando.Parameters.Add("@Presion", SqlDbType.NVarChar, 20).Value = Recortar(paciente.Signos.Presion, 20);
            comando.Parameters.Add("@Saturacion", SqlDbType.Int).Value = Math.Clamp(paciente.Signos.Saturacion, 0, 100);
            comando.Parameters.Add("@Dolor", SqlDbType.Int).Value = Math.Clamp(paciente.Signos.Dolor, 0, 10);
            comando.Parameters.Add("@FechaIngreso", SqlDbType.DateTime2).Value = paciente.FechaIngreso;
            comando.Parameters.Add("@Nivel", SqlDbType.NVarChar, 20).Value = paciente.Nivel.ToString();

            // Cumplimiento estricto de CK_Pacientes_DatosPorTipo en SQL Server
            SqlParameter paramCamilla = comando.Parameters.Add("@RequiereCamilla", SqlDbType.Bit);
            SqlParameter paramAdulto = comando.Parameters.Add("@AdultoResponsable", SqlDbType.NVarChar, 100);

            if (paciente is PacienteGuardia guardia)
            {
                paramCamilla.Value = guardia.RequiereCamilla;
                paramAdulto.Value = DBNull.Value;
            }
            else if (paciente is PacientePediatrico pediatrico)
            {
                paramCamilla.Value = DBNull.Value;
                paramAdulto.Value = Recortar(pediatrico.AdultoResponsable, 100);
            }
            else
            {
                paramCamilla.Value = DBNull.Value;
                paramAdulto.Value = DBNull.Value;
            }
        }

        private static Paciente? MapearPaciente(SqlDataReader reader)
        {
            string tipoTexto = reader.GetString(0);
            long dni = reader.GetInt32(1);
            string nombre = reader.GetString(2);
            int edad = reader.GetInt32(3);
            string motivoTexto = reader.GetString(4);
            int pulso = reader.GetInt32(5);
            double temperatura = (double)reader.GetDecimal(6);
            string presion = reader.GetString(7);
            int saturacion = reader.GetInt32(8);
            int dolor = reader.GetInt32(9);
            DateTime fechaIngreso = reader.GetDateTime(10);
            string nivelTexto = reader.GetString(11);

            if (!Enum.TryParse(tipoTexto, out TipoPaciente tipo) ||
                !Enum.TryParse(motivoTexto, out MotivoConsulta motivo) ||
                !Enum.TryParse(nivelTexto, out NivelUrgencia nivel))
            {
                return null;
            }

            SignosVitales signos = new SignosVitales(pulso, temperatura, presion, saturacion, dolor);
            Paciente paciente;

            switch (tipo)
            {
                case TipoPaciente.Guardia:
                    {
                        bool requiereCamilla = !reader.IsDBNull(12) && reader.GetBoolean(12);
                        paciente = new PacienteGuardia(dni, nombre, edad, motivo, signos, requiereCamilla);
                        break;
                    }
                case TipoPaciente.Pediatrico:
                    {
                        string adultoResponsable = reader.IsDBNull(13) ? string.Empty : reader.GetString(13);
                        paciente = new PacientePediatrico(dni, nombre, edad, motivo, signos, adultoResponsable);
                        break;
                    }
                default:
                    {
                        return null;
                    }
            }

            paciente.FechaIngreso = fechaIngreso;
            paciente.Nivel = nivel;
            return paciente;
        }

        private static string Recortar(string texto, int maxLongitud)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return string.Empty;
            }

            string limpio = texto.Trim();
            return limpio.Length <= maxLongitud ? limpio : limpio.Substring(0, maxLongitud);
        }
    }
}
