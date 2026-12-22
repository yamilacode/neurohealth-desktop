using NeuroHealthDesktop.Servicios;
using System;
using System.Windows.Forms;

namespace NeuroHealthDesktop.Forms
{
    public partial class FrmEstadisticas : Form
    {
        private ServicioPacientes servicioPacientes;

        public FrmEstadisticas(ServicioPacientes servicioPacientes)
        {
            InitializeComponent();
            Tema.InicializarVentana(this);
            this.servicioPacientes = servicioPacientes;
            CargarEstadisticas();
        }

        private void CargarEstadisticas()
        {
            int enEspera = servicioPacientes.ContarEnEspera();
            int admitidos = servicioPacientes.ContarAdmitidos();

            int verdes = servicioPacientes.ContarPorNivel(NivelUrgencia.Verde);
            int amarillos = servicioPacientes.ContarPorNivel(NivelUrgencia.Amarillo);
            int rojos = servicioPacientes.ContarPorNivel(NivelUrgencia.Rojo);

            double edadPromedio = servicioPacientes.CalcularEdadPromedioAdmitidos();
            double porcentajeCriticos = servicioPacientes.CalcularPorcentajeCriticos();

            lblEnEsperaValor.Text = enEspera.ToString();
            lblAdmitidosValor.Text = admitidos.ToString();
            lblVerdesValor.Text = verdes.ToString();
            lblAmarillosValor.Text = amarillos.ToString();
            lblRojosValor.Text = rojos.ToString();

            lblEdadPromedioValor.Text = $"{edadPromedio:F1} años";
            lblPorcentajeCriticosValor.Text = $"{porcentajeCriticos:F1} %";
        }

        private void btnActualizar_Click(object? sender, EventArgs e)
        {
            CargarEstadisticas();
        }

        private void btnCerrar_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
