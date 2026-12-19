using System.Collections.Generic;
using System.Globalization; //de aqui usamos "CultureInfo.InvariantCulture" para permitir el parseo de double a string y de string a double con punto en vez de coma

namespace NeuroHealthDesktop.Repositorios
{
    public class RepositorioPacientesArchivo : IRepositorioPacientes
    {
        private string rutaArchivo;

        public RepositorioPacientesArchivo()
        {
			//verificacion de directorio
			string rutaDatos = "./Datos";
			if (!Directory.Exists(rutaDatos))
			{
				Directory.CreateDirectory(rutaDatos);
			}

			//creacion de la ruta como la combinacion del directorio + el archivo
			rutaArchivo = Path.Combine(rutaDatos, "pacientes.txt");
			//verificacion de existencia del archivo
			if (!File.Exists(rutaArchivo))
			{
				File.Create(rutaArchivo).Close(); //File.Create devuelve un FileStream con el archivo abierto, por lo que tenemos que cerrarlo.
			}
        }

		//escribe el paciente al final del archivo (a no ser que ya exista, en cual caso lo actualiza)
        public void Agregar(Paciente paciente)
        {
			bool yaExiste = BuscarPorDni(paciente.Dni) != null;
			if (yaExiste)
			{
				Actualizar(paciente);
				return;
			}

			//el paciente no esta presente, se agrega
			StreamWriter flujoAppend = new StreamWriter(rutaArchivo, true);
			
			string pacienteString = ConvertirPacienteALinea(paciente);
			flujoAppend.WriteLine(pacienteString);

			flujoAppend.Close();
		}

		//lee todas las lineas del archivo, intenta convertirlas a pacientes, y devuelve todos los pacientes que se pudieron convertir
        public List<Paciente> ObtenerTodos()
        {
			List<Paciente> listaPacientes = new List<Paciente>();

			if (!File.Exists(rutaArchivo)) //verificamos que el archivo exista antes de abrirlo
			{
				return listaPacientes;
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

				Paciente? pacienteActual = ConvertirLineaAPaciente(lineaActual);
				if (pacienteActual == null) //linea con formato invalido
				{
					continue;
				}
				listaPacientes.Add(pacienteActual);

			} while (lineaActual != null);

			flujoRead.Close();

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
			List<Paciente> listaPacientes = ObtenerTodos();
			foreach (Paciente paciente in listaPacientes)
			{
				if (paciente.Dni == dni)
				{
					return true;
				}
			}

			return false;
        }

		//Actualizar un paciente en el archivo parece simple pero presenta complicaciones.
		//Si la cantidad de caracteres en la linea cambia, puede dejar informacion basura (si es mas corta), o sobrescribir la linea siguiente (si es mas larga)
		//En nuestro caso la solucion mas razonable a esto es rescribir el archivo entero con el cambio de ese paciente en especifico
		//De igual manera, esto no termina escalando muy bien, ya que si el archivo tuviera miles de pacientes, rescribir todos ellos para actualizar a 1 solo seria un desperdicio.
        public void Actualizar(Paciente paciente)
        {
			List<Paciente> listaPacientes = ObtenerTodos();
			bool reemplazado = false; //para saber si pudimos encontrar al paciente y reemplazarlo
			for (int i = 0; i<listaPacientes.Count; i++)
			{
				Paciente pacienteExistente = listaPacientes[i];
				if (pacienteExistente.Dni == paciente.Dni)
				{
					listaPacientes[i] = paciente; //reemplazamos el paciente en ese index por el nuevo
					reemplazado = true;
					break;
				}
			}

			if (!reemplazado) //si no encontramos al paciente, no es necesario rescribir el archivo entero, lo podemos simplemente agregar
			{
				Agregar(paciente);
				return;
			}
			GuardarTodos(listaPacientes);
		}

		public List<Paciente> FiltrarPorNivel(NivelUrgencia nivel)
        {
			List<Paciente> pacientesTotales = ObtenerTodos();
			//creamos una lista adicional a la cual le ingresamos todos los pacientes que tengan el nivel adecuado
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
			StreamWriter flujoEscritura = new StreamWriter(rutaArchivo,false); //inicializado con append false (para rescribir el archivo entero)
            foreach (Paciente paciente in pacientes)
			{
				string lineaPaciente = ConvertirPacienteALinea(paciente);
				flujoEscritura.WriteLine(lineaPaciente);
			}
			flujoEscritura.Close();
        }

