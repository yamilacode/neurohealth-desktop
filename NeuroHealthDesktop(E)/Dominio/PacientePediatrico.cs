using System.Net;

namespace NeuroHealthDesktop
{
    public class PacientePediatrico : Paciente
    {
        public string AdultoResponsable { get; set; }

        public override TipoPaciente Tipo
        {
            get { return TipoPaciente.Pediatrico; }
        }

        public PacientePediatrico(
            long dni,
            string nombreApellido,
            int edad,
            MotivoConsulta motivo,
            SignosVitales signos,
            string adultoResponsable)
            : base(dni, nombreApellido, edad, motivo, signos)
        {
            AdultoResponsable = adultoResponsable;
        }

        public override string ObtenerDescripcion()
        {
            // Retornamos los datos base del paciente combinados con el nombre del tutor a cargo
            return $"Paciente Pediatrico\n{base.ObtenerDescripcion()}\nTutor: {AdultoResponsable}";
        }
    }
}
