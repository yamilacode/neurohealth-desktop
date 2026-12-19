using System.Collections.Generic;
using System.Globalization;

namespace NeuroHealthDesktop.Repositorios
{
    public class RepositorioObservacionesArchivo : IRepositorioObservaciones
    {
        private const string FormatoFecha = "yyyy-MM-dd HH:mm:ss";
        private readonly string rutaArchivo;

        public RepositorioObservacionesArchivo()
        {
            string rutaDatos = "./Datos";
            if (!Directory.Exists(rutaDatos))
            {
                Directory.CreateDirectory(rutaDatos);
            }

            rutaArchivo = Path.Combine(rutaDatos, "observaciones.txt");
            if (!File.Exists(rutaArchivo))
            {
                using (File.Create(rutaArchivo))
                {
                }
            }
        }

        public void Agregar(Observacion observacion)
        {
            using StreamWriter flujoAppend = new StreamWriter(rutaArchivo, true);
            string observacionEnString = ConvertirObservacionALinea(observacion);
            flujoAppend.WriteLine(observacionEnString);
        }

        public List<Observacion> ObtenerTodas()
        {
            List<Observacion> observaciones = new List<Observacion>();

            if (!File.Exists(rutaArchivo))
            {
                return observaciones;
            }

            using StreamReader flujoRead = new StreamReader(rutaArchivo);
            string? lineaActual;
            while ((lineaActual = flujoRead.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(lineaActual))
                {
                    continue;
                }

                Observacion? observacionActual = ConvertirLineaAObservacion(lineaActual);
                if (observacionActual != null)
                {
                    observaciones.Add(observacionActual);
                }
            }

            return observaciones;
        }

        public List<Observacion> ObtenerPorDniPaciente(long dniPaciente)
        {
            List<Observacion> observacionesPaciente = new List<Observacion>();
            List<Observacion> observacionesTotales = ObtenerTodas();

            foreach (Observacion observacion in observacionesTotales)
            {
                if (dniPaciente == observacion.DniPaciente)
                {
                    observacionesPaciente.Add(observacion);
                }
            }

            return observacionesPaciente;
        }

        public int ObtenerProximoId()
        {
            int? id = null;
            List<Observacion> observaciones = ObtenerTodas();
            foreach (Observacion observacion in observaciones)
            {
                if (id == null || observacion.Id > id)
                {
                    id = observacion.Id;
                }
            }

            return id != null ? id.Value + 1 : 1;
        }

        private static string ConvertirObservacionALinea(Observacion observacion)
        {
            string fechaFormateada = observacion.Fecha.ToString(FormatoFecha, CultureInfo.InvariantCulture);
            string textoLimpio = LimpiarTextoPlano(observacion.Texto);

            // id|dni|fecha|texto
            return $"{observacion.Id}|{observacion.DniPaciente}|{fechaFormateada}|{textoLimpio}";
        }

        private static Observacion? ConvertirLineaAObservacion(string linea)
        {
            string[] valores = linea.Split('|');
            /*
                0 -> id
                1 -> dni
                2 -> fecha
                3 -> texto
            */
            if (valores.Length < 4)
            {
                return null;
            }

            bool exitoParseId = int.TryParse(valores[0], out int id);
            bool exitoParseDni = long.TryParse(valores[1], out long dni);
            bool exitoParseFecha =
                DateTime.TryParseExact(valores[2], FormatoFecha, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fecha) ||
                DateTime.TryParse(valores[2], out fecha);

            string texto = valores.Length == 4
                ? valores[3].Trim()
                : string.Join(" - ", valores, 3, valores.Length - 3).Trim();

            if (!exitoParseId || !exitoParseDni || !exitoParseFecha)
            {
                return null;
            }

            return new Observacion(id, dni, fecha, texto);
        }

        public static string LimpiarTextoPlano(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return string.Empty;
            }

            // Limpiamos saltos de línea y el delimitador '|' para evitar corromper el archivo plano
            return texto
                .Replace("\r\n", " ")
                .Replace("\n", " ")
                .Replace("\r", " ")
                .Replace("|", "-")
                .Trim();
        }
    }
}
