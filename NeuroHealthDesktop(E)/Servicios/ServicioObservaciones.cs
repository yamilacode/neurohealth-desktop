using System;
using System.Collections.Generic;
using NeuroHealthDesktop.Repositorios; // Acceso a las interfaces de datos

namespace NeuroHealthDesktop.Servicios
{
    public class ServicioObservaciones
    {
        private IRepositorioObservaciones repositorioObservaciones;
        private IRepositorioPacientes repositorioPacientes;

        public ServicioObservaciones(IRepositorioObservaciones repositorioObservaciones, IRepositorioPacientes repositorioPacientes)
        {
            this.repositorioObservaciones = repositorioObservaciones;
            this.repositorioPacientes = repositorioPacientes;
        }

        public ResultadoOperacion<Observacion> AgregarObservacion(long dniPaciente, string texto)
        {
            // VALIDACIÓN DEL TEXTO: Verificar que no esté vacío ni contenga únicamente caracteres inválidos
            if (string.IsNullOrWhiteSpace(texto) || string.IsNullOrWhiteSpace(texto.Replace("|", "")))
            {
                return ResultadoOperacion<Observacion>.Error("El texto de la observación no puede estar vacío.");
            }

            string textoLimpio = RepositorioObservacionesArchivo.LimpiarTextoPlano(texto);

            // VALIDACIÓN DEL PACIENTE: El paciente debe existir en el sistema
            Paciente? paciente = repositorioPacientes.BuscarPorDni(dniPaciente);
            if (paciente == null)
            {
                return ResultadoOperacion<Observacion>.Error("No se encontró ningún paciente registrado con el DNI ingresado.");
            }

            // VALIDACIÓN DE TRIAJE: El paciente debe haber sido evaluado primero
            if (paciente.Nivel == NivelUrgencia.SinEvaluar)
            {
                return ResultadoOperacion<Observacion>.Error("No se pueden registrar observaciones para pacientes que aún no han sido evaluados en el triaje.");
            }

            // PROCESAMIENTO: Si pasa todas las validaciones, generamos el ID correspondiente
            int proximoId = repositorioObservaciones.ObtenerProximoId();
            Observacion nuevaObservacion = new Observacion(proximoId, dniPaciente, textoLimpio);

            // GUARDADO: Se envía al repositorio para que impacte en observaciones.txt
            repositorioObservaciones.Agregar(nuevaObservacion);

            return ResultadoOperacion<Observacion>.Correcto("Observación médica registrada con éxito.", nuevaObservacion);
        }

        public List<Observacion> ObtenerObservacionesPorPaciente(long dniPaciente)
        {
            // Buscamos la lista de observaciones vinculadas al DNI desde el repositorio
            List<Observacion> observaciones = repositorioObservaciones.ObtenerPorDniPaciente(dniPaciente);

            // REGLA DE NEGOCIO (LIFO): Ordenar las observaciones cronológicamente de la más reciente a la más antigua
            // Comparamos las fechas de manera inversa para lograr el comportamiento de pila (el último arriba)
            observaciones.Sort((a, b) => b.Fecha.CompareTo(a.Fecha));

            return observaciones;
        }

        public List<Observacion> ObtenerTodas()
        {
            // Trae el listado completo de observaciones registradas en el archivo histórico
            return repositorioObservaciones.ObtenerTodas();
        }
    }
}