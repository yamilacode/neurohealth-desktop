namespace NeuroHealthDesktop
{
    public abstract class Paciente
    {
        public long Dni { get; set; }
        public string NombreApellido { get; set; }
        public int Edad { get; set; }
        public MotivoConsulta Motivo { get; set; }
        public SignosVitales Signos { get; set; }
        public DateTime FechaIngreso { get; set; }
        public NivelUrgencia Nivel { get; set; }

        public abstract TipoPaciente Tipo { get; }

        protected Paciente(long dni, string nombreApellido, int edad, MotivoConsulta motivo, SignosVitales signos)
        {
            Dni = dni;
            NombreApellido = nombreApellido;
            Edad = edad;
            Motivo = motivo;
            Signos = signos;
            FechaIngreso = DateTime.Now;
            Nivel = NivelUrgencia.SinEvaluar;
        }

        public virtual string ObtenerDescripcion()
        {
            return $"{Dni} - {NombreApellido} - ({Edad} Años) - Motivo: {Motivo}\n\n" +
                $"Pulso: {Signos.Pulso} lpm - Temperatura: {Signos.Temperatura:0.0} °C - Presión: {Signos.Presion} - Saturación: {Signos.Saturacion}% - Dolor: {Signos.Dolor}/10\n" +
                $"Fecha de ingreso: {FechaIngreso:dd/MM/yyyy HH:mm} - Nivel de urgencia: {Nivel}";
        }
    }
}
