using System.Diagnostics;

namespace USB_DALI
{
    /// <summary>
    /// Modern, resizable layout. The controls themselves (and all their event handlers)
    /// are still created in Form1.Designer.cs; this file re-arranges them into
    /// docked / table-based containers and applies the theme.
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public partial class Form1
    {
        private readonly List<Panel> pages = new();
        private readonly List<Button> navButtons = new();
        private Panel pageHost = null!;
        private Label statusPill = null!;

        // ====================================================================
        //  Entry point (called from the constructor)
        // ====================================================================
        private void BuildModernLayout()
        {
            SuspendLayout();

            Text = "USB-DALI 0.51";
            BackColor = Theme.Bg;
            Controls.Clear();

            var left = BuildLeftPane();
            var splitter = new Splitter
            {
                Dock = DockStyle.Right,
                Width = 6,
                BackColor = Theme.Bg,
                MinSize = 300,
                MinExtra = 440
            };
            var right = BuildConsolePane();
            var header = BuildHeader();

            // Docking order matters: the control added LAST is docked first.
            Controls.Add(left);       // Fill
            Controls.Add(splitter);   // Right (resizes the console pane)
            Controls.Add(right);      // Right
            Controls.Add(header);     // Top

            // Behaviour that used to live on a GroupBox container.
            numericUpDown2.Enabled = false;

            // Long command descriptions: widen the drop-down list to fit the text.
            comboBox4.DropDown += (s, e) =>
            {
                int w = 0;
                foreach (var item in comboBox4.Items)
                    w = Math.Max(w, TextRenderer.MeasureText(item?.ToString() ?? "", comboBox4.Font).Width);
                int max = Screen.FromControl(comboBox4).WorkingArea.Width - 40;
                comboBox4.DropDownWidth = Math.Min(w + SystemInformation.VerticalScrollBarWidth + 10, max);
            };

            // Connection indicator follows the Connect / Disconnect button state.
            button14.EnabledChanged += (s, e) => UpdateConnectionStatus();
            button15.EnabledChanged += (s, e) => UpdateConnectionStatus();
            UpdateConnectionStatus();

            Theme.StyleInputs(this);
            ShowPage(0);

            ResumeLayout(true);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Theme.StyleTitleBar(Handle, Theme.Header);
        }

        // ====================================================================
        //  Header
        // ====================================================================
        private Control BuildHeader()
        {
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Theme.Header,
                Padding = new Padding(22, 0, 22, 0)
            };

            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = Theme.Header
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var title = new Label
            {
                Text = "USB-DALI",
                AutoSize = true,
                Font = Theme.Semibold(16F),
                ForeColor = Color.White,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 0, 16, 0)
            };

            var link = new LinkLabel
            {
                Text = "v0.51  ·  github.com/even-notodd/USB-DALI",
                AutoSize = true,
                ForeColor = Theme.OnDarkMuted,
                LinkColor = Theme.OnDarkMuted,
                ActiveLinkColor = Color.White,
                VisitedLinkColor = Theme.OnDarkMuted,
                LinkBehavior = LinkBehavior.HoverUnderline,
                Anchor = AnchorStyles.Left
            };
            link.LinkClicked += (s, e) =>
            {
                try
                {
                    Process.Start(new ProcessStartInfo("https://github.com/even-notodd/USB-DALI") { UseShellExecute = true });
                }
                catch { /* no default browser: ignore */ }
            };

            statusPill = new Label
            {
                Size = new Size(200, 30),
                Anchor = AnchorStyles.Right,
                Margin = new Padding(0)
            };
            Theme.StylePill(statusPill, Theme.HeaderPill, Color.White);

