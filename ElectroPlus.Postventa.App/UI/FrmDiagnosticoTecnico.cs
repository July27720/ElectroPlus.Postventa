namespace ElectroPlus.Postventa.UI
{
    public class FrmDiagnosticoTecnico : Form
    {
        private GroupBox gbResumen, gbDiag, gbAdj;
        private TextBox txtResumen;
        private ComboBox cmbResultado, cmbConclusion;
        private TextBox txtDetalle, txtTiempo;
        private DataGridView grdPiezas;
        private Button btnAgregarPieza, btnQuitarPieza, btnGuardar, btnCancelar;
        private CheckBox chkPresupuesto;
        private ListBox lstAdj;
        private Button btnAgregarAdj, btnQuitarAdj;
        private TableLayoutPanel root;

        public FrmDiagnosticoTecnico() { InitializeComponent(); }

        private void InitializeComponent()
        {
            Text = "Diagnóstico técnico";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(900, 650);

            root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 1, RowCount = 4 };
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            gbResumen = new GroupBox { Text = "Resumen del caso (solo lectura)", Dock = DockStyle.Top, Padding = new Padding(12) };
            txtResumen = new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, Height = 70, Text = "Reclamo # – Cliente – Producto – Serie – Fecha" };
            gbResumen.Controls.Add(txtResumen);

            gbDiag = new GroupBox { Text = "Diagnóstico", Dock = DockStyle.Fill, Padding = new Padding(12) };
            var diag = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 5 };
            diag.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            diag.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            diag.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            diag.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            var lblRes = new Label { Text = "Resultado preliminar:", AutoSize = true };
            cmbResultado = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbResultado.Items.AddRange(new object[] { "Falla reproducida", "No se reproduce", "Daño físico / mal uso", "Pieza faltante", "Otro" });
            var lblDet = new Label { Text = "Detalle:", AutoSize = true };
            txtDetalle = new TextBox { Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Vertical, Height = 120 };

            var lblPiezas = new Label { Text = "Piezas requeridas:", AutoSize = true };
            grdPiezas = new DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            grdPiezas.Columns.Add("Codigo", "Código");
            grdPiezas.Columns.Add("Desc", "Descripción");
            grdPiezas.Columns.Add("Cant", "Cantidad");
            var panelPiezasBtns = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, AutoSize = true };
            btnAgregarPieza = new Button { Text = "Agregar", Width = 100 };
            btnQuitarPieza = new Button { Text = "Quitar", Width = 100 };
            panelPiezasBtns.Controls.Add(btnAgregarPieza);
            panelPiezasBtns.Controls.Add(btnQuitarPieza);
            var piezasGridPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            piezasGridPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            piezasGridPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            piezasGridPanel.Controls.Add(grdPiezas, 0, 0);
            piezasGridPanel.Controls.Add(panelPiezasBtns, 1, 0);

            var lblConc = new Label { Text = "Conclusión técnica:", AutoSize = true };
            cmbConclusion = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbConclusion.Items.AddRange(new object[] { "Reparable", "Irreparable", "Sin falla encontrada" });
            var lblTiempo = new Label { Text = "Tiempo estimado (días):", AutoSize = true };
            txtTiempo = new TextBox { Dock = DockStyle.Fill };
            chkPresupuesto = new CheckBox { Text = "Se requiere presupuesto al cliente", AutoSize = true };

            diag.Controls.Add(lblRes, 0, 0); diag.Controls.Add(cmbResultado, 1, 0);
            diag.Controls.Add(lblConc, 2, 0); diag.Controls.Add(cmbConclusion, 3, 0);
            diag.Controls.Add(lblDet, 0, 1); diag.Controls.Add(txtDetalle, 1, 1); diag.SetColumnSpan(txtDetalle, 3);
            diag.Controls.Add(lblPiezas, 0, 2); diag.SetColumnSpan(lblPiezas, 4);
            diag.Controls.Add(piezasGridPanel, 0, 3); diag.SetColumnSpan(piezasGridPanel, 4);
            diag.Controls.Add(lblTiempo, 0, 4); diag.Controls.Add(txtTiempo, 1, 4);
            diag.Controls.Add(chkPresupuesto, 2, 4);
            gbDiag.Controls.Add(diag);

            gbAdj = new GroupBox { Text = "Adjuntos", Dock = DockStyle.Top, Padding = new Padding(12), Height = 160 };
            lstAdj = new ListBox { Dock = DockStyle.Fill };
            btnAgregarAdj = new Button { Text = "Agregar…", Width = 100 };
            btnQuitarAdj = new Button { Text = "Quitar", Width = 100 };
            var adj = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            adj.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            adj.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            var adjBtns = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown };
            adjBtns.Controls.Add(btnAgregarAdj);
            adjBtns.Controls.Add(btnQuitarAdj);
            adj.Controls.Add(lstAdj, 0, 0);
            adj.Controls.Add(adjBtns, 1, 0);
            gbAdj.Controls.Add(adj);

            var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.RightToLeft, Height = 48, Padding = new Padding(0, 8, 0, 0) };
            btnGuardar = new Button { Text = "Guardar diagnóstico", Width = 150 };
            btnCancelar = new Button { Text = "Cancelar", Width = 100, DialogResult = DialogResult.Cancel };
            actions.Controls.Add(btnGuardar);
            actions.Controls.Add(btnCancelar);
            AcceptButton = btnGuardar;
            CancelButton = btnCancelar;

            root.Controls.Add(gbResumen, 0, 0);
            root.Controls.Add(gbDiag, 0, 1);
            root.Controls.Add(gbAdj, 0, 2);
            root.Controls.Add(actions, 0, 3);

            Controls.Add(root);
        }
    }
}