namespace NeuroHealthDesktop.Forms
{
    partial class FrmObservaciones
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private Label lblDni;
        private Label lblObservacion;
        private Label lblListado;
        private Label lblAyuda;
        private TextBox txtDni;
        private TextBox txtObservacion;
        private Button btnBuscar;
        private Button btnAgregar;
        private Button btnCerrar;
        private ListBox lstObservaciones;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblDni = new Label();
            lblObservacion = new Label();
            lblListado = new Label();
            lblAyuda = new Label();
            txtDni = new TextBox();
            txtObservacion = new TextBox();
            btnBuscar = new Button();
            btnAgregar = new Button();
            btnCerrar = new Button();
            lstObservaciones = new ListBox();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = SystemColors.HighlightText;
            lblTitulo.Location = new Point(29, 30);
            lblTitulo.Margin = new Padding(4, 0, 4, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(246, 45);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Observaciones ";
            // 
            // lblDni
            // 
            lblDni.AutoSize = true;
            lblDni.ForeColor = SystemColors.HighlightText;
            lblDni.Location = new Point(34, 157);
            lblDni.Margin = new Padding(4, 0, 4, 0);
            lblDni.Name = "lblDni";
            lblDni.Size = new Size(143, 25);
            lblDni.TabIndex = 2;
            lblDni.Text = "DNI del paciente";
            // 
            // lblObservacion
            // 
            lblObservacion.AutoSize = true;
            lblObservacion.ForeColor = SystemColors.HighlightText;
            lblObservacion.Location = new Point(34, 230);
            lblObservacion.Margin = new Padding(4, 0, 4, 0);
            lblObservacion.Name = "lblObservacion";
            lblObservacion.Size = new Size(111, 25);
            lblObservacion.TabIndex = 5;
            lblObservacion.Text = "Observación";
            // 
            // lblListado
            // 
            lblListado.AutoSize = true;
            lblListado.ForeColor = SystemColors.HighlightText;
            lblListado.Location = new Point(34, 433);
            lblListado.Margin = new Padding(4, 0, 4, 0);
            lblListado.Name = "lblListado";
            lblListado.Size = new Size(212, 25);
            lblListado.TabIndex = 8;
            lblListado.Text = "Listado de observaciones";
            // 
            // lblAyuda
            // 
            lblAyuda.AutoSize = true;
            lblAyuda.ForeColor = SystemColors.HighlightText;
            lblAyuda.Location = new Point(34, 92);
            lblAyuda.Margin = new Padding(4, 0, 4, 0);
            lblAyuda.Name = "lblAyuda";
            lblAyuda.Size = new Size(896, 25);
            lblAyuda.TabIndex = 1;
            lblAyuda.Text = "Registro de Observaciones Médicas - Busque un paciente por DNI para registrar o consultar su evolución clínica.";
            // 
            // txtDni
            // 
            txtDni.Location = new Point(214, 150);
            txtDni.Margin = new Padding(4, 5, 4, 5);
            txtDni.Name = "txtDni";
            txtDni.Size = new Size(255, 31);
            txtDni.TabIndex = 3;
            // 
            // txtObservacion
            // 
            txtObservacion.Location = new Point(214, 225);
            txtObservacion.Margin = new Padding(4, 5, 4, 5);
            txtObservacion.Multiline = true;
            txtObservacion.Name = "txtObservacion";
            txtObservacion.Size = new Size(741, 156);
            txtObservacion.TabIndex = 6;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = SystemColors.HotTrack;
            btnBuscar.ForeColor = SystemColors.ButtonHighlight;
            btnBuscar.Location = new Point(498, 140);
            btnBuscar.Margin = new Padding(4, 5, 4, 5);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(214, 50);
            btnBuscar.TabIndex = 4;
            btnBuscar.Text = " Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = SystemColors.HotTrack;
            btnAgregar.ForeColor = SystemColors.ButtonHighlight;
            btnAgregar.Location = new Point(986, 225);
            btnAgregar.Margin = new Padding(4, 5, 4, 5);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(214, 63);
            btnAgregar.TabIndex = 7;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = SystemColors.HotTrack;
            btnCerrar.ForeColor = SystemColors.HighlightText;
            btnCerrar.Location = new Point(986, 767);
            btnCerrar.Margin = new Padding(4, 5, 4, 5);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(214, 58);
            btnCerrar.TabIndex = 10;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // lstObservaciones
            // 
            lstObservaciones.Location = new Point(34, 475);
            lstObservaciones.Margin = new Padding(4, 5, 4, 5);
            lstObservaciones.Name = "lstObservaciones";
            lstObservaciones.Size = new Size(1164, 254);
            lstObservaciones.TabIndex = 9;
            // 
            // FrmObservaciones
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuHighlight;
            ClientSize = new Size(1243, 858);
            Controls.Add(lblTitulo);
            Controls.Add(lblAyuda);
            Controls.Add(lblDni);
            Controls.Add(txtDni);
            Controls.Add(btnBuscar);
            Controls.Add(lblObservacion);
            Controls.Add(txtObservacion);
            Controls.Add(btnAgregar);
            Controls.Add(lblListado);
            Controls.Add(lstObservaciones);
            Controls.Add(btnCerrar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            Name = "FrmObservaciones";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Observaciones";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
