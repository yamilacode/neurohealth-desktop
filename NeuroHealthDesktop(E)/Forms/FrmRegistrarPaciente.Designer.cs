#nullable enable
namespace NeuroHealthDesktop.Forms
{
    partial class FrmRegistrarPaciente
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel panelBanner = null!;
        private TextBox txtDni = null!;
        private TextBox txtNombreApellido = null!;
        private TextBox txtPresion = null!;
        private TextBox txtAdultoResponsable = null!;
        private NumericUpDown nudEdad = null!;
        private NumericUpDown nudPulso = null!;
        private NumericUpDown nudTemperatura = null!;
        private NumericUpDown nudSaturacion = null!;
        private NumericUpDown nudDolor = null!;
        private ComboBox cmbMotivo = null!;
        private ComboBox cmbTipoPaciente = null!;
        private CheckBox chkRequiereCamilla = null!;
        private Button btnGuardar = null!;
        private Button btnCancelar = null!;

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
            SuspendLayout();

            panelBanner = Tema.CrearBannerSuperior(
                "Admisión de Nuevo Paciente",
                "Complete los datos filiatorios y las constantes vitales iniciales para ingreso a guardia",
                null,
                78);

            TableLayoutPanel contenedorCentral = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(18, 14, 18, 14),
                BackColor = Tema.FondoApp
            };
            contenedorCentral.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
            contenedorCentral.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            contenedorCentral.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Tarjeta Izquierda: Datos Filiatorios
            Panel cardFiliatorios = CrearTarjetaSeccion("Datos Filiatorios y Modalidad", Tema.Indigo);
            cardFiliatorios.Margin = new Padding(4, 2, 8, 2);

            txtDni = new TextBox { Name = "txtDni", Location = new Point(185, 62), Size = new Size(255, 26), TabIndex = 1 };
            txtNombreApellido = new TextBox { Name = "txtNombreApellido", Location = new Point(185, 102), Size = new Size(255, 26), TabIndex = 2 };
            nudEdad = new NumericUpDown { Name = "nudEdad", Location = new Point(185, 142), Size = new Size(130, 26), Maximum = 120, TabIndex = 3 };
            cmbMotivo = new ComboBox { Name = "cmbMotivo", DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(185, 182), Size = new Size(255, 26), TabIndex = 4 };
            cmbTipoPaciente = new ComboBox { Name = "cmbTipoPaciente", DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(185, 222), Size = new Size(255, 26), TabIndex = 5 };
            cmbTipoPaciente.SelectedIndexChanged += cmbTipoPaciente_SelectedIndexChanged;

            chkRequiereCamilla = new CheckBox
            {
                Name = "chkRequiereCamilla",
                Text = "Requiere traslado en camilla",
                AutoSize = true,
                Location = new Point(185, 260),
                Font = new Font("Segoe UI Semibold", 9.5F),
                ForeColor = Tema.Indigo,
                TabIndex = 6
            };

            txtAdultoResponsable = new TextBox { Name = "txtAdultoResponsable", Location = new Point(185, 294), Size = new Size(255, 26), TabIndex = 7 };

            AgregarCampo(cardFiliatorios, "DNI del paciente", 65, txtDni);
            AgregarCampo(cardFiliatorios, "Apellido y nombre", 105, txtNombreApellido);
            AgregarCampo(cardFiliatorios, "Edad (años)", 145, nudEdad);
            AgregarCampo(cardFiliatorios, "Motivo de consulta", 185, cmbMotivo);
            AgregarCampo(cardFiliatorios, "Tipo de paciente", 225, cmbTipoPaciente);
            cardFiliatorios.Controls.Add(chkRequiereCamilla);
            AgregarCampo(cardFiliatorios, "Adulto responsable", 297, txtAdultoResponsable);

            // Tarjeta Derecha: Signos Vitales
            Panel cardSignos = CrearTarjetaSeccion("Signos Vitales de Triaje", Tema.Esmeralda);
            cardSignos.Margin = new Padding(8, 2, 4, 2);

            nudPulso = new NumericUpDown { Name = "nudPulso", Location = new Point(185, 62), Size = new Size(155, 26), Maximum = 250, TabIndex = 8 };
            nudTemperatura = new NumericUpDown { Name = "nudTemperatura", DecimalPlaces = 1, Increment = 0.1m, Location = new Point(185, 110), Size = new Size(155, 26), Maximum = 50, TabIndex = 9 };
            txtPresion = new TextBox { Name = "txtPresion", Location = new Point(185, 158), Size = new Size(155, 26), TabIndex = 10 };
            nudSaturacion = new NumericUpDown { Name = "nudSaturacion", Location = new Point(185, 206), Size = new Size(155, 26), Maximum = 100, TabIndex = 11 };
            nudDolor = new NumericUpDown { Name = "nudDolor", Location = new Point(185, 254), Size = new Size(155, 26), Maximum = 10, TabIndex = 12 };

            AgregarCampo(cardSignos, "Pulso (lpm)", 65, nudPulso);
            AgregarCampo(cardSignos, "Temperatura (°C)", 113, nudTemperatura);
            AgregarCampo(cardSignos, "Presión (Máx/Mín)", 161, txtPresion);
            AgregarCampo(cardSignos, "Saturación O₂ (%)", 209, nudSaturacion);
            AgregarCampo(cardSignos, "Escala de dolor (0-10)", 257, nudDolor);

            contenedorCentral.Controls.Add(cardFiliatorios, 0, 0);
            contenedorCentral.Controls.Add(cardSignos, 1, 0);

            // Barra inferior de botones
            Panel panelInferior = new Panel
            {
                Dock = DockStyle.Bottom,
                Size = new Size(926, 68),
                BackColor = Color.White
            };
            panelInferior.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Tema.BordeTarjeta });

            btnGuardar = new Button
            {
                Name = "btnGuardar",
                Text = "Guardar Ingreso",
                Location = new Point(574, 14),
                Size = new Size(176, 40),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                TabIndex = 13
            };
            Tema.ConfigurarBoton(btnGuardar, Tema.Esmeralda, Tema.EsmeraldaHover);
            btnGuardar.Click += btnGuardar_Click;

            btnCancelar = new Button
            {
                Name = "btnCancelar",
                Text = "Cancelar",
                Location = new Point(762, 14),
                Size = new Size(140, 40),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                TabIndex = 14
            };
            Tema.ConfigurarBoton(btnCancelar, Tema.EsperaFondo, ColorTranslator.FromHtml("#C7D2FE"), Tema.Indigo, ColorTranslator.FromHtml("#A5B4FC"));
            btnCancelar.Click += btnCancelar_Click;

            panelInferior.Controls.Add(btnGuardar);
            panelInferior.Controls.Add(btnCancelar);

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(926, 500);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Name = "FrmRegistrarPaciente";
            Text = "NeuroHealth Desktop — Admisión de Paciente";

            Controls.Add(contenedorCentral);
            Controls.Add(panelInferior);
            Controls.Add(panelBanner);

            ResumeLayout(false);
        }

        private static Panel CrearTarjetaSeccion(string titulo, Color acento)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };
            card.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 5, BackColor = acento });
            card.Controls.Add(new Label
            {
                Text = titulo,
                AutoSize = true,
                Location = new Point(20, 18),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = acento
            });
            return card;
        }

        private static void AgregarCampo(Panel tarjeta, string etiqueta, int topLabel, Control input)
        {
            tarjeta.Controls.Add(new Label
            {
                Text = etiqueta,
                AutoSize = true,
                Location = new Point(20, topLabel),
                Font = new Font("Segoe UI Semibold", 9.2F),
                ForeColor = Tema.TextoSecundario
            });
            input.Font = new Font("Segoe UI", 9.5F);
            tarjeta.Controls.Add(input);
        }
    }
}
