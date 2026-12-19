namespace NeuroHealthDesktop.Forms
{
    partial class FrmRegistrarPaciente
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblDni;
        private System.Windows.Forms.Label lblNombreApellido;
        private System.Windows.Forms.Label lblEdad;
        private System.Windows.Forms.Label lblMotivo;
        private System.Windows.Forms.Label lblPulso;
        private System.Windows.Forms.Label lblTemperatura;
        private System.Windows.Forms.Label lblPresion;
        private System.Windows.Forms.Label lblSaturacion;
        private System.Windows.Forms.Label lblDolor;
        private System.Windows.Forms.Label lblTipoPaciente;
        private System.Windows.Forms.Label lblAdultoResponsable;
        private System.Windows.Forms.Label lblAyuda;
        private System.Windows.Forms.TextBox txtDni;
        private System.Windows.Forms.TextBox txtNombreApellido;
        private System.Windows.Forms.TextBox txtPresion;
        private System.Windows.Forms.TextBox txtAdultoResponsable;
        private System.Windows.Forms.NumericUpDown nudEdad;
        private System.Windows.Forms.NumericUpDown nudPulso;
        private System.Windows.Forms.NumericUpDown nudTemperatura;
        private System.Windows.Forms.NumericUpDown nudSaturacion;
        private System.Windows.Forms.NumericUpDown nudDolor;
        private System.Windows.Forms.ComboBox cmbMotivo;
        private System.Windows.Forms.ComboBox cmbTipoPaciente;
        private System.Windows.Forms.CheckBox chkRequiereCamilla;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

		private void InitializeComponent()
		{
			lblTitulo = new Label();
			lblDni = new Label();
			lblNombreApellido = new Label();
			lblEdad = new Label();
			lblMotivo = new Label();
			lblPulso = new Label();
			lblTemperatura = new Label();
			lblPresion = new Label();
			lblSaturacion = new Label();
			lblDolor = new Label();
			lblTipoPaciente = new Label();
			lblAdultoResponsable = new Label();
			lblAyuda = new Label();
			txtDni = new TextBox();
			txtNombreApellido = new TextBox();
			txtPresion = new TextBox();
			txtAdultoResponsable = new TextBox();
			nudEdad = new NumericUpDown();
			nudPulso = new NumericUpDown();
			nudTemperatura = new NumericUpDown();
			nudSaturacion = new NumericUpDown();
			nudDolor = new NumericUpDown();
			cmbMotivo = new ComboBox();
			cmbTipoPaciente = new ComboBox();
			chkRequiereCamilla = new CheckBox();
			btnGuardar = new Button();
			btnCancelar = new Button();
			((System.ComponentModel.ISupportInitialize)nudEdad).BeginInit();
			((System.ComponentModel.ISupportInitialize)nudPulso).BeginInit();
			((System.ComponentModel.ISupportInitialize)nudTemperatura).BeginInit();
			((System.ComponentModel.ISupportInitialize)nudSaturacion).BeginInit();
			((System.ComponentModel.ISupportInitialize)nudDolor).BeginInit();
			SuspendLayout();
			// 
			// lblTitulo
			// 
			lblTitulo.AutoSize = true;
			lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
			lblTitulo.ForeColor = SystemColors.HighlightText;
			lblTitulo.Location = new Point(22, 18);
			lblTitulo.Name = "lblTitulo";
			lblTitulo.Size = new Size(314, 30);
			lblTitulo.TabIndex = 0;
			lblTitulo.Text = "Registro de paciente - Nuevo";
			// 
			// lblDni
			// 
			lblDni.AutoSize = true;
			lblDni.ForeColor = SystemColors.HighlightText;
			lblDni.Location = new Point(30, 92);
			lblDni.Name = "lblDni";
			lblDni.Size = new Size(27, 15);
			lblDni.TabIndex = 2;
			lblDni.Text = "DNI";
			// 
			// lblNombreApellido
			// 
			lblNombreApellido.AutoSize = true;
			lblNombreApellido.ForeColor = SystemColors.HighlightText;
			lblNombreApellido.Location = new Point(30, 126);
			lblNombreApellido.Name = "lblNombreApellido";
			lblNombreApellido.Size = new Size(105, 15);
			lblNombreApellido.TabIndex = 4;
			lblNombreApellido.Text = "Apellido y nombre";
			// 
			// lblEdad
			// 
			lblEdad.AutoSize = true;
			lblEdad.ForeColor = SystemColors.HighlightText;
			lblEdad.Location = new Point(30, 160);
			lblEdad.Name = "lblEdad";
			lblEdad.Size = new Size(33, 15);
			lblEdad.TabIndex = 6;
			lblEdad.Text = "Edad";
			// 
			// lblMotivo
			// 
			lblMotivo.AutoSize = true;
			lblMotivo.ForeColor = SystemColors.HighlightText;
			lblMotivo.Location = new Point(30, 194);
			lblMotivo.Name = "lblMotivo";
			lblMotivo.Size = new Size(45, 15);
			lblMotivo.TabIndex = 8;
			lblMotivo.Text = "Motivo";
			// 
			// lblPulso
			// 
			lblPulso.AutoSize = true;
			lblPulso.ForeColor = SystemColors.HighlightText;
			lblPulso.Location = new Point(550, 92);
			lblPulso.Name = "lblPulso";
			lblPulso.Size = new Size(36, 15);
			lblPulso.TabIndex = 15;
			lblPulso.Text = "Pulso";
			// 
			// lblTemperatura
			// 
			lblTemperatura.AutoSize = true;
			lblTemperatura.ForeColor = SystemColors.HighlightText;
			lblTemperatura.Location = new Point(550, 126);
			lblTemperatura.Name = "lblTemperatura";
			lblTemperatura.Size = new Size(74, 15);
			lblTemperatura.TabIndex = 17;
			lblTemperatura.Text = "Temperatura";
			// 
			// lblPresion
			// 
			lblPresion.AutoSize = true;
			lblPresion.ForeColor = SystemColors.HighlightText;
			lblPresion.Location = new Point(550, 160);
			lblPresion.Name = "lblPresion";
			lblPresion.Size = new Size(46, 15);
			lblPresion.TabIndex = 19;
			lblPresion.Text = "Presión";
			// 
			// lblSaturacion
			// 
			lblSaturacion.AutoSize = true;
			lblSaturacion.ForeColor = SystemColors.HighlightText;
			lblSaturacion.Location = new Point(550, 194);
			lblSaturacion.Name = "lblSaturacion";
			lblSaturacion.Size = new Size(63, 15);
			lblSaturacion.TabIndex = 21;
			lblSaturacion.Text = "Saturación";
			// 
			// lblDolor
			// 
			lblDolor.AutoSize = true;
			lblDolor.ForeColor = SystemColors.HighlightText;
			lblDolor.Location = new Point(550, 228);
			lblDolor.Name = "lblDolor";
			lblDolor.Size = new Size(36, 15);
			lblDolor.TabIndex = 23;
			lblDolor.Text = "Dolor";
			// 
			// lblTipoPaciente
			// 
			lblTipoPaciente.AutoSize = true;
			lblTipoPaciente.ForeColor = SystemColors.HighlightText;
			lblTipoPaciente.Location = new Point(30, 228);
			lblTipoPaciente.Name = "lblTipoPaciente";
			lblTipoPaciente.Size = new Size(95, 15);
			lblTipoPaciente.TabIndex = 10;
			lblTipoPaciente.Text = "Tipo de paciente";
			// 
			// lblAdultoResponsable
			// 
			lblAdultoResponsable.AutoSize = true;
			lblAdultoResponsable.ForeColor = SystemColors.HighlightText;
			lblAdultoResponsable.Location = new Point(30, 296);
			lblAdultoResponsable.Name = "lblAdultoResponsable";
			lblAdultoResponsable.Size = new Size(109, 15);
			lblAdultoResponsable.TabIndex = 13;
			lblAdultoResponsable.Text = "Adulto responsable";
			// 
			// lblAyuda
			// 
			lblAyuda.AutoSize = true;
			lblAyuda.ForeColor = SystemColors.HighlightText;
			lblAyuda.Location = new Point(25, 55);
			lblAyuda.Name = "lblAyuda";
			lblAyuda.Size = new Size(564, 15);
			lblAyuda.TabIndex = 1;
			lblAyuda.Text = "Módulo de Admisión: Ingrese los datos filiatorios del paciente para su incorporación a la cola de atención.";
			// 
			// txtDni
			// 
			txtDni.BackColor = SystemColors.Window;
			txtDni.Location = new Point(190, 89);
			txtDni.Name = "txtDni";
			txtDni.Size = new Size(210, 23);
			txtDni.TabIndex = 3;
			// 
			// txtNombreApellido
			// 
			txtNombreApellido.Location = new Point(190, 123);
			txtNombreApellido.Name = "txtNombreApellido";
			txtNombreApellido.Size = new Size(300, 23);
			txtNombreApellido.TabIndex = 5;
			// 
			// txtPresion
			// 
			txtPresion.Location = new Point(700, 157);
			txtPresion.Name = "txtPresion";
			txtPresion.Size = new Size(160, 23);
			txtPresion.TabIndex = 20;
			// 
			// txtAdultoResponsable
			// 
			txtAdultoResponsable.Location = new Point(190, 293);
			txtAdultoResponsable.Name = "txtAdultoResponsable";
			txtAdultoResponsable.Size = new Size(300, 23);
			txtAdultoResponsable.TabIndex = 14;
			// 
			// nudEdad
			// 
			nudEdad.Location = new Point(190, 157);
			nudEdad.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
			nudEdad.Name = "nudEdad";
			nudEdad.Size = new Size(120, 23);
			nudEdad.TabIndex = 7;
			// 
			// nudPulso
			// 
			nudPulso.Location = new Point(700, 89);
			nudPulso.Maximum = new decimal(new int[] { 250, 0, 0, 0 });
			nudPulso.Name = "nudPulso";
			nudPulso.Size = new Size(120, 23);
			nudPulso.TabIndex = 16;
			// 
			// nudTemperatura
			// 
			nudTemperatura.DecimalPlaces = 1;
			nudTemperatura.Location = new Point(700, 123);
			nudTemperatura.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
			nudTemperatura.Name = "nudTemperatura";
			nudTemperatura.Size = new Size(120, 23);
			nudTemperatura.TabIndex = 18;
			// 
			// nudSaturacion
			// 
			nudSaturacion.Location = new Point(700, 191);
			nudSaturacion.Name = "nudSaturacion";
			nudSaturacion.Size = new Size(120, 23);
			nudSaturacion.TabIndex = 22;
			// 
			// nudDolor
			// 
			nudDolor.Location = new Point(700, 225);
			nudDolor.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
			nudDolor.Name = "nudDolor";
			nudDolor.Size = new Size(120, 23);
			nudDolor.TabIndex = 24;
			// 
			// cmbMotivo
			// 
			cmbMotivo.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbMotivo.Location = new Point(190, 191);
			cmbMotivo.Name = "cmbMotivo";
			cmbMotivo.Size = new Size(210, 23);
			cmbMotivo.TabIndex = 9;
			// 
			// cmbTipoPaciente
			// 
			cmbTipoPaciente.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbTipoPaciente.Location = new Point(190, 225);
			cmbTipoPaciente.Name = "cmbTipoPaciente";
			cmbTipoPaciente.Size = new Size(210, 23);
			cmbTipoPaciente.TabIndex = 11;
			cmbTipoPaciente.SelectedIndexChanged += cmbTipoPaciente_SelectedIndexChanged;
			// 
			// chkRequiereCamilla
			// 
			chkRequiereCamilla.AutoSize = true;
			chkRequiereCamilla.BackColor = SystemColors.MenuHighlight;
			chkRequiereCamilla.ForeColor = SystemColors.HighlightText;
			chkRequiereCamilla.Location = new Point(190, 259);
			chkRequiereCamilla.Name = "chkRequiereCamilla";
			chkRequiereCamilla.Size = new Size(113, 19);
			chkRequiereCamilla.TabIndex = 12;
			chkRequiereCamilla.Text = "Requiere camilla";
			chkRequiereCamilla.UseVisualStyleBackColor = false;
			// 
			// btnGuardar
			// 
			btnGuardar.BackColor = SystemColors.Highlight;
			btnGuardar.ForeColor = SystemColors.HighlightText;
			btnGuardar.Location = new Point(550, 300);
			btnGuardar.Name = "btnGuardar";
			btnGuardar.Size = new Size(150, 38);
			btnGuardar.TabIndex = 25;
			btnGuardar.Text = "Guardar";
			btnGuardar.UseVisualStyleBackColor = false;
			btnGuardar.Click += btnGuardar_Click;
			// 
			// btnCancelar
			// 
			btnCancelar.BackColor = SystemColors.HotTrack;
			btnCancelar.ForeColor = SystemColors.HighlightText;
			btnCancelar.Location = new Point(720, 300);
			btnCancelar.Name = "btnCancelar";
			btnCancelar.Size = new Size(150, 38);
			btnCancelar.TabIndex = 26;
			btnCancelar.Text = "Cancelar";
			btnCancelar.UseVisualStyleBackColor = false;
			btnCancelar.Click += btnCancelar_Click;
			// 
			// FrmRegistrarPaciente
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Highlight;
			ClientSize = new Size(910, 370);
			Controls.Add(lblTitulo);
			Controls.Add(lblAyuda);
			Controls.Add(lblDni);
			Controls.Add(txtDni);
			Controls.Add(lblNombreApellido);
			Controls.Add(txtNombreApellido);
			Controls.Add(lblEdad);
			Controls.Add(nudEdad);
			Controls.Add(lblMotivo);
			Controls.Add(cmbMotivo);
			Controls.Add(lblTipoPaciente);
			Controls.Add(cmbTipoPaciente);
			Controls.Add(chkRequiereCamilla);
			Controls.Add(lblAdultoResponsable);
			Controls.Add(txtAdultoResponsable);
			Controls.Add(lblPulso);
			Controls.Add(nudPulso);
			Controls.Add(lblTemperatura);
			Controls.Add(nudTemperatura);
			Controls.Add(lblPresion);
			Controls.Add(txtPresion);
			Controls.Add(lblSaturacion);
			Controls.Add(nudSaturacion);
			Controls.Add(lblDolor);
			Controls.Add(nudDolor);
			Controls.Add(btnGuardar);
			Controls.Add(btnCancelar);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			MaximizeBox = false;
			Name = "FrmRegistrarPaciente";
			StartPosition = FormStartPosition.CenterParent;
			Text = "Registrar paciente";
			((System.ComponentModel.ISupportInitialize)nudEdad).EndInit();
			((System.ComponentModel.ISupportInitialize)nudPulso).EndInit();
			((System.ComponentModel.ISupportInitialize)nudTemperatura).EndInit();
			((System.ComponentModel.ISupportInitialize)nudSaturacion).EndInit();
			((System.ComponentModel.ISupportInitialize)nudDolor).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}
	}
}
