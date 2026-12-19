namespace NeuroHealthDesktop.Servicios
{
    public class ServicioTriaje : IServicioTriaje
    {
        public NivelUrgencia Clasificar(SignosVitales signos)
        {
            // Evaluamos de mayor a menor gravedad según el enunciado
            if (EsRojo(signos))
            {
                return NivelUrgencia.Rojo;
            }

            if (EsAmarillo(signos))
            {
                return NivelUrgencia.Amarillo;
            }

            // Si no es rojo ni amarillo, por descarte es verde
            return NivelUrgencia.Verde;
        }

        private bool EsRojo(SignosVitales signos)
        {
            // Reglas del enunciado: cumple AL MENOS UNA de estas condiciones
            return signos.Saturacion < 90 ||
                   signos.Pulso > 120 ||
                   signos.Temperatura >= 39.0 ||
                   signos.Dolor >= 9;
        }

        private bool EsAmarillo(SignosVitales signos)
        {
            // Reglas del enunciado: rangos intermedios
            return (signos.Saturacion >= 90 && signos.Saturacion <= 94) ||
                   (signos.Pulso >= 100 && signos.Pulso <= 120) ||
                   (signos.Temperatura >= 38.0 && signos.Temperatura <= 38.9) ||
                   (signos.Dolor >= 6 && signos.Dolor <= 8);
        }
    }
}
