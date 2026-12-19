namespace NeuroHealthDesktop.Forms
{
    partial class FrmEstadisticas
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblEnEspera;
        private System.Windows.Forms.Label lblAdmitidos;
        private System.Windows.Forms.Label lblVerdes;
        private System.Windows.Forms.Label lblAmarillos;
        private System.Windows.Forms.Label lblRojos;
        private System.Windows.Forms.Label lblEdadPromedio;
        private System.Windows.Forms.Label lblPorcentajeCriticos;
        private System.Windows.Forms.Label lblEnEsperaValor;
        private System.Windows.Forms.Label lblAdmitidosValor;
        private System.Windows.Forms.Label lblVerdesValor;
        private System.Windows.Forms.Label lblAmarillosValor;
        private System.Windows.Forms.Label lblRojosValor;
        private System.Windows.Forms.Label lblEdadPromedioValor;
        private System.Windows.Forms.Label lblPorcentajeCriticosValor;
        private System.Windows.Forms.Label lblAyuda;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnCerrar;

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
            lblAyuda = new Label();
            lblEnEspera = new Label();
            lblEnEsperaValor = new Label();
            lblAdmitidos = new Label();
            lblAdmitidosValor = new Label();
            lblVerdes = new Label();
            lblVerdesValor = new Label();
            lblAmarillos = new Label();
            lblAmarillosValor = new Label();
            lblRojos = new Label();
            lblRojosValor = new Label();
            lblEdadPromedio = new Label();
            lblEdadPromedioValor = new Label();
            lblPorcentajeCriticos = new Label();
            lblPorcentajeCriticosValor = new Label();
            btnActualizar = new Button();
            btnCerrar = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = SystemColors.HighlightText;
            lblTitulo.Location = new Point(31, 30);
            lblTitulo.Margin = new Padding(4, 0, 4, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(190, 45);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Estadísticas";
            // 
            // lblAyuda
            // 
            lblAyuda.AutoSize = true;
            lblAyuda.ForeColor = SystemColors.HighlightText;
            lblAyuda.Location = new Point(50, 86);
            lblAyuda.Margin = new Padding(4, 0, 4, 0);
            lblAyuda.Name = "lblAyuda";
            lblAyuda.Size = new Size(457, 25);
            lblAyuda.TabIndex = 1;
            lblAyuda.Text = "Métricas e Indicadores de Gestión - Resumen estadístico";
            // 
            // lblEnEspera
            // 
            lblEnEspera.AutoSize = true;
            lblEnEspera.BackColor = SystemColors.Highlight;
            lblEnEspera.ForeColor = SystemColors.ButtonHighlight;
            lblEnEspera.Location = new Point(50, 167);
            lblEnEspera.Margin = new Padding(4, 0, 4, 0);
            lblEnEspera.Name = "lblEnEspera";
            lblEnEspera.Size = new Size(165, 25);
            lblEnEspera.TabIndex = 2;
            lblEnEspera.Text = "Pacientes en espera";
            // 
            // lblEnEsperaValor
            // 
            lblEnEsperaValor.AutoSize = true;
            lblEnEsperaValor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEnEsperaValor.ForeColor = SystemColors.ButtonFace;
            lblEnEsperaValor.Location = new Point(429, 167);
            lblEnEsperaValor.Margin = new Padding(4, 0, 4, 0);
            lblEnEsperaValor.Name = "lblEnEsperaValor";
            lblEnEsperaValor.Size = new Size(22, 25);
            lblEnEsperaValor.TabIndex = 3;
            lblEnEsperaValor.Text = "0";
            // 
            // lblAdmitidos
            // 
            lblAdmitidos.AutoSize = true;
            lblAdmitidos.BackColor = SystemColors.Highlight;
            lblAdmitidos.ForeColor = SystemColors.ButtonHighlight;
            lblAdmitidos.Location = new Point(50, 223);
            lblAdmitidos.Margin = new Padding(4, 0, 4, 0);
            lblAdmitidos.Name = "lblAdmitidos";
            lblAdmitidos.Size = new Size(169, 25);
            lblAdmitidos.TabIndex = 4;
            lblAdmitidos.Text = "Pacientes admitidos";
            // 
            // lblAdmitidosValor
            // 
            lblAdmitidosValor.AutoSize = true;
            lblAdmitidosValor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAdmitidosValor.ForeColor = SystemColors.ButtonFace;
            lblAdmitidosValor.Location = new Point(429, 223);
            lblAdmitidosValor.Margin = new Padding(4, 0, 4, 0);
            lblAdmitidosValor.Name = "lblAdmitidosValor";
            lblAdmitidosValor.Size = new Size(22, 25);
            lblAdmitidosValor.TabIndex = 5;
            lblAdmitidosValor.Text = "0";
            // 
            // lblVerdes
            // 
            lblVerdes.AutoSize = true;
            lblVerdes.BackColor = SystemColors.Highlight;
            lblVerdes.ForeColor = SystemColors.ButtonHighlight;
            lblVerdes.Location = new Point(50, 280);
            lblVerdes.Margin = new Padding(4, 0, 4, 0);
            lblVerdes.Name = "lblVerdes";
            lblVerdes.Size = new Size(141, 25);
            lblVerdes.TabIndex = 6;
            lblVerdes.Text = "Pacientes verdes";
            // 
            // lblVerdesValor
            // 
            lblVerdesValor.AutoSize = true;
            lblVerdesValor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblVerdesValor.ForeColor = SystemColors.ButtonFace;
            lblVerdesValor.Location = new Point(429, 280);
            lblVerdesValor.Margin = new Padding(4, 0, 4, 0);
            lblVerdesValor.Name = "lblVerdesValor";
            lblVerdesValor.Size = new Size(22, 25);
            lblVerdesValor.TabIndex = 7;
            lblVerdesValor.Text = "0";
            // 
            // lblAmarillos
            // 
            lblAmarillos.AutoSize = true;
            lblAmarillos.BackColor = SystemColors.Highlight;
            lblAmarillos.ForeColor = SystemColors.ButtonHighlight;
            lblAmarillos.Location = new Point(50, 337);
            lblAmarillos.Margin = new Padding(4, 0, 4, 0);
            lblAmarillos.Name = "lblAmarillos";
            lblAmarillos.Size = new Size(160, 25);
            lblAmarillos.TabIndex = 8;
            lblAmarillos.Text = "Pacientes amarillos";
            // 
            // lblAmarillosValor
            // 
            lblAmarillosValor.AutoSize = true;
            lblAmarillosValor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAmarillosValor.ForeColor = SystemColors.ButtonFace;
            lblAmarillosValor.Location = new Point(429, 337);
            lblAmarillosValor.Margin = new Padding(4, 0, 4, 0);
            lblAmarillosValor.Name = "lblAmarillosValor";
            lblAmarillosValor.Size = new Size(22, 25);
            lblAmarillosValor.TabIndex = 9;
            lblAmarillosValor.Text = "0";
            // 
            // lblRojos
            // 
            lblRojos.AutoSize = true;
            lblRojos.BackColor = SystemColors.Highlight;
            lblRojos.ForeColor = SystemColors.ButtonHighlight;
            lblRojos.Location = new Point(50, 393);
            lblRojos.Margin = new Padding(4, 0, 4, 0);
            lblRojos.Name = "lblRojos";
            lblRojos.Size = new Size(129, 25);
            lblRojos.TabIndex = 10;
            lblRojos.Text = "Pacientes rojos";
            // 
            // lblRojosValor
            // 
            lblRojosValor.AutoSize = true;
            lblRojosValor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRojosValor.ForeColor = SystemColors.ButtonFace;
            lblRojosValor.Location = new Point(429, 393);
            lblRojosValor.Margin = new Padding(4, 0, 4, 0);
            lblRojosValor.Name = "lblRojosValor";
            lblRojosValor.Size = new Size(22, 25);
            lblRojosValor.TabIndex = 11;
            lblRojosValor.Text = "0";
            // 
            // lblEdadPromedio
            // 
            lblEdadPromedio.AutoSize = true;
            lblEdadPromedio.BackColor = SystemColors.Highlight;
            lblEdadPromedio.ForeColor = SystemColors.ButtonHighlight;
            lblEdadPromedio.Location = new Point(50, 450);
            lblEdadPromedio.Margin = new Padding(4, 0, 4, 0);
            lblEdadPromedio.Name = "lblEdadPromedio";
            lblEdadPromedio.Size = new Size(136, 25);
            lblEdadPromedio.TabIndex = 12;
            lblEdadPromedio.Text = "Edad promedio";
            // 
            // lblEdadPromedioValor
            // 
            lblEdadPromedioValor.AutoSize = true;
            lblEdadPromedioValor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEdadPromedioValor.ForeColor = SystemColors.ButtonFace;
            lblEdadPromedioValor.Location = new Point(429, 450);
            lblEdadPromedioValor.Margin = new Padding(4, 0, 4, 0);
            lblEdadPromedioValor.Name = "lblEdadPromedioValor";
            lblEdadPromedioValor.Size = new Size(22, 25);
            lblEdadPromedioValor.TabIndex = 13;
            lblEdadPromedioValor.Text = "0";
            // 
            // lblPorcentajeCriticos
            // 
            lblPorcentajeCriticos.AutoSize = true;
            lblPorcentajeCriticos.BackColor = SystemColors.Highlight;
            lblPorcentajeCriticos.ForeColor = SystemColors.ButtonHighlight;
            lblPorcentajeCriticos.Location = new Point(50, 507);
            lblPorcentajeCriticos.Margin = new Padding(4, 0, 4, 0);
            lblPorcentajeCriticos.Name = "lblPorcentajeCriticos";
            lblPorcentajeCriticos.Size = new Size(153, 25);
            lblPorcentajeCriticos.TabIndex = 14;
            lblPorcentajeCriticos.Text = "Porcentaje críticos";
            // 
            // lblPorcentajeCriticosValor
            // 
            lblPorcentajeCriticosValor.AutoSize = true;
            lblPorcentajeCriticosValor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPorcentajeCriticosValor.ForeColor = SystemColors.ButtonFace;
            lblPorcentajeCriticosValor.Location = new Point(429, 507);
            lblPorcentajeCriticosValor.Margin = new Padding(4, 0, 4, 0);
            lblPorcentajeCriticosValor.Name = "lblPorcentajeCriticosValor";
            lblPorcentajeCriticosValor.Size = new Size(22, 25);
            lblPorcentajeCriticosValor.TabIndex = 15;
            lblPorcentajeCriticosValor.Text = "0";
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = SystemColors.MenuHighlight;
            btnActualizar.ForeColor = SystemColors.ButtonHighlight;
            btnActualizar.Location = new Point(50, 608);
            btnActualizar.Margin = new Padding(4, 5, 4, 5);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(229, 63);
            btnActualizar.TabIndex = 16;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = SystemColors.MenuHighlight;
            btnCerrar.ForeColor = SystemColors.ButtonHighlight;
            btnCerrar.Location = new Point(307, 608);
            btnCerrar.Margin = new Padding(4, 5, 4, 5);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(229, 63);
            btnCerrar.TabIndex = 17;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // FrmEstadisticas
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.HotTrack;
            ClientSize = new Size(671, 725);
            Controls.Add(lblTitulo);
            Controls.Add(lblAyuda);
            Controls.Add(lblEnEspera);
            Controls.Add(lblEnEsperaValor);
            Controls.Add(lblAdmitidos);
            Controls.Add(lblAdmitidosValor);
            Controls.Add(lblVerdes);
            Controls.Add(lblVerdesValor);
            Controls.Add(lblAmarillos);
            Controls.Add(lblAmarillosValor);
            Controls.Add(lblRojos);
            Controls.Add(lblRojosValor);
            Controls.Add(lblEdadPromedio);
            Controls.Add(lblEdadPromedioValor);
            Controls.Add(lblPorcentajeCriticos);
            Controls.Add(lblPorcentajeCriticosValor);
            Controls.Add(btnActualizar);
            Controls.Add(btnCerrar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            Name = "FrmEstadisticas";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Estadísticas";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
