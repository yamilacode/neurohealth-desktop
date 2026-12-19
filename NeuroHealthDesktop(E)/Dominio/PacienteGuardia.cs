using System.Net;

namespace NeuroHealthDesktop
{
    public class PacienteGuardia : Paciente
    {
        public bool RequiereCamilla { get; set; }

        public override TipoPaciente Tipo
        {
            get { return TipoPaciente.Guardia; }
        }

        public PacienteGuardia(
            long dni,
            string nombreApellido,
            int edad,
            MotivoConsulta motivo,
            SignosVitales signos,
            bool requiereCamilla)
            : base(dni, nombreApellido, edad, motivo, signos)
        {
            RequiereCamilla = requiereCamilla;
        }

        public override string ObtenerDescripcion()
        {
            // Evaluamos el valor booleano para mostrar un texto limpio en las listas de la pantalla
            string camilla = RequiereCamilla ? "Requiere Camilla" : "No requiere camilla";

            // Retornamos los datos base combinados con la propiedad específica de Guardia
            return $"Paciente de Guardia\n{base.ObtenerDescripcion()}\n[{camilla}]";
        }
    }
    }