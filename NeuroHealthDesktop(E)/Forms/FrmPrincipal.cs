using NeuroHealthDesktop.Repositorios;
using NeuroHealthDesktop.Servicios;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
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
        private static readonly Font FuenteNivel = new Font("Segoe UI Semibold", 9.5F);

        public FrmPrincipal()
        {
            InitializeComponent();
            Tema.InicializarVentana(this);

            InicializarDependencias();
            ConfigurarGrillas();
            ActualizarGrillas();

            panelBanner.Tag = $"Motor: {motorPersistenciaActivo}";
            panelBanner.Invalidate();

            Text = $"NeuroHealth Desktop — [{motorPersistenciaActivo}]";
            lblEstado.Text = $"Sistema operativo. Persistencia activa: {motorPersistenciaActivo} | Doble clic en un paciente para ver su ficha clínica completa.";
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
            ConfigurarGrillaPacientes(dgvColaEspera, "Estado", ColorTranslator.FromHtml("#312E81"));
            ConfigurarGrillaPacientes(dgvPacientesAdmitidos, "Triaje", ColorTranslator.FromHtml("#115E59"));
        }

        private void ConfigurarGrillaPacientes(DataGridView grilla, string tituloNivel, Color colorCabecera)
        {
            Tema.EstilizarGrilla(grilla, colorCabecera);

            grilla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grilla.MultiSelect = false;
            grilla.ReadOnly = true;
            grilla.AutoGenerateColumns = false;
            grilla.RowHeadersVisible = false;

            grilla.Columns.Clear();
            grilla.Columns.Add("Dni", "DNI");
            grilla.Columns.Add("NombreApellido", "Nombre Completo");
            grilla.Columns.Add("Edad", "Edad");
            grilla.Columns.Add("Tipo", "Tipo");
            grilla.Columns.Add("Motivo", "Motivo");
            grilla.Columns.Add("Nivel", tituloNivel);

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
            dgvColaEspera.DataSource = cola;

            // 2. Cargamos los admitidos
            dgvPacientesAdmitidos.DataSource = null;
            List<Paciente> admitidos = servicioPacientes.ObtenerPacientesAdmitidos();
            dgvPacientesAdmitidos.DataSource = admitidos;

            // 3. Actualizamos contadores y tarjetas KPI en vivo
            int cantEspera = servicioPacientes.ContarEnEspera();
            int cantAdmitidos = servicioPacientes.ContarAdmitidos();
            int cantRojos = servicioPacientes.ContarPorNivel(NivelUrgencia.Rojo);
            int cantAmarillos = servicioPacientes.ContarPorNivel(NivelUrgencia.Amarillo);
            int cantVerdes = servicioPacientes.ContarPorNivel(NivelUrgencia.Verde);

            lblKpiEsperaValor.Text = cantEspera.ToString();
            lblKpiRojosValor.Text = cantRojos.ToString();
            lblKpiAmarillosValor.Text = cantAmarillos.ToString();
            lblKpiVerdesValor.Text = cantVerdes.ToString();

            lblBadgeEspera.Text = $"{cantEspera} en espera";
            lblBadgeAdmitidos.Text = $"{cantAdmitidos} admitidos";
        }

        private async void btnEvaluarPaciente_Click(object? sender, EventArgs e)
        {
            btnEvaluarPaciente.Enabled = false;

            progressBarEvaluacion.Visible = true;
            progressBarEvaluacion.Style = ProgressBarStyle.Marquee;
            lblEstado.Text = "Evaluando signos vitales del siguiente paciente en la cola...";

            await Task.Delay(1200);

            progressBarEvaluacion.Visible = false;
            btnEvaluarPaciente.Enabled = true;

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

            ActualizarGrillas();
            lblEstado.Text = $"Panel actualizado. Persistencia activa: {motorPersistenciaActivo}.";
        }

        private void btnNuevoPaciente_Click(object? sender, EventArgs e)
        {
            FrmRegistrarPaciente frmReg = new FrmRegistrarPaciente(this.servicioPacientes);
            if (frmReg.ShowDialog(this) == DialogResult.OK)
            {
                ActualizarGrillas();
            }
        }

        private void btnObservaciones_Click(object? sender, EventArgs e)
        {
            long? dniSeleccionado = null;
            if (dgvPacientesAdmitidos.CurrentRow?.DataBoundItem is Paciente pacAdmitido)
            {
                dniSeleccionado = pacAdmitido.Dni;
            }

            FrmObservaciones frmObs = new FrmObservaciones(servicioObservaciones, dniSeleccionado);
            frmObs.ShowDialog(this);
        }

        private void btnEstadisticas_Click(object? sender, EventArgs e)
        {
            FrmEstadisticas frmEst = new FrmEstadisticas(this.servicioPacientes);
            frmEst.ShowDialog(this);
        }

        private void btnActualizar_Click(object? sender, EventArgs e)
        {
            ActualizarGrillas();
            lblEstado.Text = $"Datos sincronizados manualmente ({DateTime.Now:HH:mm:ss}).";
        }

        private void btnSalir_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void dgvPacientesAdmitidos_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || sender is not DataGridView grilla)
            {
                return;
            }

            if (grilla.Columns[e.ColumnIndex].DataPropertyName != "Nivel" || e.Value is not NivelUrgencia nivel)
            {
                return;
            }

            (Color fondo, Color texto) = Tema.ColoresNivel(nivel);
            e.CellStyle!.BackColor = fondo;
            e.CellStyle.ForeColor = texto;
            e.CellStyle.SelectionBackColor = fondo;
            e.CellStyle.SelectionForeColor = texto;
            e.CellStyle.Font = FuenteNivel;
            e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void grillaPacienteDobleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || sender is not DataGridView grilla)
            {
                return;
            }

            DataGridViewRow fila = grilla.Rows[e.RowIndex];
            if (fila.DataBoundItem is not Paciente paciente)
            {
                return;
            }

            MessageBox.Show(paciente.ObtenerDescripcion(), "Ficha clínica del paciente", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
