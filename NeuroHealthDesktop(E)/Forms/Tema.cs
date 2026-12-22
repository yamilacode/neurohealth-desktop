namespace NeuroHealthDesktop.Forms
{
    /// <summary>
    /// Paleta y estilos visuales centralizados de la aplicación (estilo dashboard clínico).
    /// Se aplica en tiempo de ejecución sobre los controles creados por el diseñador.
    /// </summary>
    public static class Tema
    {
        public static readonly Color Fondo = ColorTranslator.FromHtml("#F1F5F9");
        public static readonly Color Superficie = Color.White;
        public static readonly Color Encabezado = ColorTranslator.FromHtml("#0F172A");
        public static readonly Color Primario = ColorTranslator.FromHtml("#0E74CC");
        public static readonly Color PrimarioHover = ColorTranslator.FromHtml("#0A5DA6");
        public static readonly Color TextoPrincipal = ColorTranslator.FromHtml("#0F172A");
        public static readonly Color TextoSecundario = ColorTranslator.FromHtml("#64748B");
        public static readonly Color Borde = ColorTranslator.FromHtml("#E2E8F0");
        public static readonly Color FilaAlterna = ColorTranslator.FromHtml("#F8FAFC");
        public static readonly Color Seleccion = ColorTranslator.FromHtml("#DBEAFE");

        public static readonly Color Rojo = ColorTranslator.FromHtml("#DC2626");
        public static readonly Color RojoSuave = ColorTranslator.FromHtml("#FEE2E2");
        public static readonly Color Amarillo = ColorTranslator.FromHtml("#D97706");
        public static readonly Color AmarilloSuave = ColorTranslator.FromHtml("#FEF3C7");
        public static readonly Color Verde = ColorTranslator.FromHtml("#16A34A");
        public static readonly Color VerdeSuave = ColorTranslator.FromHtml("#DCFCE7");
        public static readonly Color GrisSuave = ColorTranslator.FromHtml("#E2E8F0");

        private static readonly string[] TextosSecundarios = { "cerrar", "cancelar", "salir", "actualizar" };

        public static void AplicarFormulario(Form formulario)
        {
            Icon? iconoApp = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            if (iconoApp != null)
            {
                formulario.Icon = iconoApp;
            }

            formulario.BackColor = Fondo;
            formulario.ForeColor = TextoPrincipal;
            formulario.Font = new Font("Segoe UI", formulario.Font.Size);
            AplicarControles(formulario.Controls);
        }

        private static void AplicarControles(Control.ControlCollection controles)
        {
            foreach (Control control in controles)
            {
                switch (control)
                {
                    case Button boton:
                        EstilizarBoton(boton);
                        break;
                    case DataGridView grilla:
                        EstilizarGrilla(grilla);
                        break;
                    case CheckBox check:
                        check.BackColor = Color.Transparent;
                        check.ForeColor = TextoPrincipal;
                        break;
                    case Label etiqueta:
                        EstilizarEtiqueta(etiqueta);
                        break;
                    case TextBox texto:
                        texto.BorderStyle = BorderStyle.FixedSingle;
                        texto.BackColor = Superficie;
                        texto.ForeColor = TextoPrincipal;
                        break;
                    case ListBox lista:
                        lista.BorderStyle = BorderStyle.FixedSingle;
                        lista.BackColor = Superficie;
                        lista.ForeColor = TextoPrincipal;
                        break;
                }

                if (control.HasChildren && control is not DataGridView)
                {
                    AplicarControles(control.Controls);
                }
            }
        }

        private static void EstilizarEtiqueta(Label etiqueta)
        {
            etiqueta.FlatStyle = FlatStyle.Standard;

            if (etiqueta.Name == "lblTitulo")
            {
                etiqueta.ForeColor = TextoPrincipal;
                etiqueta.BackColor = Color.Transparent;
                return;
            }

            if (etiqueta.Name.StartsWith("lblAyuda") || etiqueta.Name == "lblEstado")
            {
                etiqueta.ForeColor = TextoSecundario;
                etiqueta.BackColor = Color.Transparent;
                return;
            }

            // Títulos de sección (cola de espera / admitidos)
            if (etiqueta.Name == "lblColaEspera" || etiqueta.Name == "lblPacientesAdmitidos")
            {
                etiqueta.BackColor = Color.Transparent;
                etiqueta.ForeColor = Primario;
                etiqueta.Font = new Font("Segoe UI Semibold", 11F);
                return;
            }

            etiqueta.BackColor = Color.Transparent;
            etiqueta.ForeColor = TextoPrincipal;
        }

        public static void EstilizarBoton(Button boton)
        {
            bool esSecundario = TextosSecundarios.Any(t => boton.Text.Trim().ToLowerInvariant().Contains(t));

            boton.FlatStyle = FlatStyle.Flat;
            boton.Cursor = Cursors.Hand;
            boton.UseVisualStyleBackColor = false;
            boton.Font = new Font("Segoe UI Semibold", 9.5F);

            if (esSecundario)
            {
                boton.BackColor = Superficie;
                boton.ForeColor = TextoPrincipal;
                boton.FlatAppearance.BorderColor = Borde;
                boton.FlatAppearance.BorderSize = 1;
                boton.FlatAppearance.MouseOverBackColor = FilaAlterna;
                boton.FlatAppearance.MouseDownBackColor = GrisSuave;
            }
            else
            {
                boton.BackColor = Primario;
                boton.ForeColor = Color.White;
                boton.FlatAppearance.BorderSize = 0;
                boton.FlatAppearance.MouseOverBackColor = PrimarioHover;
                boton.FlatAppearance.MouseDownBackColor = Encabezado;
            }
        }

        public static void EstilizarGrilla(DataGridView grilla)
        {
            grilla.BackgroundColor = Superficie;
            grilla.BorderStyle = BorderStyle.None;
            grilla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grilla.GridColor = Borde;
            grilla.EnableHeadersVisualStyles = false;
            grilla.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grilla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grilla.ColumnHeadersHeight = 38;
            grilla.RowTemplate.Height = 34;
            grilla.AllowUserToAddRows = false;
            grilla.AllowUserToResizeRows = false;

            grilla.ColumnHeadersDefaultCellStyle.BackColor = Encabezado;
            grilla.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grilla.ColumnHeadersDefaultCellStyle.SelectionBackColor = Encabezado;
            grilla.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            grilla.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);

            grilla.DefaultCellStyle.BackColor = Superficie;
            grilla.DefaultCellStyle.ForeColor = TextoPrincipal;
            grilla.DefaultCellStyle.SelectionBackColor = Seleccion;
            grilla.DefaultCellStyle.SelectionForeColor = TextoPrincipal;
            grilla.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            grilla.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            grilla.AlternatingRowsDefaultCellStyle.BackColor = FilaAlterna;
        }

        /// <summary>Devuelve (fondo, texto) para pintar un nivel de urgencia como "badge".</summary>
        public static (Color fondo, Color texto) ColoresNivel(NivelUrgencia nivel)
        {
            return nivel switch
            {
                NivelUrgencia.Rojo => (RojoSuave, Rojo),
                NivelUrgencia.Amarillo => (AmarilloSuave, Amarillo),
                NivelUrgencia.Verde => (VerdeSuave, Verde),
                _ => (GrisSuave, TextoSecundario)
            };
        }
    }
}
