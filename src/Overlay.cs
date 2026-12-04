using System;
using System.Drawing;
using System.Windows.Forms;

internal sealed class Overlay : Form
{
    private readonly DotaWindow dota = new DotaWindow();
    private readonly ModifierState state = new ModifierState(RawKeyboard.ReadHeldKeys());
    private readonly Timer timer = new Timer { Interval = 100 };
    private readonly Label summary = new Label();
    private readonly Label combination = new Label();
    private readonly Label[] rows = new Label[4];
    private readonly ContextMenuStrip menu = new ContextMenuStrip();
    private readonly OverlayLayout layout = new OverlayLayout();
    private readonly Button smaller = new Button { Text = "−", AccessibleName = "Уменьшить масштаб" };
    private readonly Button larger = new Button { Text = "+", AccessibleName = "Увеличить масштаб" };
    private readonly Button done = new Button();
    private readonly ToolStripItem editItem;
    private readonly Icon dotaIcon;
    private readonly NotifyIcon tray;
    private Font normal;
    private Font heading;
    private Rectangle gameBounds;
    private Point dragStart;
    private Point dragOrigin;
    private bool editing;
    private bool redrawPending;

    public Overlay()
    {
        Text = "Dota 2 Utils";
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        TopMost = true;
        Opacity = 0.96;
        AutoScaleMode = AutoScaleMode.None;
        BackColor = Color.FromArgb(23, 28, 38);

        layout.Load();
        AddDragSurface(this);
        AddLabel(summary);
        AddLabel(combination);
        combination.ForeColor = Color.FromArgb(171, 180, 195);
        string[] labels = { "F5   Вражеские существа", "F6   Союзные существа",
            "F7   Герои", "F8   Существа, кроме героев" };
        for (int index = 0; index < rows.Length; index++)
        {
            var row = new Label { Text = labels[index] };
            rows[index] = row;
            AddLabel(row);
        }

        AddEditButton(smaller, (sender, args) => ChangeScale(-10));
        AddEditButton(larger, (sender, args) => ChangeScale(10));
        AddEditButton(done, (sender, args) => SetEditing(false));
        ApplyLayout();

        editItem = menu.Items.Add("Настроить положение и масштаб", null,
            (sender, args) => SetEditing(!editing));
        menu.Items.Add("Перерисовать панель", null, (sender, args) => redrawPending = true);
        menu.Items.Add("Считать все фильтры выключенными", null, (sender, args) =>
        {
            state.Reset();
            RenderState();
        });
        menu.Items.Add("Выход", null, (sender, args) => Application.ExitThread());
        dotaIcon = DotaIcon.Load();
        tray = new NotifyIcon
        {
            Icon = dotaIcon ?? SystemIcons.Application,
            Text = Text,
            ContextMenuStrip = menu,
            Visible = true
        };
        timer.Tick += RefreshOverlay;
        RenderState();
    }

    public void Start()
    {
        RawKeyboard.Register(Handle);
        RefreshOverlay(this, EventArgs.Empty);
        timer.Start();
    }

    protected override void WndProc(ref Message message)
    {
        Modifiers key;
        bool pressed;
        if (message.Msg == RawKeyboard.InputMessage && RawKeyboard.TryRead(message.LParam, out key, out pressed))
        {
            Modifiers before = state.Active;
            bool focused = pressed && GetDotaWindow() != IntPtr.Zero;
            state.OnKey(key, pressed, focused);
            if (state.Active != before)
            {
                RenderState();
            }
        }

        base.WndProc(ref message);
    }

    protected override bool ShowWithoutActivation { get { return true; } }

    protected override CreateParams CreateParams
    {
        get
        {
            const int transparent = 0x00000020;
            const int toolWindow = 0x00000080;
            const int noActivate = 0x08000000;
            var parameters = base.CreateParams;
            parameters.ExStyle |= toolWindow | noActivate;
            if (!editing)
            {
                parameters.ExStyle |= transparent;
            }
            return parameters;
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (editing)
            {
                layout.Save();
            }
            timer.Dispose();
            tray.Dispose();
            if (dotaIcon != null)
            {
                dotaIcon.Dispose();
            }
            menu.Dispose();
            dota.Dispose();
        }

        base.Dispose(disposing);
        if (disposing)
        {
            if (normal != null)
            {
                normal.Dispose();
                heading.Dispose();
            }
        }
    }

    private void AddLabel(Label label)
    {
        AddDragSurface(label);
        Controls.Add(label);
    }

    private void AddDragSurface(Control control)
    {
        control.MouseDown += (sender, args) =>
        {
            if (editing && args.Button == MouseButtons.Left)
            {
                dragStart = Cursor.Position;
                dragOrigin = Location;
                control.Capture = true;
            }
        };
        control.MouseMove += (sender, args) =>
        {
            if (editing && control.Capture && args.Button == MouseButtons.Left)
            {
                Point cursor = Cursor.Position;
                Point anchor = OverlayLayout.GetAnchor(gameBounds, Size);
                layout.Offset = new Point(dragOrigin.X + cursor.X - dragStart.X - anchor.X,
                    dragOrigin.Y + cursor.Y - dragStart.Y - anchor.Y);
                PositionPanel();
            }
        };
        control.MouseUp += (sender, args) => control.Capture = false;
    }

