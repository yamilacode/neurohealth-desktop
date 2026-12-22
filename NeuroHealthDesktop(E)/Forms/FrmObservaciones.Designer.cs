#nullable enable
namespace NeuroHealthDesktop.Forms
{
    partial class FrmObservaciones
    {
        private System.ComponentModel.IContainer? components = null;
        private Panel panelBanner = null!;
        private TextBox txtDni = null!;
        private TextBox txtObservacion = null!;
        private Button btnBuscar = null!;
        private Button btnAgregar = null!;
        private Button btnCerrar = null!;
        private ListBox lstObservaciones = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            SuspendLayout();

            panelBanner = Tema.CrearBannerSuperior(
                "Evolución y Observaciones Médicas",
                "Busque un paciente evaluado por DNI para consultar o registrar nuevas notas clínicas (orden LIFO)",
                null,
                78);

            // Panel superior de búsqueda y carga de nueva observación
            Panel contenedorTop = new Panel
            {
                Dock = DockStyle.Top,
                Size = new Size(980, 200),
                Padding = new Padding(20, 14, 20, 8),
                BackColor = Tema.FondoApp
            };

            Panel cardCarga = new Panel
            {
                Dock = DockStyle.Fill,
                Size = new Size(940, 178),
                BackColor = Color.White
            };
            cardCarga.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 5, BackColor = Tema.Cian });

            Label lblDni = new Label
            {
                Text = "DNI del paciente",
                AutoSize = true,
                Location = new Point(20, 22),
                Font = new Font("Segoe UI Semibold", 9.5F),
                ForeColor = Tema.TextoPrincipal
            };

            txtDni = new TextBox
            {
                Name = "txtDni",
                Location = new Point(155, 19),
                Size = new Size(210, 26),
                Font = new Font("Segoe UI", 10F),
                TabIndex = 1
            };

            btnBuscar = new Button
            {
                Name = "btnBuscar",
                Text = "Buscar Historial",
                Location = new Point(380, 15),
                Size = new Size(160, 34),
                TabIndex = 2
            };
            Tema.ConfigurarBoton(btnBuscar, Tema.Cian, Tema.CianHover);
            btnBuscar.Click += btnBuscar_Click;

            Label lblObservacion = new Label
            {
                Text = "Nueva nota clínica",
                AutoSize = true,
                Location = new Point(20, 68),
                Font = new Font("Segoe UI Semibold", 9.5F),
                ForeColor = Tema.TextoPrincipal
            };

            txtObservacion = new TextBox
            {
                Name = "txtObservacion",
                Multiline = true,
                Location = new Point(155, 64),
                Size = new Size(585, 96),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5F),
                TabIndex = 3
            };

            btnAgregar = new Button
            {
                Name = "btnAgregar",
                Text = "+  Agregar Nota",
                Location = new Point(756, 64),
                Size = new Size(164, 42),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                TabIndex = 4
            };
            Tema.ConfigurarBoton(btnAgregar, Tema.Indigo, Tema.IndigoHover);
            btnAgregar.Click += btnAgregar_Click;

            cardCarga.Controls.Add(lblDni);
            cardCarga.Controls.Add(txtDni);
            cardCarga.Controls.Add(btnBuscar);
            cardCarga.Controls.Add(lblObservacion);
            cardCarga.Controls.Add(txtObservacion);
            cardCarga.Controls.Add(btnAgregar);
            contenedorTop.Controls.Add(cardCarga);

            // Panel central elástico para el listado de observaciones (crece al maximizar)
            Panel contenedorLista = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 6, 20, 14),
                BackColor = Tema.FondoApp
            };

            Panel cardLista = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            Panel barraTopLista = new Panel { Dock = DockStyle.Top, Height = 5, BackColor = Tema.Indigo };
            Panel headerLista = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Color.White };
            headerLista.Controls.Add(new Label
            {
                Text = "Historial de Observaciones Registradas (Más recientes arriba)",
                AutoSize = true,
                Location = new Point(16, 10),
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Tema.Indigo
            });

            Panel cuerpoLista = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 4, 16, 16),
                BackColor = Color.White
            };

            lstObservaciones = new ListBox
            {
                Name = "lstObservaciones",
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Tema.FilaAlterna,
                ForeColor = Tema.TextoPrincipal,
                Font = new Font("Segoe UI", 10F),
                ItemHeight = 22,
                TabIndex = 5
            };
            cuerpoLista.Controls.Add(lstObservaciones);

            cardLista.Controls.Add(cuerpoLista);
            cardLista.Controls.Add(headerLista);
            cardLista.Controls.Add(barraTopLista);
            contenedorLista.Controls.Add(cardLista);

            // Barra inferior
            Panel panelInferior = new Panel
            {
                Dock = DockStyle.Bottom,
                Size = new Size(980, 64),
                BackColor = Color.White
            };
            panelInferior.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Tema.BordeTarjeta });

            btnCerrar = new Button
            {
                Name = "btnCerrar",
                Text = "Cerrar",
                Location = new Point(820, 12),
                Size = new Size(140, 38),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                TabIndex = 6
            };
            Tema.ConfigurarBoton(btnCerrar, Tema.EsperaFondo, ColorTranslator.FromHtml("#C7D2FE"), Tema.Indigo, ColorTranslator.FromHtml("#A5B4FC"));
            btnCerrar.Click += btnCerrar_Click;
            panelInferior.Controls.Add(btnCerrar);

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(980, 620);
            MinimumSize = new Size(820, 520);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;
            StartPosition = FormStartPosition.CenterParent;
            Name = "FrmObservaciones";
            Text = "NeuroHealth Desktop — Observaciones Médicas";

            Controls.Add(contenedorLista);
            Controls.Add(panelInferior);
            Controls.Add(contenedorTop);
            Controls.Add(panelBanner);

            ResumeLayout(false);
        }
    }
}
