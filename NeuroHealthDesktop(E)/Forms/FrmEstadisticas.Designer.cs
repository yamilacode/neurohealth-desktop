#nullable enable
namespace NeuroHealthDesktop.Forms
{
    partial class FrmEstadisticas
    {
        private System.ComponentModel.IContainer? components = null;
        private Panel panelBanner = null!;
        private Label lblEnEsperaValor = null!;
        private Label lblAdmitidosValor = null!;
        private Label lblVerdesValor = null!;
        private Label lblAmarillosValor = null!;
        private Label lblRojosValor = null!;
        private Label lblEdadPromedioValor = null!;
        private Label lblPorcentajeCriticosValor = null!;
        private Button btnActualizar = null!;
        private Button btnCerrar = null!;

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
                "Tablero de Indicadores Clínicos",
                "Métricas operativas de atención, distribución de triaje y tasa de criticidad en tiempo real",
                null,
                78);

            TableLayoutPanel grillaTarjetas = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 4,
                Padding = new Padding(18, 14, 18, 14),
                BackColor = Tema.FondoApp
            };
            grillaTarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            grillaTarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            for (int r = 0; r < 4; r++)
            {
                grillaTarjetas.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            }

            grillaTarjetas.Controls.Add(CrearTarjetaMetrica("PACIENTES EN ESPERA", "En cola pendientes de triaje", Tema.Indigo, Tema.EsperaFondo, out lblEnEsperaValor), 0, 0);
            grillaTarjetas.Controls.Add(CrearTarjetaMetrica("PACIENTES ADMITIDOS", "Total evaluados en guardia", Tema.Cian, ColorTranslator.FromHtml("#E0F2FE"), out lblAdmitidosValor), 1, 0);
            grillaTarjetas.Controls.Add(CrearTarjetaMetrica("URGENCIA ROJA (CRÍTICOS)", "Riesgo vital inmediato", Tema.Rojo, Tema.RojoFondo, out lblRojosValor), 0, 1);
            grillaTarjetas.Controls.Add(CrearTarjetaMetrica("TASA DE CRITICIDAD", "Porcentaje de pacientes rojos", Tema.Rojo, Tema.RojoFondo, out lblPorcentajeCriticosValor), 1, 1);
            grillaTarjetas.Controls.Add(CrearTarjetaMetrica("URGENCIA AMARILLA", "Atención prioritaria moderada", Tema.Amarillo, Tema.AmarilloFondo, out lblAmarillosValor), 0, 2);
            grillaTarjetas.Controls.Add(CrearTarjetaMetrica("PACIENTES ESTABLES (VERDE)", "Cuadro clínico controlado", Tema.Verde, Tema.VerdeFondo, out lblVerdesValor), 1, 2);

            Panel cardEdad = CrearTarjetaMetrica("EDAD PROMEDIO EN GUARDIA", "Promedio etario de pacientes admitidos actualmente", Tema.Violeta, ColorTranslator.FromHtml("#F3E8FF"), out lblEdadPromedioValor);
            grillaTarjetas.Controls.Add(cardEdad, 0, 3);
            grillaTarjetas.SetColumnSpan(cardEdad, 2);

            // Barra inferior
            Panel panelInferior = new Panel
            {
                Dock = DockStyle.Bottom,
                Size = new Size(842, 66),
                BackColor = Color.White
            };
            panelInferior.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Tema.BordeTarjeta });

            btnActualizar = new Button
            {
                Name = "btnActualizar",
                Text = "Actualizar Métricas",
                Location = new Point(496, 13),
                Size = new Size(176, 40),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                TabIndex = 1
            };
            Tema.ConfigurarBoton(btnActualizar, Tema.Violeta, Tema.VioletaHover);
            btnActualizar.Click += btnActualizar_Click;

            btnCerrar = new Button
            {
                Name = "btnCerrar",
                Text = "Cerrar",
                Location = new Point(684, 13),
                Size = new Size(136, 40),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                TabIndex = 2
            };
            Tema.ConfigurarBoton(btnCerrar, Tema.EsperaFondo, ColorTranslator.FromHtml("#C7D2FE"), Tema.Indigo, ColorTranslator.FromHtml("#A5B4FC"));
            btnCerrar.Click += btnCerrar_Click;

            panelInferior.Controls.Add(btnActualizar);
            panelInferior.Controls.Add(btnCerrar);

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(842, 575);
            MinimumSize = new Size(760, 520);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;
            StartPosition = FormStartPosition.CenterParent;
            Name = "FrmEstadisticas";
            Text = "NeuroHealth Desktop — Estadísticas e Indicadores";

            Controls.Add(grillaTarjetas);
            Controls.Add(panelInferior);
            Controls.Add(panelBanner);

            ResumeLayout(false);
        }

        private static Panel CrearTarjetaMetrica(string titulo, string subtitulo, Color acento, Color fondoValor, out Label lblValor)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                Size = new Size(380, 90),
                Margin = new Padding(6, 5, 6, 5),
                BackColor = Color.White
            };

            card.Controls.Add(new Panel
            {
                Dock = DockStyle.Left,
                Width = 6,
                BackColor = acento
            });

            card.Controls.Add(new Label
            {
                Text = titulo,
                AutoSize = true,
                Location = new Point(20, 18),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = acento
            });

            card.Controls.Add(new Label
            {
                Text = subtitulo,
                AutoSize = true,
                Location = new Point(20, 44),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Tema.TextoSecundario
            });

            lblValor = new Label
            {
                Text = "0",
                AutoSize = false,
                Size = new Size(124, 50),
                Location = new Point(card.Width - 142, 16),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = fondoValor,
                ForeColor = acento,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold)
            };
            card.Controls.Add(lblValor);

            return card;
        }
    }
}