        private string ConvertirPacienteALinea(Paciente paciente)
        {
			// tipo|dni|nombreApellido|edad|motivo|signos.pulso|signos.temperatura|signos.presion|signos.saturacion|signos.dolor|fechaIngreso|nivelUrgencia|camilla|adultoResponsable
			

			string lineaPaciente =
				//informacion basica
				$"{paciente.Tipo}|{paciente.Dni}|{paciente.NombreApellido}|{paciente.Edad}|{paciente.Motivo}" +

				//signos
				$"|{paciente.Signos.Pulso}" +
				$"|{paciente.Signos.Temperatura.ToString(CultureInfo.InvariantCulture)}" + //la temperatura es convertida a string con el parametro de formato "CultureInfo.InvariantCulture" para que si o si se formatee con un punto para la parte decimal.
				$"|{paciente.Signos.Presion}|{paciente.Signos.Saturacion}|{paciente.Signos.Dolor}" +

				//resto de la informacion basica
				$"|{paciente.FechaIngreso}|{paciente.Nivel}";


			//los dos ultimos campos (requiereCamilla y adultoResponsable) quedan decididos dependiendo del tipo del paciente.
			switch (paciente.Tipo)
			{
				case TipoPaciente.Guardia:
					{
						PacienteGuardia pacienteCasted = (PacienteGuardia)paciente;
						lineaPaciente += $"|{pacienteCasted.RequiereCamilla}|"; //queda vacio el adulto responable
						break;
					}
				case TipoPaciente.Pediatrico: 
					{
						PacientePediatrico pacienteCasted = (PacientePediatrico)paciente;
						lineaPaciente += $"||{pacienteCasted.AdultoResponsable}"; //queda vacio "requiere camilla"
						break;
					}
				default: //tipo generico o no reconocido
					{
						lineaPaciente += "||";
						break;
					}
			}
			
			return lineaPaciente;
		}

        private Paciente? ConvertirLineaAPaciente(string linea)
        {
			string[] valores = linea.Split('|');
			/*
				0 -> tipo
				1 -> dni
				2 -> nombre
				3 -> edad
				4 -> motivo
				5 -> pulso
				6 -> temperatura
				7 -> presion
				8 -> saturacion
				9 -> dolor
				10 -> fecha
				11 -> nivel
				12 -> camilla
				13 -> adulto responsable
			*/
			if (valores.Length < 14) //un paciente debe tener 14 valores guardados (aunque los 2 ultimos esten vacios).
			{
				return null;
			}


			//verificacion de todos los valores en la linea (excepto camilla y adulto responsable, que se verifican despues)
			//abreviamos exitoParse como EP por conveniencia
			bool EPTipo = Enum.TryParse(valores[0], out TipoPaciente tipo);
			bool EPDni = long.TryParse(valores[1], out long dni);
			string nombre = valores[2]; //ya es string
			bool EPEdad = int.TryParse(valores[3], out int edad);
			bool EPMotivo = Enum.TryParse(valores[4], out MotivoConsulta motivo);
			bool EPPulso = int.TryParse(valores[5], out int pulso);
			bool EPTemperatura = double.TryParse(valores[6], CultureInfo.InvariantCulture, out double temperatura); //Aqui nos encontramos con que el archivo de datos de pruebas separaba los decimales con punto, por lo que hay que especificar el formato con "CultureInfo.InvariantCulture", si no double.tryparse busca comas e ignora los puntos.
			string presion = valores[7]; //tambien es string
			bool EPSaturacion = int.TryParse(valores[8], out int saturacion);
			bool EPDolor = int.TryParse(valores[9], out int dolor);
			bool EPFecha = DateTime.TryParse(valores[10], out DateTime fecha);
			bool EPNivel = Enum.TryParse(valores[11], out NivelUrgencia nivel);

			bool exitoParse = EPTipo && EPDni && EPEdad && EPMotivo && EPPulso && EPTemperatura && EPSaturacion && EPDolor && EPFecha && EPNivel;
			if (!exitoParse) //formato invalido
			{
				return null;
			}

			//creacion de la instancia del paciente
			SignosVitales signos = new SignosVitales(pulso, temperatura, presion, saturacion, dolor);
			Paciente pacienteConvertido;
			switch (tipo)
			{
				case TipoPaciente.Guardia:
					{
						bool EPCamilla = bool.TryParse(valores[12], out bool camilla);
						if (!EPCamilla) //formato invalido para el valor de la camilla
						{
							return null;
						}
						pacienteConvertido = new PacienteGuardia(dni, nombre, edad, motivo, signos, camilla);
						break;
					}
				case TipoPaciente.Pediatrico:
					{
						string adulto = valores[13]; //ya es string, no requiere verificacion
						pacienteConvertido = new PacientePediatrico(dni, nombre, edad, motivo, signos, adulto);
						break;
					}
				default: //tipo generico o no reconocido
					{
						return null;
					}
			}

			//reemplazamos los valores por defecto de la fecha de ingreso y el nivel de riesgo por los leidos de la linea (el constructor de paciente los asigna a DateTime.Now y SinEvaluar por defecto)
			pacienteConvertido.FechaIngreso = fecha;
			pacienteConvertido.Nivel = nivel;
			return pacienteConvertido;
        }
    }
}