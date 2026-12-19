using NeuroHealthDesktop.Repositorios;
using NeuroHealthDesktop.Servicios;
using System;
using System.Drawing; // Necesario para pintar los colores de las filas
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NeuroHealthDesktop.Forms
{
	public partial class FrmPrincipal : Form
	{
		private IRepositorioPacientes repositorioPacientes;
		private IRepositorioObservaciones repositorioObservaciones;
		private IServicioTriaje servicioTriaje;
		private ServicioPacientes servicioPacientes;
		private ServicioObservaciones servicioObservaciones;

		public FrmPrincipal()
		{
			InitializeComponent();

			InicializarDependencias();
			ConfigurarGrillas();
			ActualizarGrillas();

			lblEstado.Text = "Sistema NeuroHealth iniciado y listo para operar.";
			progressBarEvaluacion.Visible = false;
		}

		private void InicializarDependencias()
		{
			// Inicialización de los archivos físicos y los servicios del motor lógico
			repositorioPacientes = new RepositorioPacientesArchivo();
			repositorioObservaciones = new RepositorioObservacionesArchivo();
			servicioTriaje = new ServicioTriaje();

			servicioPacientes = new ServicioPacientes(repositorioPacientes, servicioTriaje);
			servicioObservaciones = new ServicioObservaciones(repositorioObservaciones, repositorioPacientes);
		}

		private void ConfigurarGrillas()
		{
			// Configuramos las columnas para ambas grillas visuales
			ConfigurarGrillaPacientes(dgvColaEspera, false);
			ConfigurarGrillaPacientes(dgvPacientesAdmitidos, true);
		}

		private void ConfigurarGrillaPacientes(DataGridView grilla, bool mostrarNivelTexto)
		{
			grilla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			grilla.MultiSelect = false;
			grilla.ReadOnly = true;
			grilla.AutoGenerateColumns = false;
			grilla.RowHeadersVisible = false;

			// Establecemos las columnas de la grilla
			grilla.Columns.Clear();
			grilla.Columns.Add("Dni", "DNI");
			grilla.Columns.Add("NombreApellido", "Nombre Completo");
			grilla.Columns.Add("Edad", "Edad");
			grilla.Columns.Add("Motivo", "Motivo de Consulta");

			if (mostrarNivelTexto)
			{
				grilla.Columns.Add("Nivel", "Triaje (Gravedad)");
			}

			// Mapeamos las propiedades exactas de la clase Paciente (Dni, NombreApellido, Edad, Motivo, Nivel)
			grilla.Columns[0].DataPropertyName = "Dni";
			grilla.Columns[1].DataPropertyName = "NombreApellido";
			grilla.Columns[2].DataPropertyName = "Edad";
			grilla.Columns[3].DataPropertyName = "Motivo";

			if (mostrarNivelTexto)
			{
				grilla.Columns[4].DataPropertyName = "Nivel";
			}

			grilla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
		}

		private void ActualizarGrillas()
		{
			// 1. Cargamos la cola de espera
			dgvColaEspera.DataSource = null;
			List<Paciente> cola = servicioPacientes.ObtenerColaEspera();
			if (cola != null)
			{
				dgvColaEspera.DataSource = cola;
			}

			// 2. Cargamos los admitidos
			dgvPacientesAdmitidos.DataSource = null;
			List<Paciente> admitidos = servicioPacientes.ObtenerPacientesAdmitidos();
			if (admitidos != null)
			{
				dgvPacientesAdmitidos.DataSource = admitidos;
			}
		}

		//declarada como funcion asincronica (async). corre en segundo plano
		private async void btnEvaluarPaciente_Click(object sender, EventArgs e)
		{
			btnEvaluarPaciente.Enabled = false;

			progressBarEvaluacion.Visible = true;
			progressBarEvaluacion.Style = ProgressBarStyle.Marquee;
			lblEstado.Text = "Evaluando signos vitales del siguiente paciente en la cola...";

			await Task.Run(() =>
			{
				Thread.Sleep(1200); // Pequeña simulación visual en segundo plano para la barra
			});
			progressBarEvaluacion.Visible = false;
			btnEvaluarPaciente.Enabled = true;

			// Intentamos evaluar un paciente
			ResultadoOperacion<Paciente> resultado = servicioPacientes.EvaluarSiguientePaciente();

			if (resultado.Exito && resultado.Dato != null)
			{
				MessageBox.Show(
					$"{resultado.Mensaje}\n\nPaciente: {resultado.Dato.NombreApellido}\nClasificación obtenida: {resultado.Dato.Nivel}",
					"Triaje Concluido",
					MessageBoxButtons.OK,
					MessageBoxIcon.Information
				);
			}
			else
			{
				MessageBox.Show(resultado.Mensaje, "Información", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}

			ActualizarGrillas(); // Refrescamos las tablas en vivo
			lblEstado.Text = "Panel de control actualizado.";
		}

		private void btnNuevoPaciente_Click(object sender, EventArgs e)
		{
			// 1. Creamos la instancia del formulario de creacion de pacientes
			FrmRegistrarPaciente frmReg = new FrmRegistrarPaciente(this.servicioPacientes);

			// 2. Abrimos la ventana como un cuadro de diálogo
			if (frmReg.ShowDialog() == DialogResult.OK)
			{
				// 3. Si se creo el paciente con exito, actualizamos la grilla
				ActualizarGrillas();
			}
		}

		private void btnObservaciones_Click(object sender, EventArgs e)
		{
			// Creamos y mostramos la ventana de observaciones
			FrmObservaciones frmObs = new FrmObservaciones(servicioObservaciones);
			frmObs.ShowDialog();
		}

		private void btnEstadisticas_Click(object sender, EventArgs e)
		{
			// Creamos y mostramos la ventana de estadisticas
			FrmEstadisticas frmEst = new FrmEstadisticas(this.servicioPacientes);
			frmEst.ShowDialog();
		}

		private void btnActualizar_Click(object sender, EventArgs e)
		{
			ActualizarGrillas();
			lblEstado.Text = "Datos de las grillas actualizados manualmente.";
		}

		private void btnSalir_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void dgvPacientesAdmitidos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
			// verificamos que la celda actualizandose este en la columna de nivel
			if (dgvPacientesAdmitidos.Columns[e.ColumnIndex].DataPropertyName != "Nivel")
			{
				return;
			}

			// Pintamos las filas de la grilla según la urgencia del paciente
			NivelUrgencia? nivel = (NivelUrgencia?)e.Value;
			DataGridViewCell celda = dgvPacientesAdmitidos.Rows[e.RowIndex].Cells[e.ColumnIndex];
			switch (nivel)
			{
				case NivelUrgencia.Rojo:
					{
						celda.Style.BackColor = Color.LightCoral;
						celda.Style.ForeColor = Color.Black;
						break;
					}
				case NivelUrgencia.Amarillo:
					{
						celda.Style.BackColor = Color.Khaki;
						celda.Style.ForeColor = Color.Black;
						break;
					}
				case NivelUrgencia.Verde:
					{
						celda.Style.BackColor = Color.LightGreen;
						celda.Style.ForeColor = Color.Black;
						break;
					}
				default:
					{
						break;
					}
			}
		}

		//al darle doble click a algun paciente en cualquiera de las 2 grillas, muestra su descripcion en un messagebox
		private void grillaPacienteDobleClick(object sender, DataGridViewCellEventArgs e)
		{
			DataGridView grilla = (DataGridView)sender;

			DataGridViewRow fila = grilla.Rows[e.RowIndex];
			Paciente? paciente = (Paciente?)fila.DataBoundItem;
			if (paciente == null)
			{
				return;
			}
			MessageBox.Show(paciente.ObtenerDescripcion(), "Descripcion del paciente", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}
	}
}
