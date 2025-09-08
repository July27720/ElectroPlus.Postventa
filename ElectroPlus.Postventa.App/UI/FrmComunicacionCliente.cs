namespace ElectroPlus.Postventa.UI
{
    public class FrmComunicacionCliente : Form
    {
        private GroupBox gbResumen, gbResolucion, gbHistorial;
        private TextBox txtResumen, txtMensaje, txtObs;
        private ComboBox cmbMedio;
        private DateTimePicker dpContacto;
        private DataGridView grdHistorial;
        private Button btnRegistrar, btnCancelar;
        private TableLayoutPanel root;

        public FrmComunicacionCliente() { InitializeComponent(); }

        private void InitializeComponent()
        {
            Text = "Comunicación al cliente";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(800, 600);

            root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 1, RowCount = 4 };
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            gbResumen = new GroupBox { Text = "Resumen (solo lectura)", Dock = DockStyle.Top, Padding = new Padding(12) };
            txtResumen = new TextBox { Dock = DockStyle.Fill, ReadOnly = true, Multiline = true, Height = 60, Text = "Reclamo # – Cliente – Medio preferido" };
            gbResumen.Controls.Add(txtResumen);

            gbResolucion = new GroupBox { Text = "Resolución a comunicar", Dock = DockStyle.Top, Padding = new Padding(12) };
            var rs = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4 };
            rs.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            rs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            rs.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            rs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            var lblMsg = new Label { Text = "Mensaje:", AutoSize = true };
            txtMensaje = new TextBox { Dock = DockStyle.Fill, Multiline = true, Height = 120 };
            var lblMedio = new Label { Text = "Medio:", AutoSize = true };
            cmbMedio = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbMedio.Items.AddRange(new object[] { "Email", "Llamada", "WhatsApp", "SMS" });
            var lblFecha = new Label { Text = "Fecha/hora contacto:", AutoSize = true };
            dpContacto = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy HH:mm" };
            var lblObs = new Label { Text = "Obs. post-contacto:", AutoSize = true };
            txtObs = new TextBox { Dock = DockStyle.Fill };

            rs.Controls.Add(lblMsg, 0, 0); rs.Controls.Add(txtMensaje, 1, 0); rs.SetColumnSpan(txtMensaje, 3);
            rs.Controls.Add(lblMedio, 0, 1); rs.Controls.Add(cmbMedio, 1, 1);
            rs.Controls.Add(lblFecha, 2, 1); rs.Controls.Add(dpContacto, 3, 1);
            rs.Controls.Add(lblObs, 0, 2); rs.Controls.Add(txtObs, 1, 2); rs.SetColumnSpan(txtObs, 3);
            gbResolucion.Controls.Add(rs);

            gbHistorial = new GroupBox { Text = "Historial de comunicaciones", Dock = DockStyle.Fill, Padding = new Padding(12) };
            grdHistorial = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            grdHistorial.Columns.Add("Fecha", "Fecha");
            grdHistorial.Columns.Add("Medio", "Medio");
            grdHistorial.Columns.Add("Detalle", "Detalle");
            gbHistorial.Controls.Add(grdHistorial);

            var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.RightToLeft, Height = 48, Padding = new Padding(0, 8, 0, 0) };
            btnRegistrar = new Button { Text = "Registrar comunicación", Width = 170 };
            btnCancelar = new Button { Text = "Cancelar", Width = 100, DialogResult = DialogResult.Cancel };
            actions.Controls.Add(btnRegistrar);
            actions.Controls.Add(btnCancelar);
            AcceptButton = btnRegistrar;
            CancelButton = btnCancelar;

            root.Controls.Add(gbResumen, 0, 0);
            root.Controls.Add(gbResolucion, 0, 1);
            root.Controls.Add(gbHistorial, 0, 2);
            root.Controls.Add(actions, 0, 3);

            Controls.Add(root);
        }
    }
}