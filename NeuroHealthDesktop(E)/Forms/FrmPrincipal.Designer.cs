#nullable enable
namespace NeuroHealthDesktop.Forms
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel panelBanner = null!;
        private TableLayoutPanel panelKpis = null!;
        private Label lblKpiEsperaValor = null!;
        private Label lblKpiRojosValor = null!;
        private Label lblKpiAmarillosValor = null!;
        private Label lblKpiVerdesValor = null!;

        private TableLayoutPanel panelGrillas = null!;
        private Label lblColaEspera = null!;
        private Label lblPacientesAdmitidos = null!;
        private Label lblBadgeEspera = null!;
        private Label lblBadgeAdmitidos = null!;

        private DataGridView dgvColaEspera = null!;
        private DataGridView dgvPacientesAdmitidos = null!;

        private Panel panelInferior = null!;
        private Button btnNuevoPaciente = null!;
        private Button btnEvaluarPaciente = null!;
        private Button btnObservaciones = null!;
        private Button btnEstadisticas = null!;
        private Button btnActualizar = null!;
        private Button btnSalir = null!;

        private ProgressBar progressBarEvaluacion = null!;
        private Label lblEstado = null!;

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

            // 1. Banner superior con degradado de marca
            panelBanner = Tema.CrearBannerSuperior(
                "NeuroHealth Desktop",
                "Suite de Gestión de Guardia Médica, Admisión y Triaje Automatizado",
                "Iniciando...",
                86);

            // 2. Fila de 4 tarjetas KPI (responsive 25% cada una)
            panelKpis = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 104,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(16, 12, 16, 6),
                BackColor = Tema.FondoApp
            };
            for (int i = 0; i < 4; i++)
            {
                panelKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            }
            panelKpis.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            panelKpis.Controls.Add(CrearTarjetaKpi("EN COLA DE ESPERA", "Pendientes de evaluación", Tema.Indigo, Tema.EsperaFondo, out lblKpiEsperaValor), 0, 0);
            panelKpis.Controls.Add(CrearTarjetaKpi("URGENCIA ROJA", "Atención crítica inmediata", Tema.Rojo, Tema.RojoFondo, out lblKpiRojosValor), 1, 0);
            panelKpis.Controls.Add(CrearTarjetaKpi("URGENCIA AMARILLA", "Riesgo clínico moderado", Tema.Amarillo, Tema.AmarilloFondo, out lblKpiAmarillosValor), 2, 0);
            panelKpis.Controls.Add(CrearTarjetaKpi("PACIENTES ESTABLES", "Nivel verde en guardia", Tema.Verde, Tema.VerdeFondo, out lblKpiVerdesValor), 3, 0);

            // 3. Contenedor central elástico 50% / 50% para las dos grillas (se estira al maximizar)
            panelGrillas = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(16, 6, 16, 12),
                BackColor = Tema.FondoApp
            };
            panelGrillas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panelGrillas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panelGrillas.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            dgvColaEspera = new DataGridView { Name = "dgvColaEspera", Dock = DockStyle.Fill };
            dgvColaEspera.CellDoubleClick += grillaPacienteDobleClick;
            dgvColaEspera.CellFormatting += dgvPacientesAdmitidos_CellFormatting;

            dgvPacientesAdmitidos = new DataGridView { Name = "dgvPacientesAdmitidos", Dock = DockStyle.Fill };
            dgvPacientesAdmitidos.CellDoubleClick += grillaPacienteDobleClick;
            dgvPacientesAdmitidos.CellFormatting += dgvPacientesAdmitidos_CellFormatting;

            Panel cardEspera = CrearTarjetaGrilla(
                "Pacientes en Espera (Recepción FIFO)",
                Tema.Indigo,
                Tema.EsperaFondo,
                dgvColaEspera,
                out lblColaEspera,
                out lblBadgeEspera);
            cardEspera.Margin = new Padding(6, 4, 8, 4);

            Panel cardAdmitidos = CrearTarjetaGrilla(
                "Guardia Activa (Pacientes Evaluados)",
                Tema.Esmeralda,
                Tema.VerdeFondo,
                dgvPacientesAdmitidos,
                out lblPacientesAdmitidos,
                out lblBadgeAdmitidos);
            cardAdmitidos.Margin = new Padding(8, 4, 6, 4);

            panelGrillas.Controls.Add(cardEspera, 0, 0);
            panelGrillas.Controls.Add(cardAdmitidos, 1, 0);

            // 4. Barra inferior de acciones y estado
            panelInferior = new Panel
            {
                Dock = DockStyle.Bottom,
                Size = new Size(1240, 96),
                BackColor = Color.White,
                Padding = new Padding(22, 12, 22, 10)
            };
            panelInferior.Controls.Add(new Panel
            {
                Dock = DockStyle.Top,
                Height = 1,
                BackColor = Tema.BordeTarjeta
            });

            btnNuevoPaciente = new Button
            {
                Name = "btnNuevoPaciente",
                Text = "+  Nuevo Paciente",
                Location = new Point(22, 16),
                Size = new Size(168, 42),
                TabIndex = 1
            };
            Tema.ConfigurarBoton(btnNuevoPaciente, Tema.Indigo, Tema.IndigoHover);
            btnNuevoPaciente.Click += btnNuevoPaciente_Click;

            btnEvaluarPaciente = new Button
            {
                Name = "btnEvaluarPaciente",
                Text = "Evaluar Triaje",
                Location = new Point(202, 16),
                Size = new Size(160, 42),
                TabIndex = 2
            };
            Tema.ConfigurarBoton(btnEvaluarPaciente, Tema.Esmeralda, Tema.EsmeraldaHover);
            btnEvaluarPaciente.Click += btnEvaluarPaciente_Click;

            btnObservaciones = new Button
            {
                Name = "btnObservaciones",
                Text = "Observaciones",
                Location = new Point(374, 16),
                Size = new Size(156, 42),
                TabIndex = 3
            };
            Tema.ConfigurarBoton(btnObservaciones, Tema.Cian, Tema.CianHover);
            btnObservaciones.Click += btnObservaciones_Click;

            btnEstadisticas = new Button
            {
                Name = "btnEstadisticas",
                Text = "Estadísticas",
                Location = new Point(542, 16),
                Size = new Size(152, 42),
                TabIndex = 4
            };
            Tema.ConfigurarBoton(btnEstadisticas, Tema.Violeta, Tema.VioletaHover);
            btnEstadisticas.Click += btnEstadisticas_Click;

            btnActualizar = new Button
            {
                Name = "btnActualizar",
                Text = "Actualizar",
                Location = new Point(706, 16),
                Size = new Size(134, 42),
                TabIndex = 5
            };
            Tema.ConfigurarBoton(btnActualizar, Tema.EsperaFondo, ColorTranslator.FromHtml("#C7D2FE"), Tema.Indigo, ColorTranslator.FromHtml("#A5B4FC"));
            btnActualizar.Click += btnActualizar_Click;

            btnSalir = new Button
            {
                Name = "btnSalir",
                Text = "Salir",
                Location = new Point(1086, 16),
                Size = new Size(130, 42),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                TabIndex = 6
            };
            Tema.ConfigurarBoton(btnSalir, Tema.RojoFondo, ColorTranslator.FromHtml("#FECDD3"), Tema.Rojo, ColorTranslator.FromHtml("#FDA4AF"));
            btnSalir.Click += btnSalir_Click;

            lblEstado = new Label
            {
                Name = "lblEstado",
                AutoSize = true,
                Location = new Point(24, 68),
                ForeColor = Tema.TextoSecundario,
                Font = new Font("Segoe UI", 9F),
                Text = "Iniciando sistema..."
            };

            progressBarEvaluacion = new ProgressBar
            {
                Name = "progressBarEvaluacion",
                Location = new Point(450, 68),
                Size = new Size(766, 16),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Visible = false
            };

            panelInferior.Controls.Add(btnNuevoPaciente);
            panelInferior.Controls.Add(btnEvaluarPaciente);
            panelInferior.Controls.Add(btnObservaciones);
            panelInferior.Controls.Add(btnEstadisticas);
            panelInferior.Controls.Add(btnActualizar);
            panelInferior.Controls.Add(btnSalir);
            panelInferior.Controls.Add(lblEstado);
            panelInferior.Controls.Add(progressBarEvaluacion);

            // Configuración de la ventana principal: MAXIMIZABLE y REDIMENSIONABLE
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1240, 690);
            MinimumSize = new Size(1060, 600);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;
            StartPosition = FormStartPosition.CenterScreen;
            Name = "FrmPrincipal";
            Text = "NeuroHealth Desktop";

            // Orden de Dock en WinForms: Fill se agrega primero, luego Bottom y Top
            Controls.Add(panelGrillas);
            Controls.Add(panelInferior);
            Controls.Add(panelKpis);
            Controls.Add(panelBanner);

            ResumeLayout(false);
            PerformLayout();
        }

        private static Panel CrearTarjetaKpi(string titulo, string subtitulo, Color acento, Color fondoSuave, out Label lblValor)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                Size = new Size(280, 80),
                Margin = new Padding(6, 2, 6, 2),
                BackColor = Color.White,
                Padding = new Padding(14, 10, 14, 10)
            };

            Panel barraTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 5,
                BackColor = acento
            };

            Label lblTit = new Label
            {
                Text = titulo,
                AutoSize = true,
                Location = new Point(14, 14),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = acento
            };

            Label lblSub = new Label
            {
                Text = subtitulo,
                AutoSize = true,
                Location = new Point(14, 52),
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Tema.TextoSecundario
            };

            lblValor = new Label
            {
                Text = "0",
                AutoSize = false,
                Size = new Size(76, 46),
                Location = new Point(card.Width - 90, 16),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = fondoSuave,
                ForeColor = acento,
                Font = new Font("Segoe UI", 17F, FontStyle.Bold)
            };

            card.Controls.Add(lblValor);
            card.Controls.Add(lblTit);
            card.Controls.Add(lblSub);
            card.Controls.Add(barraTop);
            return card;
        }

        private static Panel CrearTarjetaGrilla(
            string titulo,
            Color acento,
            Color fondoBadge,
            DataGridView grilla,
            out Label lblTituloSeccion,
            out Label lblBadgeCantidad)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(1, 0, 1, 1)
            };

            Panel barraTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 5,
                BackColor = acento
            };

            Panel headerCard = new Panel
            {
                Dock = DockStyle.Top,
                Size = new Size(560, 46),
                BackColor = Color.White
            };

            lblTituloSeccion = new Label
            {
                Text = titulo,
                AutoSize = true,
                Location = new Point(14, 12),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Tema.TextoPrincipal
            };

            lblBadgeCantidad = new Label
            {
                Text = "0 registros",
                AutoSize = false,
                Size = new Size(110, 26),
                Location = new Point(headerCard.Width - 126, 10),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = fondoBadge,
                ForeColor = acento,
                Font = new Font("Segoe UI Semibold", 8.5F)
            };

            headerCard.Controls.Add(lblTituloSeccion);
            headerCard.Controls.Add(lblBadgeCantidad);

            Panel contenedorTabla = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 0, 10, 10),
                BackColor = Color.White
            };
            contenedorTabla.Controls.Add(grilla);

            card.Controls.Add(contenedorTabla);
            card.Controls.Add(headerCard);
            card.Controls.Add(barraTop);
            return card;
        }
    }
}
