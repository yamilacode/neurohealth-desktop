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
            this.servicioPacientes = servicioPacientes;
            CargarEstadisticas();
        }

        private void CargarEstadisticas()
        {
			// 1. Llamamos a los métodos de ServicioPaciente
			int enEspera = servicioPacientes.ContarEnEspera();
			int admitidos = servicioPacientes.ContarAdmitidos();

			int verdes = servicioPacientes.ContarPorNivel(NivelUrgencia.Verde);
			int amarillos = servicioPacientes.ContarPorNivel(NivelUrgencia.Amarillo);
			int rojos = servicioPacientes.ContarPorNivel(NivelUrgencia.Rojo);

			double edadPromedio = servicioPacientes.CalcularEdadPromedioAdmitidos();
			double porcentajeCriticos = servicioPacientes.CalcularPorcentajeCriticos();

			// 2. Asignamos los valores reales a las etiquetas de la pantalla
			lblEnEsperaValor.Text = enEspera.ToString();
			lblAdmitidosValor.Text = admitidos.ToString();
			lblVerdesValor.Text = verdes.ToString();
			lblAmarillosValor.Text = amarillos.ToString();
			lblRojosValor.Text = rojos.ToString();

			// Formateamos los decimales para que queden prolijos con dos lugares (.ToString("F2"))
			lblEdadPromedioValor.Text = edadPromedio.ToString("F2");
			lblPorcentajeCriticosValor.Text = $"{porcentajeCriticos.ToString("F2")} %";
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarEstadisticas();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
