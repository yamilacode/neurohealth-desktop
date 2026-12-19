namespace NeuroHealthDesktop
{
    public static class RutasDatosLocales
    {
        public static string ObtenerRutaArchivo(string nombreArchivo)
        {
            string carpetaBase = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "NeuroHealthDesktop",
                "Datos");

            if (!Directory.Exists(carpetaBase))
            {
                Directory.CreateDirectory(carpetaBase);
            }

            string rutaDestino = Path.Combine(carpetaBase, nombreArchivo);

            if (!File.Exists(rutaDestino))
            {
                // Si existen datos iniciales junto al ejecutable, los copiamos en el primer arranque
                string rutaDatosJuntoExe = Path.Combine(AppContext.BaseDirectory, "Datos", nombreArchivo);
                string rutaSemillaInstalador = Path.Combine(AppContext.BaseDirectory, "DatosIniciales", nombreArchivo);

                if (File.Exists(rutaDatosJuntoExe))
                {
                    File.Copy(rutaDatosJuntoExe, rutaDestino);
                }
                else if (File.Exists(rutaSemillaInstalador))
                {
                    File.Copy(rutaSemillaInstalador, rutaDestino);
                }
                else
                {
                    using (File.Create(rutaDestino))
                    {
                    }
                }
            }

            return rutaDestino;
        }
    }
}
