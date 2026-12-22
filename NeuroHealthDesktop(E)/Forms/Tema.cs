using System.Drawing.Drawing2D;

namespace NeuroHealthDesktop.Forms
{
    /// <summary>
    /// Sistema de diseño visual moderno estilo software comercial SaaS / Clínico.
    /// Incluye banners con degradado, botones semánticos vibrantes, tarjetas KPI y grillas estilizadas.
    /// </summary>
    public static class Tema
    {
        // Fondos y superficies con contraste limpio
        public static readonly Color FondoApp = ColorTranslator.FromHtml("#EEF2FF");       // Lavanda/azul clínico muy luminoso
        public static readonly Color Superficie = Color.White;
        public static readonly Color BordeTarjeta = ColorTranslator.FromHtml("#CBD5E1");

        // Degradado principal de marca (Índigo profundo -> Azul Océano -> Cian vibrante)
        public static readonly Color GradienteInicio = ColorTranslator.FromHtml("#1E1B4B");
        public static readonly Color GradienteMedio = ColorTranslator.FromHtml("#1D4ED8");
        public static readonly Color GradienteFin = ColorTranslator.FromHtml("#0891B2");

        // Colores de acciones vibrantes (estilo suite comercial)
        public static readonly Color Indigo = ColorTranslator.FromHtml("#4F46E5");
        public static readonly Color IndigoHover = ColorTranslator.FromHtml("#4338CA");

        public static readonly Color Esmeralda = ColorTranslator.FromHtml("#0D9488");
        public static readonly Color EsmeraldaHover = ColorTranslator.FromHtml("#0F766E");

        public static readonly Color Cian = ColorTranslator.FromHtml("#0284C7");
        public static readonly Color CianHover = ColorTranslator.FromHtml("#0369A1");

        public static readonly Color Violeta = ColorTranslator.FromHtml("#7C3AED");
        public static readonly Color VioletaHover = ColorTranslator.FromHtml("#6D28D9");

        // Textos
        public static readonly Color TextoPrincipal = ColorTranslator.FromHtml("#0F172A");
        public static readonly Color TextoSecundario = ColorTranslator.FromHtml("#475569");
        public static readonly Color FilaAlterna = ColorTranslator.FromHtml("#F5F8FF");
        public static readonly Color Seleccion = ColorTranslator.FromHtml("#E0E7FF");

        // Semáforo clínico intenso + fondos pastel vivos
        public static readonly Color Rojo = ColorTranslator.FromHtml("#E11D48");
        public static readonly Color RojoFondo = ColorTranslator.FromHtml("#FFE4E6");

        public static readonly Color Amarillo = ColorTranslator.FromHtml("#D97706");
        public static readonly Color AmarilloFondo = ColorTranslator.FromHtml("#FEF3C7");

        public static readonly Color Verde = ColorTranslator.FromHtml("#059669");
        public static readonly Color VerdeFondo = ColorTranslator.FromHtml("#D1FAE5");

        public static readonly Color EsperaColor = ColorTranslator.FromHtml("#4F46E5");
        public static readonly Color EsperaFondo = ColorTranslator.FromHtml("#E0E7FF");

        public static void InicializarVentana(Form formulario)
        {
            Icon? iconoApp = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            if (iconoApp != null)
            {
                formulario.Icon = iconoApp;
            }

            formulario.BackColor = FondoApp;
            formulario.ForeColor = TextoPrincipal;
            formulario.Font = new Font("Segoe UI", 9.5F);
        }

