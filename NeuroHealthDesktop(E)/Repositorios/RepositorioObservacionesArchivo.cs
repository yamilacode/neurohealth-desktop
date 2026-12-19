using System.Collections.Generic;

namespace NeuroHealthDesktop.Repositorios
{
    public class RepositorioObservacionesArchivo : IRepositorioObservaciones
    {
        private string rutaArchivo;

        public RepositorioObservacionesArchivo()
        {
			//verificacion de directorio
			string rutaDatos = "./Datos";
			if (!Directory.Exists(rutaDatos)) {
				Directory.CreateDirectory(rutaDatos);
			}

			//combinacion de ruta con el nombre del archivo
			rutaArchivo = Path.Combine(rutaDatos, "observaciones.txt");
			//verificacion de existencia del archivo
			if (!File.Exists(rutaArchivo))
			{
				File.Create(rutaArchivo).Close(); //File.Create devuelve un FileStream con el archivo abierto, por lo que tenemos que cerrarlo.
			}
        }

		//escribe la observacion al final del archivo
        public void Agregar(Observacion observacion)
        {
			StreamWriter flujoAppend = new StreamWriter(rutaArchivo, true);

			string ObservacionEnString = ConvertirObservacionALinea(observacion);
			flujoAppend.WriteLine(ObservacionEnString);

			flujoAppend.Close();
		}

		public List<Observacion> ObtenerTodas()
        {
			List<Observacion> observaciones = new List<Observacion>();

			if (!File.Exists(rutaArchivo)) //verificamos que el archivo exista
			{
				return observaciones;
			}

			string? lineaActual = null;
			StreamReader flujoRead = new StreamReader(rutaArchivo);
			do //lectura y conversion de lineas
			{
				lineaActual = flujoRead.ReadLine();
				if (lineaActual == null) //llegamos al final del archivo
				{
					continue;
				}

				Observacion? observacionActual = ConvertirLineaAObservacion(lineaActual);
				if (observacionActual == null) //linea con formato invalido
				{
					continue;
				}
				observaciones.Add(observacionActual);

			} while (lineaActual != null);
			flujoRead.Close();

			return observaciones;
        }

		//filtra todas las observaciones y devuelve una nueva lista con solo las que estan ligadas al dni dado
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

		//Buscamos el id mas alto, y devolvemos ese id + 1.
		//Si no hay ninguna observacion valida registrada, directamente devolvemos el id n°1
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

            return (id != null ? (int)id+1 : 1);
        }

        private string ConvertirObservacionALinea(Observacion observacion)
        {
			// id|dni|fecha|texto
			return $"{observacion.Id}|{observacion.DniPaciente}|{observacion.Fecha}|{observacion.Texto}";
        }

        private Observacion? ConvertirLineaAObservacion(string linea)
        {
			string[] valores = linea.Split('|');
			/*
				0 -> id
				1 -> dni
				2 -> fecha
				3 -> texto
			*/
			if (valores.Length < 4) //la linea esta incompleta, una observacion debe tener 4 valores
			{
				return null;
			}

			//verificacion del formato de los valores
			bool exitoParseId = int.TryParse(valores[0], out int id);
			bool exitoParseDni = long.TryParse(valores[1], out long dni);
			bool exitoParseFecha = DateTime.TryParse(valores[2], out DateTime fecha);
			string texto = valores[3]; //no es necesario verificar el texto, porque ya es de tipo string. 
			if (!exitoParseId || !exitoParseDni || !exitoParseFecha) //formato invalido para alguno de los valores
			{
				return null;
			}

            return new Observacion(id,dni,fecha,texto);
        }
    }
}