    private void AddEditButton(Button button, EventHandler click)
    {
        button.BackColor = Color.FromArgb(44, 51, 64);
        button.ForeColor = Color.White;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.Click += click;
        Controls.Add(button);
    }

    private void SetEditing(bool enabled)
    {
        editing = enabled;
        editItem.Text = editing ? "Завершить настройку" : "Настроить положение и масштаб";
        Cursor = editing ? Cursors.SizeAll : Cursors.Default;
        UpdateStyles();
        if (editing && gameBounds.IsEmpty)
        {
            gameBounds = Screen.FromPoint(Cursor.Position).WorkingArea;
        }
        if (!editing)
        {
            layout.Save();
        }
        ApplyLayout();
        RefreshOverlay(this, EventArgs.Empty);
    }

    private void ChangeScale(int change)
    {
        layout.Scale += change;
        ApplyLayout();
        PositionPanel();
    }

    private void ApplyLayout()
    {
        Size panel = layout.PanelSize;
        ClientSize = new Size(panel.Width, panel.Height + (editing ? layout.Pixels(35) : 0));
        var oldNormal = normal;
        var oldHeading = heading;
        float fontSize = 13.333f * layout.Scale / 100;
        normal = new Font("Segoe UI", fontSize, FontStyle.Regular, GraphicsUnit.Pixel);
        heading = new Font("Segoe UI Semibold", fontSize, FontStyle.Regular, GraphicsUnit.Pixel);
        PlaceLabel(summary, 12, heading);
        PlaceLabel(combination, 36, normal);
        for (int index = 0; index < rows.Length; index++)
        {
            PlaceLabel(rows[index], 62 + index * 26, normal);
        }
        smaller.SetBounds(layout.Pixels(12), panel.Height, layout.Pixels(42), layout.Pixels(26));
        larger.SetBounds(layout.Pixels(62), panel.Height, layout.Pixels(42), layout.Pixels(26));
        done.SetBounds(layout.Pixels(112), panel.Height, layout.Pixels(226), layout.Pixels(26));
        done.Text = "Готово · " + layout.Scale + "%";
        smaller.Enabled = layout.Scale > OverlayLayout.MinScale;
        larger.Enabled = layout.Scale < OverlayLayout.MaxScale;
        foreach (Button button in new[] { smaller, larger, done })
        {
            button.Font = normal;
            button.Cursor = Cursors.Hand;
            button.Visible = editing;
        }
        if (oldNormal != null)
        {
            oldNormal.Dispose();
            oldHeading.Dispose();
        }
    }

    private void PlaceLabel(Label label, int top, Font font)
    {
        int inset = layout.Pixels(12);
        label.SetBounds(inset, layout.Pixels(top), ClientSize.Width - 2 * inset, layout.Pixels(23));
        label.Font = font;
    }

    private void PositionPanel()
    {
        Point location = layout.GetLocation(gameBounds, Size);
        if (Location != location)
        {
            Location = location;
        }
    }

    private IntPtr GetDotaWindow()
    {
        bool newSession;
        IntPtr window = dota.GetForeground(out newSession);
        if (newSession)
        {
            state.Reset();
            RenderState();
        }

        return window;
    }

    private void RefreshOverlay(object sender, EventArgs args)
    {
        IntPtr window = GetDotaWindow();
        if (window != IntPtr.Zero)
        {
            gameBounds = NativeMethods.GetClientBounds(window);
        }

        if (editing || window != IntPtr.Zero)
        {
            PositionPanel();
            bool showing = !Visible;
            if (showing)
            {
                Show();
            }

            bool repaint = showing || redrawPending;
            // Dota can raise itself after the panel has already appeared on restore.
            if (repaint || (window != IntPtr.Zero && NativeMethods.IsAbove(window, Handle)))
            {
                NativeMethods.RaiseWithoutActivation(Handle);
            }

            if (repaint)
            {
                // The tray can take focus before the command runs. Keep a redraw queued
                // until the game returns, or show it immediately while editing.
                redrawPending = false;
                RenderState();
                Refresh();
            }
        }
        else if (Visible)
        {
            Hide();
        }
    }

    private void RenderState()
    {
        string keys = "";
        for (int index = 0; index < rows.Length; index++)
        {
            bool active = (state.Active & (Modifiers)(1 << index)) != 0;
            rows[index].ForeColor = active ? Color.FromArgb(126, 232, 206) : Color.FromArgb(171, 180, 195);
            rows[index].BackColor = active ? Color.FromArgb(34, 58, 60) : BackColor;
            if (active)
            {
                keys += (keys.Length == 0 ? "" : " + ") + "F" + (index + 5);
            }
        }

        summary.ForeColor = Color.White;
        summary.Text = ModifierState.DescribeTargets(state.Active);
        combination.Text = keys.Length == 0 ? "Фильтры выключены" : keys;
    }
}
