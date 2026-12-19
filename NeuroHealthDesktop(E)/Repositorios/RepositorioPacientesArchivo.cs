using System.Collections.Generic;
using System.Globalization;

namespace NeuroHealthDesktop.Repositorios
{
    public class RepositorioPacientesArchivo : IRepositorioPacientes
    {
        private const string FormatoFecha = "yyyy-MM-dd HH:mm:ss";
        private readonly string rutaArchivo;

        public RepositorioPacientesArchivo()
        {
            string rutaDatos = "./Datos";
            if (!Directory.Exists(rutaDatos))
            {
                Directory.CreateDirectory(rutaDatos);
            }

            rutaArchivo = Path.Combine(rutaDatos, "pacientes.txt");
            if (!File.Exists(rutaArchivo))
            {
                using (File.Create(rutaArchivo))
                {
                }
            }
        }

        public void Agregar(Paciente paciente)
        {
            bool yaExiste = BuscarPorDni(paciente.Dni) != null;
            if (yaExiste)
            {
                Actualizar(paciente);
                return;
            }

            using StreamWriter flujoAppend = new StreamWriter(rutaArchivo, true);
            string pacienteString = ConvertirPacienteALinea(paciente);
            flujoAppend.WriteLine(pacienteString);
        }

        public List<Paciente> ObtenerTodos()
        {
            List<Paciente> listaPacientes = new List<Paciente>();

            if (!File.Exists(rutaArchivo))
            {
                return listaPacientes;
            }

            using StreamReader flujoRead = new StreamReader(rutaArchivo);
            string? lineaActual;
            while ((lineaActual = flujoRead.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(lineaActual))
                {
                    continue;
                }

                Paciente? pacienteActual = ConvertirLineaAPaciente(lineaActual);
                if (pacienteActual != null)
                {
                    listaPacientes.Add(pacienteActual);
                }
            }

            return listaPacientes;
        }

        public Paciente? BuscarPorDni(long dni)
        {
            List<Paciente> listaPacientes = ObtenerTodos();
            foreach (Paciente paciente in listaPacientes)
            {
                if (paciente.Dni == dni)
                {
                    return paciente;
                }
            }
            return null;
        }

        public bool ExisteDni(long dni)
        {
            return BuscarPorDni(dni) != null;
        }

        public void Actualizar(Paciente paciente)
        {
            List<Paciente> listaPacientes = ObtenerTodos();
            bool reemplazado = false;
            for (int i = 0; i < listaPacientes.Count; i++)
            {
                if (listaPacientes[i].Dni == paciente.Dni)
                {
                    listaPacientes[i] = paciente;
                    reemplazado = true;
                    break;
                }
            }

            if (!reemplazado)
            {
                Agregar(paciente);
                return;
            }

            GuardarTodos(listaPacientes);
        }

        public List<Paciente> FiltrarPorNivel(NivelUrgencia nivel)
        {
            List<Paciente> pacientesTotales = ObtenerTodos();
            List<Paciente> pacientesConNivel = new List<Paciente>();
            foreach (Paciente paciente in pacientesTotales)
            {
                if (paciente.Nivel == nivel)
                {
                    pacientesConNivel.Add(paciente);
                }
            }
            return pacientesConNivel;
        }

        private void GuardarTodos(List<Paciente> pacientes)
        {
            using StreamWriter flujoEscritura = new StreamWriter(rutaArchivo, false);
            foreach (Paciente paciente in pacientes)
            {
                string lineaPaciente = ConvertirPacienteALinea(paciente);
                flujoEscritura.WriteLine(lineaPaciente);
            }
        }

