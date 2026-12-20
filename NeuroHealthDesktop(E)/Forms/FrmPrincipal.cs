using NeuroHealthDesktop.Repositorios;
using NeuroHealthDesktop.Servicios;
using System;
using System.Diagnostics.CodeAnalysis;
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
		private string motorPersistenciaActivo = string.Empty;

		public FrmPrincipal()
		{
			InitializeComponent();

			Icon? iconoApp = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
			if (iconoApp != null)
			{
				Icon = iconoApp;
			}

			InicializarDependencias();
			ConfigurarGrillas();
			ActualizarGrillas();

			Text = $"NeuroHealth Desktop — [{motorPersistenciaActivo}]";
			lblEstado.Text = $"Sistema listo. Persistencia activa: {motorPersistenciaActivo}.";
			progressBarEvaluacion.Visible = false;
		}

		[MemberNotNull(
			nameof(repositorioPacientes),
			nameof(repositorioObservaciones),
			nameof(servicioTriaje),
			nameof(servicioPacientes),
			nameof(servicioObservaciones))]
		private void InicializarDependencias()
		{
			// Modo híbrido: usa SQL Server (NeuroHealthDB) por defecto y cae a archivos locales si SQL Server no está disponible
			string modoConfigurado = ConexionDB.ObtenerModoPersistencia();
			bool usarSql = !modoConfigurado.Equals("Archivos", StringComparison.OrdinalIgnoreCase) &&
			               ConexionDB.ProbarConexion(out _);

			if (usarSql)
			{
				repositorioPacientes = new RepositorioPacientesSql();
				repositorioObservaciones = new RepositorioObservacionesSql();
				motorPersistenciaActivo = "SQL Server (NeuroHealthDB)";
			}
			else
			{
				repositorioPacientes = new RepositorioPacientesArchivo();
				repositorioObservaciones = new RepositorioObservacionesArchivo();
				motorPersistenciaActivo = "Archivos locales";
			}

			servicioTriaje = new ServicioTriaje();
			servicioPacientes = new ServicioPacientes(repositorioPacientes, servicioTriaje);
			servicioObservaciones = new ServicioObservaciones(repositorioObservaciones, repositorioPacientes);
		}

		private void ConfigurarGrillas()
		{
			// Configuramos las columnas para ambas grillas incluyendo Tipo de paciente y Nivel
			ConfigurarGrillaPacientes(dgvColaEspera, "Nivel");
			ConfigurarGrillaPacientes(dgvPacientesAdmitidos, "Triaje");
		}

		private void ConfigurarGrillaPacientes(DataGridView grilla, string tituloNivel)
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
			grilla.Columns.Add("Tipo", "Tipo");
			grilla.Columns.Add("Motivo", "Motivo");
			grilla.Columns.Add("Nivel", tituloNivel);

			// Mapeamos las propiedades exactas de la clase Paciente y ajustamos proporciones
			grilla.Columns[0].DataPropertyName = "Dni";
			grilla.Columns[0].FillWeight = 15;

			grilla.Columns[1].DataPropertyName = "NombreApellido";
			grilla.Columns[1].FillWeight = 26;

			grilla.Columns[2].DataPropertyName = "Edad";
			grilla.Columns[2].FillWeight = 9;

			grilla.Columns[3].DataPropertyName = "Tipo";
			grilla.Columns[3].FillWeight = 14;

			grilla.Columns[4].DataPropertyName = "Motivo";
			grilla.Columns[4].FillWeight = 21;

			grilla.Columns[5].DataPropertyName = "Nivel";
			grilla.Columns[5].FillWeight = 15;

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
			if (e.RowIndex < 0 || e.ColumnIndex < 0)
			{
				return;
			}

			DataGridView grilla = (DataGridView)sender;

			// Verificamos que la celda actualizándose esté en la columna de Nivel
			if (grilla.Columns[e.ColumnIndex].DataPropertyName != "Nivel" || e.Value is not NivelUrgencia nivel)
			{
				return;
			}

			// Pintamos la celda de estado/urgencia según el nivel del paciente
			DataGridViewCell celda = grilla.Rows[e.RowIndex].Cells[e.ColumnIndex];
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
				case NivelUrgencia.SinEvaluar:
					{
						celda.Style.BackColor = Color.Gainsboro;
						celda.Style.ForeColor = Color.Black;
						break;
					}
			}
		}

		// Al darle doble click a algún paciente en cualquiera de las 2 grillas, muestra su descripción en un MessageBox
		private void grillaPacienteDobleClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex < 0)
			{
				return;
			}

			DataGridView grilla = (DataGridView)sender;
			DataGridViewRow fila = grilla.Rows[e.RowIndex];
			Paciente? paciente = (Paciente?)fila.DataBoundItem;
			if (paciente == null)
			{
				return;
			}
			MessageBox.Show(paciente.ObtenerDescripcion(), "Descripción del paciente", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}
	}
}
