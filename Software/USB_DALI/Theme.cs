using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace USB_DALI
{
    internal enum ButtonKind { Primary, Secondary, Success, Warning, Danger }

    /// <summary>
    /// Central place for colors, fonts and small styling helpers.
    /// Change a color here and the whole application follows.
    /// </summary>
    internal static class Theme
    {
        // ---- Surfaces -------------------------------------------------------
        public static readonly Color Bg = Color.FromArgb(241, 244, 249);        // window background
        public static readonly Color Surface = Color.White;                     // cards
        public static readonly Color Border = Color.FromArgb(222, 228, 238);
        public static readonly Color Header = Color.FromArgb(15, 23, 42);       // top bar (slate-900)
        public static readonly Color HeaderPill = Color.FromArgb(51, 65, 85);

        // ---- Text -----------------------------------------------------------
        public static readonly Color Text = Color.FromArgb(30, 41, 59);
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);
        public static readonly Color OnDarkMuted = Color.FromArgb(148, 163, 184);

        // ---- Accent / status colors ----------------------------------------
        public static readonly Color Accent = Color.FromArgb(37, 99, 235);
        public static readonly Color AccentHover = Color.FromArgb(29, 78, 216);
        public static readonly Color AccentDown = Color.FromArgb(30, 64, 175);

        public static readonly Color Success = Color.FromArgb(22, 163, 74);
        public static readonly Color SuccessHover = Color.FromArgb(21, 128, 61);
        public static readonly Color SuccessDown = Color.FromArgb(22, 101, 52);

        public static readonly Color Warning = Color.FromArgb(251, 191, 36);
        public static readonly Color WarningHover = Color.FromArgb(245, 158, 11);
        public static readonly Color WarningDown = Color.FromArgb(217, 119, 6);

        public static readonly Color Danger = Color.FromArgb(220, 38, 38);
        public static readonly Color DangerHover = Color.FromArgb(185, 28, 28);
        public static readonly Color DangerDown = Color.FromArgb(153, 27, 27);

        public static readonly Color Neutral = Color.FromArgb(230, 235, 243);
        public static readonly Color NeutralHover = Color.FromArgb(216, 223, 235);
        public static readonly Color NeutralDown = Color.FromArgb(200, 209, 224);

        public static readonly Color DisabledBack = Color.FromArgb(236, 239, 245);
        public static readonly Color DisabledFore = Color.FromArgb(160, 170, 184);

        // ---- Log consoles ---------------------------------------------------
        public static readonly Color ConsoleBg = Color.FromArgb(15, 23, 42);
        public static readonly Color ConsoleText = Color.FromArgb(226, 232, 240);
        public static readonly Color LogInfo = Color.FromArgb(96, 165, 250);    // was Color.Blue
        public static readonly Color LogOk = Color.FromArgb(74, 222, 128);      // was Color.Green
        public static readonly Color LogError = Color.FromArgb(248, 113, 113);  // was Color.Red
        public static readonly Color LogWarn = Color.FromArgb(250, 204, 21);    // was Color.Yellow

        // ---- Fonts ----------------------------------------------------------
        public static Font Semibold(float size = 9.5F) => new Font("Segoe UI Semibold", size);
        public static Font Mono(float size = 9.5F, FontStyle style = FontStyle.Regular) => new Font("Consolas", size, style);

        // ---- Helpers --------------------------------------------------------
        public static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            var p = new GraphicsPath();
            if (radius <= 0) { p.AddRectangle(r); return p; }
            int d = radius * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        /// <summary>Clips a control to rounded corners (radius in 96-dpi pixels).</summary>
        public static void Round(Control c, int radius)
        {
            if (c.Width <= 0 || c.Height <= 0) return;
            int r = (int)(radius * c.DeviceDpi / 96F);
            using var path = RoundedRect(new Rectangle(0, 0, c.Width, c.Height), r);
            var old = c.Region;
            c.Region = new Region(path);
            old?.Dispose();
        }

        public static void StyleButton(Button b, ButtonKind kind)
        {
            Color back, hover, down, fore;
            switch (kind)
            {
                case ButtonKind.Primary:
                    back = Accent; hover = AccentHover; down = AccentDown; fore = Color.White; break;
                case ButtonKind.Success:
                    back = Success; hover = SuccessHover; down = SuccessDown; fore = Color.White; break;
                case ButtonKind.Warning:
                    back = Warning; hover = WarningHover; down = WarningDown; fore = Text; break;
                case ButtonKind.Danger:
                    back = Danger; hover = DangerHover; down = DangerDown; fore = Color.White; break;
                default:
                    back = Neutral; hover = NeutralHover; down = NeutralDown; fore = Text; break;
            }

            b.UseVisualStyleBackColor = false;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = hover;
            b.FlatAppearance.MouseDownBackColor = down;
            b.Font = Semibold();
            b.AutoSize = false;

            void ApplyState()
            {
                b.BackColor = b.Enabled ? back : DisabledBack;
                b.ForeColor = b.Enabled ? fore : DisabledFore;
                b.Cursor = b.Enabled ? Cursors.Hand : Cursors.Default;
            }

            b.EnabledChanged += (s, e) => ApplyState();
            b.SizeChanged += (s, e) => Round(b, 6);
            ApplyState();
        }

        /// <summary>Turns a Label into a rounded status "pill".</summary>
        public static void StylePill(Label l, Color back, Color fore)
        {
            l.AutoSize = false;
            l.TextAlign = ContentAlignment.MiddleCenter;
            l.BackColor = back;
            l.ForeColor = fore;
            l.Font = Semibold();
            l.SizeChanged += (s, e) => Round(l, 14);
        }

        /// <summary>Light touch-ups for stock input controls (keeps native look, fixes colors).</summary>
        public static void StyleInputs(Control root)
        {
            foreach (Control c in root.Controls)
            {
                switch (c)
                {
                    case NumericUpDown n:
                        n.BackColor = Color.White; n.ForeColor = Text; break;
                    case ComboBox cb:
                        cb.BackColor = Color.White; cb.ForeColor = Text; break;
                    case CheckBox ck:
                        ck.ForeColor = Text; ck.Cursor = Cursors.Hand; break;
                    case TrackBar t:
                        t.BackColor = Surface; break;
                }
                if (c.HasChildren) StyleInputs(c);
            }
        }

        // ---- Window chrome (Windows 10/11) ---------------------------------
        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        /// <summary>Dark title bar, tinted to match the app header on Windows 11. Silently ignored elsewhere.</summary>
        public static void StyleTitleBar(IntPtr hwnd, Color caption)
        {
            try
            {
                int dark = 1;
                DwmSetWindowAttribute(hwnd, 20, ref dark, sizeof(int));          // DWMWA_USE_IMMERSIVE_DARK_MODE
                int cap = caption.R | (caption.G << 8) | (caption.B << 16);
                DwmSetWindowAttribute(hwnd, 35, ref cap, sizeof(int));           // DWMWA_CAPTION_COLOR (Win 11)
                int txt = 0x00FFFFFF;
                DwmSetWindowAttribute(hwnd, 36, ref txt, sizeof(int));           // DWMWA_TEXT_COLOR (Win 11)
            }
            catch { /* older Windows: no-op */ }
        }
    }

    /// <summary>
    /// White rounded "card" with a title. Hosts one content control and sizes itself to it.
    /// </summary>
    internal sealed class Card : TableLayoutPanel
    {
        private string title = "";

        public string Title
        {
            get => title;
            set { title = value; Invalidate(); }
        }

        public Card()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ColumnCount = 1;
            RowCount = 1;
            ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Padding = new Padding(18, 46, 18, 18);
            Margin = new Padding(0, 0, 0, 14);
            BackColor = Theme.Bg;
            Dock = DockStyle.Fill;
        }

        public void SetContent(Control content)
        {
            content.Dock = DockStyle.Fill;
            content.Margin = new Padding(0);
            Controls.Add(content, 0, 0);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float k = DeviceDpi / 96F;

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = Theme.RoundedRect(rect, (int)(10 * k)))
            using (var fill = new SolidBrush(Theme.Surface))
            using (var pen = new Pen(Theme.Border))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }

            if (title.Length > 0)
            {
                using var f = Theme.Semibold(10.5F);
                TextRenderer.DrawText(g, title, f, new Point(Padding.Left, (int)(14 * k)),
                    Theme.Text, TextFormatFlags.NoPadding);
            }
        }
    }
}
