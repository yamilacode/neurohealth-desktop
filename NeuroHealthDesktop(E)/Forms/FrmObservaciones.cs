using NeuroHealthDesktop.Servicios;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace NeuroHealthDesktop.Forms
{
    public partial class FrmObservaciones : Form
    {
        private ServicioObservaciones servicioObservaciones;

        public FrmObservaciones(ServicioObservaciones servicioObservaciones, long? dniInicial = null)
        {
            InitializeComponent();
            Tema.InicializarVentana(this);
            this.servicioObservaciones = servicioObservaciones;
            txtDni.MaxLength = 9;
            txtObservacion.MaxLength = 500;

            if (dniInicial.HasValue && dniInicial.Value > 0)
            {
                txtDni.Text = dniInicial.Value.ToString();
                CargarObservaciones(dniInicial.Value);
            }
        }

        private void btnAgregar_Click(object? sender, EventArgs e)
        {
            // 1. Obtenemos y validamos el DNI ingresado
            long dni = ObtenerDni();
            if (dni == 0) return;

            // 2. Validamos que el texto de la observación no esté vacío en la pantalla
            string textoObservacion = txtObservacion.Text.Trim();
            if (string.IsNullOrWhiteSpace(textoObservacion))
            {
                MessageBox.Show("Por favor, ingrese el texto de la observación médica.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Intentamos agregar la observacion
            ResultadoOperacion<Observacion> resultado = servicioObservaciones.AgregarObservacion(dni, textoObservacion);

            if (resultado.Exito)
            {
                MessageBox.Show(resultado.Mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtObservacion.Clear(); // Limpiamos el campo de texto
                CargarObservaciones(dni); // Recargamos la lista en pantalla automáticamente
            }
            else
            {
                MessageBox.Show(resultado.Mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object? sender, EventArgs e)
        {
            long dni = ObtenerDni();
            if (dni != 0)
            {
                CargarObservaciones(dni);
            }
        }

        private void CargarObservaciones(long dni)
        {
            // Limpiamos los ítems de la lista visual
            lstObservaciones.Items.Clear();

            // Pedimos la lista de observaciones al servicio, que ya deberia estar ordenada
            List<Observacion> observaciones = servicioObservaciones.ObtenerObservacionesPorPaciente(dni);

            // Si la lista tiene elementos, los mostramos
            if (observaciones != null && observaciones.Count > 0)
            {
                foreach (Observacion obs in observaciones)
                {
                    lstObservaciones.Items.Add(obs.ToString());
                }
            }
            else
            {
                lstObservaciones.Items.Add("El paciente no registra observaciones médicas o no existe.");
            }
        }

        private long ObtenerDni()
        {
            string dniTexto = txtDni.Text.Trim();

            if (string.IsNullOrWhiteSpace(dniTexto))
            {
                MessageBox.Show("Por favor, ingrese un número de DNI.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return 0;
            }

            if (!int.TryParse(dniTexto, out int dniInt) || dniInt <= 0)
            {
                MessageBox.Show("El DNI debe ser un número entero válido y positivo.", "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }

            return dniInt;
        }

        private void btnCerrar_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