        /// <summary>
        /// Crea una cabecera superior moderna con degradado diagonal, ícono médico vectorial, título y subtítulo.
        /// </summary>
        public static Panel CrearBannerSuperior(string titulo, string subtitulo, string? textoBadgeDerecha = null, int altura = 84)
        {
            Panel banner = new Panel
            {
                Dock = DockStyle.Top,
                Height = altura
            };

            banner.Paint += (s, e) =>
            {
                Rectangle rect = banner.ClientRectangle;
                if (rect.Width <= 0 || rect.Height <= 0) return;

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                using (LinearGradientBrush grad = new LinearGradientBrush(rect, GradienteInicio, GradienteFin, LinearGradientMode.Horizontal))
                {
                    ColorBlend blend = new ColorBlend
                    {
                        Colors = new[] { GradienteInicio, GradienteMedio, GradienteFin },
                        Positions = new[] { 0f, 0.55f, 1f }
                    };
                    grad.InterpolationColors = blend;
                    e.Graphics.FillRectangle(grad, rect);
                }

                // Insignia médica brillante a la izquierda
                int badgeSize = 46;
                int badgeY = (rect.Height - badgeSize) / 2;
                Rectangle badgeRect = new Rectangle(22, badgeY, badgeSize, badgeSize);
                using (GraphicsPath path = CrearRectanguloRedondeado(badgeRect, 12))
                using (SolidBrush fondoIcono = new SolidBrush(Color.FromArgb(45, 255, 255, 255)))
                using (Pen bordeIcono = new Pen(Color.FromArgb(95, 255, 255, 255), 1.5f))
                {
                    e.Graphics.FillPath(fondoIcono, path);
                    e.Graphics.DrawPath(bordeIcono, path);
                }

                // Cruz médica blanca dentro de la insignia
                using (SolidBrush blanco = new SolidBrush(Color.White))
                {
                    int cx = badgeRect.X + badgeSize / 2;
                    int cy = badgeRect.Y + badgeSize / 2;
                    e.Graphics.FillRectangle(blanco, cx - 4, cy - 13, 8, 26);
                    e.Graphics.FillRectangle(blanco, cx - 13, cy - 4, 26, 8);
                }

                // Título y subtítulo con espaciado dinámico adaptable a cualquier escala DPI (100%, 125%, 150%)
                using Font fuenteTitulo = new Font("Segoe UI", 15.5F, FontStyle.Bold);
                using Font fuenteSub = new Font("Segoe UI", 9.2F, FontStyle.Regular);
                using SolidBrush brushTitulo = new SolidBrush(Color.White);
                using SolidBrush brushSub = new SolidBrush(Color.FromArgb(230, 224, 242, 254));

                SizeF altoTitulo = e.Graphics.MeasureString(titulo, fuenteTitulo);
                SizeF altoSub = e.Graphics.MeasureString(subtitulo, fuenteSub);
                float bloqueAlto = altoTitulo.Height + altoSub.Height - 2f;
                float yTitulo = (rect.Height - bloqueAlto) / 2f;

                e.Graphics.DrawString(titulo, fuenteTitulo, brushTitulo, 80, yTitulo);
                e.Graphics.DrawString(subtitulo, fuenteSub, brushSub, 82, yTitulo + altoTitulo.Height - 3f);

                // Píldora de estado a la derecha (por ejemplo motor SQL activo)
                string? badgeTxt = banner.Tag as string ?? textoBadgeDerecha;
                if (!string.IsNullOrWhiteSpace(badgeTxt))
                {
                    using Font fuenteBadge = new Font("Segoe UI Semibold", 9F);
                    SizeF tam = e.Graphics.MeasureString(badgeTxt, fuenteBadge);
                    int pw = (int)tam.Width + 34;
                    int ph = 30;
                    int px = rect.Width - pw - 24;
                    int py = (rect.Height - ph) / 2;

                    if (px > 420)
                    {
                        Rectangle pillRect = new Rectangle(px, py, pw, ph);
                        using GraphicsPath pillPath = CrearRectanguloRedondeado(pillRect, 15);
                        using SolidBrush pillBrush = new SolidBrush(Color.FromArgb(55, 15, 23, 42));
                        using Pen pillPen = new Pen(Color.FromArgb(130, 125, 211, 252), 1f);
                        e.Graphics.FillPath(pillBrush, pillPath);
                        e.Graphics.DrawPath(pillPen, pillPath);

                        using SolidBrush dotBrush = new SolidBrush(ColorTranslator.FromHtml("#34D399"));
                        e.Graphics.FillEllipse(dotBrush, px + 11, py + 10, 9, 9);
                        e.Graphics.DrawString(badgeTxt, fuenteBadge, brushTitulo, px + 24, py + 6);
                    }
                }
            };

            banner.Resize += (_, _) => banner.Invalidate();
            return banner;
        }

        public static void ConfigurarBoton(Button boton, Color fondo, Color hover, Color? texto = null, Color? borde = null)
        {
            boton.FlatStyle = FlatStyle.Flat;
            boton.UseVisualStyleBackColor = false;
            boton.Cursor = Cursors.Hand;
            boton.BackColor = fondo;
            boton.ForeColor = texto ?? Color.White;
            boton.Font = new Font("Segoe UI Semibold", 9.5F);

            if (borde.HasValue)
            {
                boton.FlatAppearance.BorderSize = 1;
                boton.FlatAppearance.BorderColor = borde.Value;
            }
            else
            {
                boton.FlatAppearance.BorderSize = 0;
            }

            boton.FlatAppearance.MouseOverBackColor = hover;
            boton.FlatAppearance.MouseDownBackColor = hover;
        }

        public static void EstilizarGrilla(DataGridView grilla, Color colorCabecera)
        {
            grilla.BackgroundColor = Superficie;
            grilla.BorderStyle = BorderStyle.None;
            grilla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grilla.GridColor = ColorTranslator.FromHtml("#E2E8F0");
            grilla.EnableHeadersVisualStyles = false;
            grilla.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grilla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grilla.ColumnHeadersHeight = 40;
            grilla.RowTemplate.Height = 36;
            grilla.AllowUserToAddRows = false;
            grilla.AllowUserToResizeRows = false;

            grilla.ColumnHeadersDefaultCellStyle.BackColor = colorCabecera;
            grilla.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grilla.ColumnHeadersDefaultCellStyle.SelectionBackColor = colorCabecera;
            grilla.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            grilla.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            grilla.DefaultCellStyle.BackColor = Superficie;
            grilla.DefaultCellStyle.ForeColor = TextoPrincipal;
            grilla.DefaultCellStyle.SelectionBackColor = Seleccion;
            grilla.DefaultCellStyle.SelectionForeColor = TextoPrincipal;
            grilla.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            grilla.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            grilla.AlternatingRowsDefaultCellStyle.BackColor = FilaAlterna;
        }

        public static (Color fondo, Color texto) ColoresNivel(NivelUrgencia nivel)
        {
            return nivel switch
            {
                NivelUrgencia.Rojo => (RojoFondo, Rojo),
                NivelUrgencia.Amarillo => (AmarilloFondo, Amarillo),
                NivelUrgencia.Verde => (VerdeFondo, Verde),
                _ => (EsperaFondo, EsperaColor)
            };
        }

        public static GraphicsPath CrearRectanguloRedondeado(Rectangle r, int radio)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radio * 2;
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
