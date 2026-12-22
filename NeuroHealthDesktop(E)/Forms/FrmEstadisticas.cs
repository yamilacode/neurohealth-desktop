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
            Tema.AplicarFormulario(this);
            AplicarEstiloIndicadores();
            this.servicioPacientes = servicioPacientes;
            CargarEstadisticas();
        }

        // Convierte cada par etiqueta/valor en una "tarjeta" con acento de color
        private void AplicarEstiloIndicadores()
        {
            (Label nombre, Label valor, Color acento)[] indicadores =
            {
                (lblEnEspera, lblEnEsperaValor, Tema.TextoSecundario),
                (lblAdmitidos, lblAdmitidosValor, Tema.Primario),
                (lblVerdes, lblVerdesValor, Tema.Verde),
                (lblAmarillos, lblAmarillosValor, Tema.Amarillo),
                (lblRojos, lblRojosValor, Tema.Rojo),
                (lblEdadPromedio, lblEdadPromedioValor, Tema.Primario),
                (lblPorcentajeCriticos, lblPorcentajeCriticosValor, Tema.Rojo),
            };

            foreach (var (nombre, valor, acento) in indicadores)
            {
                Panel tarjeta = new Panel
                {
                    BackColor = Tema.Superficie,
                    Location = new Point(nombre.Left - 14, nombre.Top - 12),
                    Size = new Size(515, nombre.Height + 24),
                };
                tarjeta.Controls.Add(new Panel { Dock = DockStyle.Left, Width = 6, BackColor = acento });
                Controls.Add(tarjeta);
                tarjeta.SendToBack();

                nombre.BackColor = Tema.Superficie;
                nombre.ForeColor = Tema.TextoPrincipal;
                valor.BackColor = Tema.Superficie;
                valor.ForeColor = acento;
                valor.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                valor.Top = nombre.Top - 4;
            }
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
