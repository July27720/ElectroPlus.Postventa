namespace ElectroPlus.Postventa.UI
{
    public class FrmMenuPrincipal : Form
    {
        private Label lblTitulo;
        private GroupBox gbAtencion, gbTecnicos, gbSupervisor;
        private Button btnNuevoReclamo, btnBandejaReclamosAtencion, btnBandejaTecnicos, btnBandejaSupervisor;
        private StatusStrip status;
        private ToolStripStatusLabel stUsuario, stFecha;
        private TableLayoutPanel layout;

        public FrmMenuPrincipal() { InitializeComponent(); }

        private Button Boton(string text)
            => new Button { Text = text, Height = 42, MinimumSize = new Size(200, 42), Dock = DockStyle.Top, Margin = new Padding(6) };

        private Control Stack(params Control[] controls)
        {
            var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, Padding = new Padding(12) };
            t.RowStyles.Clear();
            foreach (var c in controls)
            {
                t.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                t.Controls.Add(c, 0, t.RowCount++);
            }
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            return t;
        }

        private void InitializeComponent()
        {
            Text = "ElectroPlus – Postventa";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(900, 600);

            layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2, Padding = new Padding(16) };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            lblTitulo = new Label
            {
                Text = "ElectroPlus – Postventa",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                AutoSize = true,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            layout.SetColumnSpan(lblTitulo, 3);
            layout.Controls.Add(lblTitulo, 0, 0);

            gbAtencion  = new GroupBox { Text = "Atención al Cliente", Dock = DockStyle.Fill };
            gbTecnicos  = new GroupBox { Text = "Técnicos", Dock = DockStyle.Fill };
            gbSupervisor= new GroupBox { Text = "Supervisor Postventa", Dock = DockStyle.Fill };

            btnNuevoReclamo = Boton("Nuevo reclamo");
            btnBandejaReclamosAtencion = Boton("Bandeja de reclamos");
            btnBandejaTecnicos = Boton("Bandeja de reclamos para diagnóstico");
            btnBandejaSupervisor = Boton("Bandeja de reclamos para decisión");

            gbAtencion.Controls.Add(Stack(btnNuevoReclamo, btnBandejaReclamosAtencion));
            gbTecnicos.Controls.Add(Stack(btnBandejaTecnicos));
            gbSupervisor.Controls.Add(Stack(btnBandejaSupervisor));

            layout.Controls.Add(gbAtencion, 0, 1);
            layout.Controls.Add(gbTecnicos, 1, 1);
            layout.Controls.Add(gbSupervisor, 2, 1);

            status = new StatusStrip();
            stUsuario = new ToolStripStatusLabel { Text = "Usuario: (sin sesión)" };
            stFecha   = new ToolStripStatusLabel { Spring = true, TextAlign = ContentAlignment.MiddleRight, Text = DateTime.Now.ToString("g") };
            status.Items.Add(stUsuario);
            status.Items.Add(stFecha);
            status.Dock = DockStyle.Bottom;

            Controls.Add(layout);
            Controls.Add(status);

            btnNuevoReclamo.Click += (s, e) => new FrmReclamoNuevo().ShowDialog(this);
            btnBandejaReclamosAtencion.Click += (s, e) => new FrmBandejaReclamos().ShowDialog(this);
            btnBandejaTecnicos.Click += (s, e) => new FrmBandejaReclamos().ShowDialog(this);
            btnBandejaSupervisor.Click += (s, e) => new FrmBandejaReclamos().ShowDialog(this);
        }
    }
}
