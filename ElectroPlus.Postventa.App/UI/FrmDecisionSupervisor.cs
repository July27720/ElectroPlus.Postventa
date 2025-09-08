namespace ElectroPlus.Postventa.UI
{
    public class FrmDecisionSupervisor : Form
    {
        private GroupBox gbResumen, gbDecision, gbCosto;
        private TextBox txtResumen, txtObs, txtPlazo, txtCondiciones, txtTope;
        private RadioButton rbReparar, rbReemplazar;
        private ComboBox cmbPrioridad, cmbModeloReemplazo;
        private CheckBox chkAutorizacion;
        private Button btnConfirmar, btnCancelar;
        private TableLayoutPanel root;

        public FrmDecisionSupervisor() { InitializeComponent(); }

        private void InitializeComponent()
        {
            Text = "Decisión del supervisor";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(900, 600);

            root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 1, RowCount = 4 };
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            gbResumen = new GroupBox { Text = "Resumen del caso (solo lectura)", Dock = DockStyle.Top, Padding = new Padding(12) };
            txtResumen = new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, Height = 70, Text = "Reclamo # – Cliente – Producto – Garantía – Diagnóstico" };
            gbResumen.Controls.Add(txtResumen);

            gbDecision = new GroupBox { Text = "Decisión", Dock = DockStyle.Top, Padding = new Padding(12) };
            var dec = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 4 };
            dec.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            dec.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            dec.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            dec.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            rbReparar = new RadioButton { Text = "Aprobar Reparación", AutoSize = true, Checked = true };
            rbReemplazar = new RadioButton { Text = "Aprobar Reemplazo", AutoSize = true };
            var lblPrioridad = new Label { Text = "Prioridad:", AutoSize = true };
            cmbPrioridad = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
            cmbPrioridad.Items.AddRange(new object[] { "Alta", "Media", "Baja" });
            var lblPlazo = new Label { Text = "Plazo (días):", AutoSize = true };
            txtPlazo = new TextBox { Dock = DockStyle.Fill };
            var lblModelo = new Label { Text = "Modelo de reemplazo:", AutoSize = true };
            cmbModeloReemplazo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
            var lblCond = new Label { Text = "Condiciones de entrega:", AutoSize = true };
            txtCondiciones = new TextBox { Dock = DockStyle.Fill };
            var lblObs = new Label { Text = "Observaciones:", AutoSize = true };
            txtObs = new TextBox { Dock = DockStyle.Fill, Multiline = true, Height = 90 };

            dec.Controls.Add(rbReparar, 0, 0);
            dec.Controls.Add(rbReemplazar, 2, 0);
            dec.Controls.Add(lblPrioridad, 0, 1); dec.Controls.Add(cmbPrioridad, 1, 1);
            dec.Controls.Add(lblPlazo, 2, 1); dec.Controls.Add(txtPlazo, 3, 1);
            dec.Controls.Add(lblModelo, 0, 2); dec.Controls.Add(cmbModeloReemplazo, 1, 2);
            dec.Controls.Add(lblCond, 2, 2); dec.Controls.Add(txtCondiciones, 3, 2);
            dec.Controls.Add(lblObs, 0, 3); dec.Controls.Add(txtObs, 1, 3); dec.SetColumnSpan(txtObs, 3);
            gbDecision.Controls.Add(dec);

            gbCosto = new GroupBox { Text = "Costo / Autorizaciones", Dock = DockStyle.Top, Padding = new Padding(12) };
            var co = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
            co.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            co.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            co.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            var lblTope = new Label { Text = "Tope autorizado:", AutoSize = true };
            txtTope = new TextBox { Dock = DockStyle.Fill };
            chkAutorizacion = new CheckBox { Text = "Requiere autorización extra", AutoSize = true };
            co.Controls.Add(lblTope, 0, 0); co.Controls.Add(txtTope, 1, 0); co.Controls.Add(chkAutorizacion, 2, 0);
            gbCosto.Controls.Add(co);

            var actions = new FlowLayoutPanel { Dock = DockStyle.Top, FlowDirection = FlowDirection.RightToLeft, Height = 48, Padding = new Padding(0, 8, 0, 0) };
            btnConfirmar = new Button { Text = "Confirmar decisión", Width = 150 };
            btnCancelar = new Button { Text = "Cancelar", Width = 100, DialogResult = DialogResult.Cancel };
            actions.Controls.Add(btnConfirmar);
            actions.Controls.Add(btnCancelar);
            AcceptButton = btnConfirmar;
            CancelButton = btnCancelar;

            root.Controls.Add(gbResumen, 0, 0);
            root.Controls.Add(gbDecision, 0, 1);
            root.Controls.Add(gbCosto, 0, 2);
            root.Controls.Add(actions, 0, 3);

            Controls.Add(root);
        }
    }
}