        private static string ConvertirPacienteALinea(Paciente paciente)
        {
            // tipo|dni|nombreApellido|edad|motivo|pulso|temperatura|presion|saturacion|dolor|fechaIngreso|nivelUrgencia|camilla|adultoResponsable
            string nombreLimpio = LimpiarTextoPlano(paciente.NombreApellido);
            string presionLimpia = LimpiarTextoPlano(paciente.Signos.Presion);
            string fechaFormateada = paciente.FechaIngreso.ToString(FormatoFecha, CultureInfo.InvariantCulture);

            string lineaPaciente =
                $"{paciente.Tipo}|{paciente.Dni}|{nombreLimpio}|{paciente.Edad}|{paciente.Motivo}" +
                $"|{paciente.Signos.Pulso}" +
                $"|{paciente.Signos.Temperatura.ToString(CultureInfo.InvariantCulture)}" +
                $"|{presionLimpia}|{paciente.Signos.Saturacion}|{paciente.Signos.Dolor}" +
                $"|{fechaFormateada}|{paciente.Nivel}";

            switch (paciente.Tipo)
            {
                case TipoPaciente.Guardia:
                    {
                        PacienteGuardia pacienteCasted = (PacienteGuardia)paciente;
                        lineaPaciente += $"|{pacienteCasted.RequiereCamilla}|";
                        break;
                    }
                case TipoPaciente.Pediatrico:
                    {
                        PacientePediatrico pacienteCasted = (PacientePediatrico)paciente;
                        string adultoLimpio = LimpiarTextoPlano(pacienteCasted.AdultoResponsable);
                        lineaPaciente += $"||{adultoLimpio}";
                        break;
                    }
                default:
                    {
                        lineaPaciente += "||";
                        break;
                    }
            }

            return lineaPaciente;
        }

        private static Paciente? ConvertirLineaAPaciente(string linea)
        {
            string[] valores = linea.Split('|');
            if (valores.Length < 14)
            {
                return null;
            }

            bool epTipo = Enum.TryParse(valores[0], out TipoPaciente tipo);
            bool epDni = long.TryParse(valores[1], out long dni);
            string nombre = valores[2].Trim();
            bool epEdad = int.TryParse(valores[3], out int edad);
            bool epMotivo = Enum.TryParse(valores[4], out MotivoConsulta motivo);
            bool epPulso = int.TryParse(valores[5], out int pulso);
            bool epTemperatura = double.TryParse(valores[6], CultureInfo.InvariantCulture, out double temperatura);
            string presion = valores[7].Trim();
            bool epSaturacion = int.TryParse(valores[8], out int saturacion);
            bool epDolor = int.TryParse(valores[9], out int dolor);
            bool epFecha =
                DateTime.TryParseExact(valores[10], FormatoFecha, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fecha) ||
                DateTime.TryParse(valores[10], out fecha);
            bool epNivel = Enum.TryParse(valores[11], out NivelUrgencia nivel);

            bool exitoParse = epTipo && epDni && epEdad && epMotivo && epPulso && epTemperatura && epSaturacion && epDolor && epFecha && epNivel;
            if (!exitoParse)
            {
                return null;
            }

            SignosVitales signos = new SignosVitales(pulso, temperatura, presion, saturacion, dolor);
            Paciente pacienteConvertido;
            switch (tipo)
            {
                case TipoPaciente.Guardia:
                    {
                        if (!bool.TryParse(valores[12], out bool camilla))
                        {
                            return null;
                        }
                        pacienteConvertido = new PacienteGuardia(dni, nombre, edad, motivo, signos, camilla);
                        break;
                    }
                case TipoPaciente.Pediatrico:
                    {
                        string adulto = valores[13].Trim();
                        pacienteConvertido = new PacientePediatrico(dni, nombre, edad, motivo, signos, adulto);
                        break;
                    }
                default:
                    {
                        return null;
                    }
            }

            pacienteConvertido.FechaIngreso = fecha;
            pacienteConvertido.Nivel = nivel;
            return pacienteConvertido;
        }

        private static string LimpiarTextoPlano(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return string.Empty;
            }

            return texto
                .Replace("\r\n", " ")
                .Replace("\n", " ")
                .Replace("\r", " ")
                .Replace("|", "-")
                .Trim();
        }
    }
}
