using System;
using System.Collections.Generic;
using NeuroHealthDesktop.Repositorios;

namespace NeuroHealthDesktop.Servicios
{
    public class ServicioPacientes
    {
        private Queue<Paciente> colaEspera;
        private List<Paciente> pacientesAdmitidos;

        private IRepositorioPacientes repositorioPacientes;
        private IServicioTriaje servicioTriaje;

        public ServicioPacientes(IRepositorioPacientes repositorioPacientes, IServicioTriaje servicioTriaje)
        {
            this.repositorioPacientes = repositorioPacientes;
            this.servicioTriaje = servicioTriaje;

            colaEspera = new Queue<Paciente>();
            pacientesAdmitidos = new List<Paciente>();

            CargarDatosInicialesDesdeRepositorio();
        }

        private void CargarDatosInicialesDesdeRepositorio()
        {
            // Traemos el listado completo persistido en el archivo pacientes.txt
            List<Paciente> todosLosPacientes = repositorioPacientes.ObtenerTodos();

            foreach (Paciente p in todosLosPacientes)
            {
                // Regla de Negocio: Si no fue evaluado va a la Cola de Espera inicial (FIFO)
                if (p.Nivel == NivelUrgencia.SinEvaluar)
                {
                    colaEspera.Enqueue(p);
                }
                else
                {
                    // Si ya tiene asignado Verde, Amarillo o Rojo, va a la lista de Admitidos
                    pacientesAdmitidos.Add(p);
                }
            }
        }

        public ResultadoOperacion<Paciente> RegistrarPaciente(Paciente paciente)
        {
            // 1. VALIDACIÓN DE PACIENTE NULO
            if (paciente == null)
            {
                return ResultadoOperacion<Paciente>.Error("Los datos del paciente no son válidos.");
            }

            // 2. VALIDACIÓN DE DNI LOGICA 
            if (paciente.Dni <= 0)
            {
                return ResultadoOperacion<Paciente>.Error("El número de DNI debe ser un valor positivo válido.");
            }

            // 3. VALIDACIÓN DE NOMBRE Y APELLIDO
            if (string.IsNullOrWhiteSpace(paciente.NombreApellido))
            {
                return ResultadoOperacion<Paciente>.Error("El nombre y apellido del paciente es un campo obligatorio.");
            }

            // 4. VALIDACIÓN DE DUPLICADOS EN ARCHIVO O COLAS ACTIVAS
            if (repositorioPacientes.ExisteDni(paciente.Dni) || BuscarPacientePorDniLocal(paciente.Dni) != null)
            {
                return ResultadoOperacion<Paciente>.Error("Error: Ya se encuentra registrado un paciente con ese número de DNI.");
            }

            // 5. PROCESAMIENTO: Se inserta en la cola de atención por orden de llegada
            colaEspera.Enqueue(paciente);

            // 6. PERSISTENCIA: Grabamos en el archivo pacientes.txt a través del repositorio
            repositorioPacientes.Agregar(paciente);

            return ResultadoOperacion<Paciente>.Correcto("Paciente registrado en la cola de espera de forma exitosa.", paciente);
        }

        public List<Paciente> ObtenerColaEspera()
        {
            // Convertimos la estructura interna Queue a una List para facilitar la visualización en las grillas
            return new List<Paciente>(colaEspera);
        }

        public List<Paciente> ObtenerPacientesAdmitidos()
        {
            return pacientesAdmitidos;
        }

        public List<Paciente> ObtenerTodos()
        {
            return repositorioPacientes.ObtenerTodos();
        }

        public ResultadoOperacion<Paciente> EvaluarSiguientePaciente()
        {
            // Controlamos si hay alguien esperando turno
            if (colaEspera.Count == 0)
            {
                return ResultadoOperacion<Paciente>.Error("No hay pacientes en la cola de espera para evaluar.");
            }

            // Desencolamos (FIFO) al próximo paciente de la fila
            Paciente pacienteAEvaluar = colaEspera.Dequeue();

            // Usamos el ServicioTriaje que completamos en el primer paso para calcular la gravedad
            NivelUrgencia nivelAsignado = servicioTriaje.Clasificar(pacienteAEvaluar.Signos);
            pacienteAEvaluar.Nivel = nivelAsignado;

            // Actualizamos su estado pasándolo a la lista de pacientes admitidos en la guardia
            pacientesAdmitidos.Add(pacienteAEvaluar);

            // Impactamos el cambio de nivel del paciente en el archivo físico .txt
            repositorioPacientes.Actualizar(pacienteAEvaluar);

            return ResultadoOperacion<Paciente>.Correcto($"Evaluación completada. Nivel asignado: {nivelAsignado}", pacienteAEvaluar);
        }

        public ResultadoOperacion<Paciente> BuscarPacientePorDni(long dni)
        {
            Paciente encontrado = BuscarPacientePorDniLocal(dni)!;

            if (encontrado != null)
            {
                return ResultadoOperacion<Paciente>.Correcto("Paciente localizado en el sistema.", encontrado);
            }

            return ResultadoOperacion<Paciente>.Error("No se encontró ningún paciente con el DNI especificado.");
        }

        public List<Paciente> FiltrarPorNivel(NivelUrgencia nivel)
        {
            List<Paciente> filtrados = new List<Paciente>();
            foreach (Paciente p in pacientesAdmitidos)
            {
                if (p.Nivel == nivel)
                {
                    filtrados.Add(p);
                }
            }
            return filtrados;
        }

        public int ContarEnEspera()
        {
            return colaEspera.Count;
        }

        public int ContarAdmitidos()
        {
            return pacientesAdmitidos.Count;
        }

        public int ContarPorNivel(NivelUrgencia nivel)
        {
            int contador = 0;
            foreach (Paciente p in pacientesAdmitidos)
            {
                if (p.Nivel == nivel) contador++;
            }
            return contador;
        }

        public double CalcularEdadPromedioAdmitidos()
        {
            if (pacientesAdmitidos.Count == 0) return 0.0; //valor por defecto

            int sumaEdades = 0;
            foreach (Paciente p in pacientesAdmitidos)
            {
                sumaEdades += p.Edad;
            }
            return (double)sumaEdades / pacientesAdmitidos.Count;
        }

        public double CalcularPorcentajeCriticos()
        {
            if (pacientesAdmitidos.Count == 0) return 0.0; //valor por defecto

            int cantidadRojos = ContarPorNivel(NivelUrgencia.Rojo);
            return ((double)cantidadRojos / pacientesAdmitidos.Count) * 100.0;
        }

        // Método auxiliar privado de búsqueda interna en memoria (evita redundancia)
        private Paciente? BuscarPacientePorDniLocal(long dni)
        {
            // Buscamos primero en la cola de espera
            foreach (Paciente p in colaEspera)
            {
                if (p.Dni == dni) return p;
            }

            // Si no estaba ahí, buscamos en los que ya están admitidos
            foreach (Paciente p in pacientesAdmitidos)
            {
                if (p.Dni == dni) return p;
            }

            return null;
        }
    }
}
