namespace ElectroPlus.Postventa.UI
{
    public class FrmBandejaReclamos : Form
    {
        private TableLayoutPanel root;
        private GroupBox gbFiltros;
        private TextBox txtNro, txtDoc;
        private ComboBox cmbEstado;
        private DateTimePicker dpDesde, dpHasta;
        private Button btnBuscar, btnLimpiar, btnAbrir, btnNuevo, btnExportar, btnCerrar;
        private DataGridView grd;

        public FrmBandejaReclamos()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Bandeja de reclamos";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(1000, 600);

            root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 1, RowCount = 3 };
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            gbFiltros = new GroupBox { Text = "Filtros", Dock = DockStyle.Top, Padding = new Padding(12) };
            var fl = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 10, RowCount = 2, AutoSize = true };
            fl.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            fl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            fl.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            fl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            fl.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            fl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            fl.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            fl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            fl.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            fl.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            var lblNro = new Label { Text = "N° Reclamo:", AutoSize = true };
            txtNro = new TextBox { Dock = DockStyle.Fill };
            var lblDoc = new Label { Text = "DNI/CUIT:", AutoSize = true };
            txtDoc = new TextBox { Dock = DockStyle.Fill };
            var lblEstado = new Label { Text = "Estado:", AutoSize = true };
            cmbEstado = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbEstado.Items.AddRange(new object[] { "Ingresado", "En diagnóstico", "Pendiente decisión", "A reparar", "A reemplazar", "Cerrado" });
            var lblDesde = new Label { Text = "Desde:", AutoSize = true };
            dpDesde = new DateTimePicker { Format = DateTimePickerFormat.Short, Dock = DockStyle.Fill };
            var lblHasta = new Label { Text = "Hasta:", AutoSize = true };
            dpHasta = new DateTimePicker { Format = DateTimePickerFormat.Short, Dock = DockStyle.Fill };
            btnBuscar = new Button { Text = "Buscar", Width = 100 };
            btnLimpiar = new Button { Text = "Limpiar", Width = 100 };

            fl.Controls.Add(lblNro, 0, 0); fl.Controls.Add(txtNro, 1, 0);
            fl.Controls.Add(lblDoc, 2, 0); fl.Controls.Add(txtDoc, 3, 0);
            fl.Controls.Add(lblEstado, 4, 0); fl.Controls.Add(cmbEstado, 5, 0);
            fl.Controls.Add(lblDesde, 6, 0); fl.Controls.Add(dpDesde, 7, 0);
            fl.Controls.Add(lblHasta, 8, 0); fl.Controls.Add(dpHasta, 9, 0);
            fl.Controls.Add(btnBuscar, 8, 1); fl.Controls.Add(btnLimpiar, 9, 1);
            gbFiltros.Controls.Add(fl);

            grd = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            grd.Columns.Add("Nro", "N° Reclamo");
            grd.Columns.Add("Fecha", "Fecha");
            grd.Columns.Add("Cliente", "Cliente");
            grd.Columns.Add("Producto", "Producto");
            grd.Columns.Add("Estado", "Estado");
            grd.Columns.Add("Tecnico", "Técnico");
            grd.Columns.Add("Prioridad", "Prioridad");

            var acciones = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Height = 48, Padding = new Padding(0, 8, 0, 0) };
            btnCerrar = new Button { Text = "Cerrar", Width = 100, DialogResult = DialogResult.Cancel };
            btnExportar = new Button { Text = "Exportar…", Width = 100 };
            btnNuevo = new Button { Text = "Nuevo reclamo", Width = 120 };
            btnAbrir = new Button { Text = "Abrir", Width = 100 };
            acciones.Controls.Add(btnCerrar);
            acciones.Controls.Add(btnExportar);
            acciones.Controls.Add(btnNuevo);
            acciones.Controls.Add(btnAbrir);

            root.Controls.Add(gbFiltros, 0, 0);
            root.Controls.Add(grd, 0, 1);
            root.Controls.Add(acciones, 0, 2);

            AcceptButton = btnBuscar;
            CancelButton = btnCerrar;

            Controls.Add(root);

            // Navegación a formularios específicos sin lógica de negocio
            btnNuevo.Click += (s, e) => new FrmReclamoNuevo().ShowDialog(this);
            btnAbrir.Click += (s, e) => new FrmDiagnosticoTecnico().ShowDialog(this);
        }
    }
}