using NeuroHealthDesktop.Servicios;
using System;
using System.Windows.Forms;

namespace NeuroHealthDesktop.Forms
{
    public partial class FrmRegistrarPaciente : Form
    {
        private ServicioPacientes servicioPacientes;

        public FrmRegistrarPaciente(ServicioPacientes servicioPacientes)
        {
            InitializeComponent();
            Tema.InicializarVentana(this);
            this.servicioPacientes = servicioPacientes;
            CargarCombos();
            ConfigurarEstadoInicial();
        }

        private void CargarCombos()
        {
            cmbMotivo.DataSource = Enum.GetValues(typeof(MotivoConsulta));
            cmbTipoPaciente.DataSource = Enum.GetValues(typeof(TipoPaciente));
        }

        private void ConfigurarEstadoInicial()
        {
            // Alineamos límites de controles con las restricciones CHECK de SQL Server (NeuroHealthDB)
            txtDni.MaxLength = 9;
            txtNombreApellido.MaxLength = 100;
            txtPresion.MaxLength = 20;
            txtAdultoResponsable.MaxLength = 100;

            nudPulso.Minimum = 1;
            nudPulso.Maximum = 250;
            nudPulso.Value = 75;

            nudTemperatura.Minimum = 30.0m;
            nudTemperatura.Maximum = 45.0m;
            nudTemperatura.Value = 36.5m;

            nudSaturacion.Minimum = 0;
            nudSaturacion.Maximum = 100;
            nudSaturacion.Value = 98;

            nudDolor.Minimum = 0;
            nudDolor.Maximum = 10;

            txtPresion.Text = "120/80";

            cmbTipoPaciente.SelectedItem = TipoPaciente.Guardia;
            ActualizarCamposAdicionales(TipoPaciente.Guardia);
        }

        private void cmbTipoPaciente_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbTipoPaciente.SelectedItem != null)
            {
                TipoPaciente tipo = (TipoPaciente)cmbTipoPaciente.SelectedItem;
				ActualizarCamposAdicionales(tipo);
            }
        }

        private void ActualizarCamposAdicionales(TipoPaciente tipo)
        {
            bool esPediatrico = tipo == TipoPaciente.Pediatrico;
            this.txtAdultoResponsable.Enabled = esPediatrico;
            this.chkRequiereCamilla.Enabled = !esPediatrico;

            if (esPediatrico)
            {
                chkRequiereCamilla.Checked = false;
                if (nudEdad.Value > 17)
                {
                    nudEdad.Value = 10;
                }
                nudEdad.Maximum = 17;
            }
            else
            {
                txtAdultoResponsable.Clear();
                nudEdad.Maximum = 120;
            }
        }

        private void btnGuardar_Click(object? sender, EventArgs e)
        {
			Paciente? nuevoPaciente = CrearPacienteDesdeFormulario();
			if (nuevoPaciente == null)
			{
				return;
			}
			ResultadoOperacion<Paciente> resultado = servicioPacientes.RegistrarPaciente(nuevoPaciente);
			if (resultado.Exito)
			{
				MessageBox.Show(resultado.Mensaje, "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
			    this.DialogResult = DialogResult.OK;
		        Close();
			}
			else
			{
				MessageBox.Show(resultado.Mensaje, "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
        }

		private Paciente? CrearPacienteDesdeFormulario()
		{
			//validacion dni (compatible con tipo INT de SQL Server)
			bool exitoDni = int.TryParse(txtDni.Text.Trim(), out int dniInt);
			if (!exitoDni || dniInt <= 0) {
				MessageBox.Show("Por favor ingrese un DNI numérico válido y positivo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return null;
			}
			long dni = dniInt;

			//validacion nombre
			string nombreApellido = txtNombreApellido.Text.Replace("|", "-").Trim();
			if (string.IsNullOrWhiteSpace(nombreApellido))
			{
				MessageBox.Show("Por favor, ingrese el nombre completo del paciente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return null;
			}

			//validacion edad
			//el elemento visual ya viene con un control de minimo/maximo, por lo que podemos tomar el valor como es
			int edad = (int)nudEdad.Value;

			//validacion de motivo y tipo
			MotivoConsulta? motivo = (MotivoConsulta?)cmbMotivo.SelectedItem;
			TipoPaciente? tipo = (TipoPaciente?)cmbTipoPaciente.SelectedItem;
			if (motivo == null)
			{
				MessageBox.Show("Debe seleccionar un motivo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return null;
			}
			if (tipo == null)
			{
				MessageBox.Show("Debe seleccionar un tipo de paciente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return null;
			}

			//validacion de signos
			int pulso = (int)nudPulso.Value;
			double temperatura = (double)nudTemperatura.Value;
			//presion
			string presion = txtPresion.Text;
			if (!ValidarPresion(presion))
			{
				MessageBox.Show("Por favor ingrese una presion valida. Debe seguir el formato \"Max/Min\" Max y Min siendo valores enteros", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return null;
			}
			int saturacion = (int)nudSaturacion.Value;
			int dolor = (int)nudDolor.Value;
			SignosVitales signos = new SignosVitales(pulso,temperatura,presion,saturacion,dolor);

			//creacion del paciente
			switch (tipo)
			{
				case TipoPaciente.Pediatrico:
					{
						string adultoResponsable = txtAdultoResponsable.Text.Replace("|", "-").Trim();
						if (string.IsNullOrWhiteSpace(adultoResponsable)) {
							MessageBox.Show("Para pacientes pediátricos es obligatorio registrar un Adulto Responsable.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
							return null;
						}
						return new PacientePediatrico(dni, nombreApellido, edad, (MotivoConsulta)motivo, signos, adultoResponsable);
					}
				case TipoPaciente.Guardia:
					{
						bool requiereCamilla = chkRequiereCamilla.Checked;
						return new PacienteGuardia(dni, nombreApellido, edad, (MotivoConsulta)motivo, signos, requiereCamilla);
					}
				default: //tipo no reconocido
					{
						return null;
					}
			}
        }

		private static bool ValidarPresion(string presion)
		{
			if (string.IsNullOrWhiteSpace(presion))
			{
				return false;
			}

			//separamos los valores de la presion con la barra /
			string[] maxMin = presion.Split("/");
			if (maxMin.Length != 2) //si la separacion nos dio una cantidad distinta a 2 elementos, no es el formato correcto
			{
				return false;
			}

			//convertimos los dos lados de la barra a numeros (presion maxima/minima)
			bool exitoMax = int.TryParse(maxMin[0], out int max);
			bool exitoMin = int.TryParse(maxMin[1], out int min);
			if (!exitoMax || !exitoMin)
			{
				return false;
			}

			//ambos valores deben ser positivos
			if (max < 0 || min < 0)
			{
				return false;
			}

			//la presion minima no puede ser mayor a la maxima
			if (min > max)
			{
				return false;
			}
			return true;
		}

        private void btnCancelar_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