            grid.Controls.Add(title, 0, 0);
            grid.Controls.Add(link, 1, 0);
            grid.Controls.Add(statusPill, 2, 0);
            header.Controls.Add(grid);
            return header;
        }

        private void UpdateConnectionStatus()
        {
            bool open = serialPort1.IsOpen;
            statusPill.Text = open ? "●  Connected  " + serialPort1.PortName : "●  Disconnected";
            statusPill.BackColor = open ? Theme.Success : Theme.HeaderPill;
        }

        // ====================================================================
        //  Left pane: connection card, page switcher, pages
        // ====================================================================
        private Control BuildLeftPane()
        {
            var pane = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Theme.Bg,
                Padding = new Padding(18, 18, 6, 12)
            };
            pane.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pane.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            pane.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            pane.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pane.Controls.Add(BuildConnectionCard(), 0, 0);
            pane.Controls.Add(BuildNavBar(), 0, 1);
            pane.Controls.Add(BuildPageHost(), 0, 2);
            return pane;
        }

        private Control BuildConnectionCard()
        {
            Theme.StyleButton(button14, ButtonKind.Primary);
            Theme.StyleButton(button15, ButtonKind.Danger);
            button14.Size = new Size(110, 34);
            button15.Size = new Size(110, 34);
            button14.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button15.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button14.Margin = new Padding(0, 0, 10, 0);
            button15.Margin = new Padding(0);

            var grid = NewGrid("*", "auto", "auto");
            AddRow(grid, Field("Port", comboBox2, 14), button14, button15);

            var card = new Card { Title = groupBox6.Text };
            card.SetContent(grid);
            return card;
        }

        // ---- Page switcher ("tabs") -----------------------------------------
        private Control BuildNavBar()
        {
            var bar = new Panel
            {
                Dock = DockStyle.Fill,
                Height = 44,
                BackColor = Theme.Bg,
                Margin = new Padding(0, 0, 0, 12)
            };
            bar.Paint += (s, e) =>
            {
                using var pen = new Pen(Theme.Border);
                e.Graphics.DrawLine(pen, 0, bar.Height - 1, bar.Width, bar.Height - 1);
            };

            string[] names = { tabPage2.Text, tabPage3.Text, tabPage4.Text };
            for (int i = 0; i < names.Length; i++)
            {
                int index = i;
                var b = new Button
                {
                    Text = names[i],
                    Width = 160,
                    Dock = DockStyle.Left,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Theme.Bg,
                    ForeColor = Theme.TextMuted,
                    Font = Theme.Semibold(),
                    Cursor = Cursors.Hand,
                    UseVisualStyleBackColor = false
                };
                b.FlatAppearance.BorderSize = 0;
                b.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 237, 245);
                b.FlatAppearance.MouseDownBackColor = Color.FromArgb(222, 229, 240);
                b.Click += (s, e) => ShowPage(index);
                b.Paint += (s, e) =>
                {
                    if (b.Tag is bool active && active)
                    {
                        int h = (int)(3 * b.DeviceDpi / 96F);
                        using var brush = new SolidBrush(Theme.Accent);
                        e.Graphics.FillRectangle(brush, 0, b.Height - h, b.Width, h);
                    }
                };
                navButtons.Add(b);
            }

            // Dock = Left: the control added last is docked first, so add in reverse.
            for (int i = navButtons.Count - 1; i >= 0; i--)
                bar.Controls.Add(navButtons[i]);
            return bar;
        }

        private void ShowPage(int index)
        {
            for (int i = 0; i < pages.Count; i++)
            {
                pages[i].Visible = i == index;
                navButtons[i].Tag = i == index;
                navButtons[i].ForeColor = i == index ? Theme.Accent : Theme.TextMuted;
                navButtons[i].Invalidate();
            }
        }

        private Control BuildPageHost()
        {
            pageHost = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Bg, Margin = new Padding(0) };
            pages.Add(BuildPage(BuildDirectCard()));
            pages.Add(BuildPage(BuildIndirectCard(), BuildReadCard(), BuildSpecialCard()));
            pages.Add(BuildPage(BuildLineCheckCard(), BuildAutoSearchCard(), BuildManualCard()));
            foreach (var p in pages) pageHost.Controls.Add(p);
            return pageHost;
        }

        private static Panel BuildPage(params Control[] cards)
        {
            var host = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Theme.Bg,
                Visible = false
            };
            var stack = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                BackColor = Theme.Bg,
                Margin = new Padding(0)
            };
            stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int i = 0; i < cards.Length; i++)
            {
                stack.RowCount = i + 1;
                stack.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                stack.Controls.Add(cards[i], 0, i);
            }
            host.Controls.Add(stack);
            return host;
        }

        // ====================================================================
        //  Tab 1: DALI Direct
        // ====================================================================
        private Control BuildDirectCard()
        {
            Theme.StyleButton(button5, ButtonKind.Primary);
            button5.Size = new Size(120, 36);
            StyleBinary(label8);

            var grid = NewGrid(80, 130, "*");
            AddRow(grid,
                Field(groupBox16.Text, numericUpDown8),
                Field(groupBox19.Text, numericUpDown10),
                Field(groupBox15.Text, trackBar1, 0));
            AddSpanRow(grid, ActionRow(button5, label8));

            return MakeCard("Direct arc power control", grid);
        }

        // ====================================================================
        //  Tab 2: DALI Commands
        // ====================================================================
        private Control BuildIndirectCard()
        {
            Theme.StyleButton(button3, ButtonKind.Primary);
            button3.Size = new Size(120, 36);
            StyleBinary(label3);

            var grid = NewGrid(72, 110, 72, "*", 78);
            AddRow(grid,
                Field(groupBox13.Text, numericUpDown5),
                Field(groupBox7.Text, numericUpDown1),
                Field(groupBox11.Text, numericUpDown4),
                Field(groupBox9.Text, comboBox4),
                Field(groupBox14.Text, numericUpDown6, 0));
            AddSpanRow(grid, ActionRow(button3, label3, checkBox3));

            return MakeCard(groupBox3.Text, grid);
        }

        private Control BuildReadCard()
        {
            Theme.StyleButton(button1, ButtonKind.Primary);
            button1.Size = new Size(120, 36);
            comboBox3.Width = 90;

            return MakeCard(groupBox5.Text, ActionRow(button1, checkBox1, comboBox3));
        }

        private Control BuildSpecialCard()
        {
            Theme.StyleButton(button7, ButtonKind.Primary);
            button7.Size = new Size(120, 36);
            StyleBinary(label9);

            var grid = NewGrid(100, 100, "*");
            AddRow(grid,
                Field(groupBox17.Text, numericUpDown7),
                Field(groupBox18.Text, numericUpDown9),
                null);
            AddSpanRow(grid, ActionRow(button7, label9, checkBox2));

            return MakeCard(groupBox4.Text, grid);
        }

        // ====================================================================
        //  Tab 3: DALI search
        // ====================================================================
        private Control BuildLineCheckCard()
        {
            Theme.StyleButton(button19, ButtonKind.Primary);
            button19.Size = new Size(150, 36);

            Theme.StylePill(label10, Color.FromArgb(100, 116, 139), Color.White);
            label10.Size = new Size(170, 30);

            return MakeCard("DALI line", ActionRow(button19, label10));
        }

        private Control BuildAutoSearchCard()
        {
            Theme.StyleButton(button4, ButtonKind.Success);
            Theme.StyleButton(button20, ButtonKind.Warning);
            Theme.StyleButton(button21, ButtonKind.Danger);
            Theme.StyleButton(button18, ButtonKind.Danger);
            button4.Size = new Size(90, 36);
            button20.Size = new Size(90, 36);
            button21.Size = new Size(90, 36);
            button18.Size = new Size(230, 36);

            foreach (var l in new[] { label4, label5 })
            {
                l.ForeColor = Theme.TextMuted;
                l.Anchor = AnchorStyles.Left;
                l.Margin = new Padding(0, 4, 14, 4);
            }
            foreach (var l in new[] { label7, label11 })
            {
                l.Font = Theme.Mono(10.5F, FontStyle.Bold);
                l.ForeColor = Theme.Accent;
                l.Anchor = AnchorStyles.Left;
                l.Margin = new Padding(0, 4, 0, 4);
            }

            var status = NewGrid("auto", "*");
            AddRow(status, label4, label7);
            AddRow(status, label5, label11);
            status.Margin = new Padding(0, 14, 0, 14);

            numericUpDown2.Width = 72;
            var addrCaption = new Label { Text = groupBox8.Text + ":", AutoSize = true, ForeColor = Theme.TextMuted };

            var grid = NewGrid("*");
            AddRow(grid, ActionRow(button4, button20, button21));
            AddRow(grid, status);
            AddRow(grid, ActionRow(addrCaption, numericUpDown2));
            AddRow(grid, ActionRow(button18));

            return MakeCard(groupBox2.Text, grid);
        }

        private Control BuildManualCard()
        {
            var steps = new[] { button8, button9, button10, button11, button12, button17, button16, button13 };
            foreach (var b in steps)
            {
                Theme.StyleButton(b, ButtonKind.Secondary);
                b.Size = new Size(160, 34);
                b.Anchor = AnchorStyles.Left;
                b.Margin = new Padding(0, 0, 16, 8);
            }

            var grid = NewGrid(160, "*");
            AddRow(grid, button8, null);
            AddRow(grid, button9, null);
            AddRow(grid, button10, InlineFields(
                (groupBox20.Text, numericUpDown11),
                (groupBox21.Text, numericUpDown12),
                (groupBox22.Text, numericUpDown13)));
            AddRow(grid, button11, null);
            AddRow(grid, button12, null);
            AddRow(grid, button17, InlineFields((groupBox23.Text, numericUpDown14)));
            AddRow(grid, button16, null);
            AddRow(grid, button13, null);

            return MakeCard("Manual addressing (step by step)", grid);
        }

        // ====================================================================
        //  Right pane: logs
        // ====================================================================
        private Control BuildConsolePane()
        {
            var pane = new TableLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 400,
                ColumnCount = 1,
                RowCount = 5,
                BackColor = Theme.Bg,
                Padding = new Padding(6, 18, 18, 18)
            };
            pane.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pane.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            pane.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            pane.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pane.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            pane.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            // Title row + Clear button
            Theme.StyleButton(button6, ButtonKind.Secondary);
            button6.Size = new Size(84, 32);
            button6.Anchor = AnchorStyles.Right;
            button6.Margin = new Padding(0);

            var heading = new Label
            {
                Text = "Communication log",
                AutoSize = true,
                Font = Theme.Semibold(12F),
                ForeColor = Theme.Text,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0)
            };
            var titleRow = NewGrid("*", "auto");
            titleRow.BackColor = Theme.Bg;
            titleRow.Margin = new Padding(0, 0, 0, 10);
            AddRow(titleRow, heading, button6);

            foreach (var l in new[] { label1, label2 })
            {
                l.Font = Theme.Semibold(9F);
                l.ForeColor = Theme.TextMuted;
                l.Margin = new Padding(2, 4, 0, 6);
            }

            pane.Controls.Add(titleRow, 0, 0);
            pane.Controls.Add(label1, 0, 1);
            pane.Controls.Add(ConsoleHost(richTextBox1), 0, 2);
            pane.Controls.Add(label2, 0, 3);
            pane.Controls.Add(ConsoleHost(richTextBox2), 0, 4);
            label2.Margin = new Padding(2, 12, 0, 6);
            return pane;
        }

        private static Control ConsoleHost(RichTextBox box)
        {
            box.BorderStyle = BorderStyle.None;
            box.BackColor = Theme.ConsoleBg;
            box.ForeColor = Theme.ConsoleText;
            box.Font = Theme.Mono(9.75F);
            box.Dock = DockStyle.Fill;

            var host = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.ConsoleBg,
                Padding = new Padding(12, 10, 8, 10),
                Margin = new Padding(0)
            };
            host.SizeChanged += (s, e) => Theme.Round(host, 8);
            host.Controls.Add(box);
            return host;
        }

        // ====================================================================
        //  Small layout helpers
        // ====================================================================

        /// <summary>Wraps content in a titled card.</summary>
        private static Card MakeCard(string title, Control content, int bottomMargin = 14)
        {
            var card = new Card { Title = title };
            card.Margin = new Padding(0, 0, 0, bottomMargin);
            card.SetContent(content);
            return card;
        }

        /// <summary>
        /// Table with the given columns: int = fixed width, "auto" = fit content, "*" = take the rest.
        /// </summary>
        private static TableLayoutPanel NewGrid(params object[] columns)
        {
            var t = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = columns.Length,
                RowCount = 0,
                BackColor = Theme.Surface,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            foreach (var c in columns)
            {
                if (c is int w) t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, w));
                else if (c is string s && s == "*") t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                else t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            }
            return t;
        }

        private static void AddRow(TableLayoutPanel t, params Control?[] cells)
        {
            int row = t.RowCount;
            t.RowCount = row + 1;
            t.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            for (int i = 0; i < cells.Length; i++)
                if (cells[i] != null) t.Controls.Add(cells[i]!, i, row);
        }

        private static void AddSpanRow(TableLayoutPanel t, Control c)
        {
            int row = t.RowCount;
            t.RowCount = row + 1;
            t.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            t.Controls.Add(c, 0, row);
            t.SetColumnSpan(c, t.ColumnCount);
        }

        /// <summary>Small caption above an input control (replaces the old GroupBox-per-field).</summary>
        private static Control Field(string caption, Control input, int rightMargin = 14)
        {
            var t = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Theme.Surface,
                Margin = new Padding(0, 0, rightMargin, 0)
            };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            t.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            t.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var cap = new Label
            {
                Text = caption,
                AutoSize = true,
                ForeColor = Theme.TextMuted,
                Margin = new Padding(0, 0, 0, 4)
            };
            input.Dock = DockStyle.Fill;
            input.Margin = new Padding(0);

            t.Controls.Add(cap, 0, 0);
            t.Controls.Add(input, 0, 1);
            return t;
        }

        /// <summary>A horizontal row of controls (button, label, checkbox, ...) vertically centered.</summary>
        private static Control ActionRow(params Control[] items)
        {
            var cols = new object[items.Length + 1];
            for (int i = 0; i < items.Length; i++) cols[i] = "auto";
            cols[items.Length] = "*";

            var t = NewGrid(cols);
            t.Margin = new Padding(0, 12, 0, 0);
            AddRow(t, items);
            foreach (var c in items)
            {
                c.Anchor = AnchorStyles.Left;
                c.Margin = new Padding(0, 0, 16, 0);
            }
            return t;
        }

        /// <summary>"HH [__]  MM [__]  LL [__]" style row.</summary>
        private static Control InlineFields(params (string caption, NumericUpDown box)[] fields)
        {
            var cols = new object[fields.Length * 2];
            for (int i = 0; i < cols.Length; i++) cols[i] = "auto";
            var t = NewGrid(cols);
            t.Dock = DockStyle.None;
            t.Anchor = AnchorStyles.Left;

            var cells = new List<Control>();
            foreach (var (caption, box) in fields)
            {
                var lbl = new Label
                {
                    Text = caption,
                    AutoSize = true,
                    ForeColor = Theme.TextMuted,
                    Anchor = AnchorStyles.Left,
                    Margin = new Padding(0, 0, 6, 0)
                };
                box.Width = 68;
                box.Dock = DockStyle.None;
                box.Anchor = AnchorStyles.Left;
                box.Margin = new Padding(0, 0, 16, 0);
                cells.Add(lbl);
                cells.Add(box);
            }
            AddRow(t, cells.ToArray());
            return t;
        }

        private static void StyleBinary(Label l)
        {
            l.Font = Theme.Mono(11F, FontStyle.Bold);
            l.ForeColor = Theme.Accent;
        }
    }
}
