namespace ElectroPlus.Postventa.UI
{
    public class FrmReclamoNuevo : Form
    {
        private TableLayoutPanel root;
        private GroupBox gbCliente, gbProducto, gbDetalle, gbAdjuntos;
        private TextBox txtDni, txtNombre, txtTelefono, txtEmail, txtDomicilio;
        private Button btnBuscarCliente;
        private TextBox txtModelo, txtSerie, txtCanal, txtObsInternas;
        private DateTimePicker dpCompra;
        private ComboBox cmbGarantia, cmbCategoria, cmbTipoFalla;
        private TextBox txtDescripcion;
        private CheckBox chkRetiro;
        private ListBox lstAdjuntos;
        private Button btnAgregarAdj, btnQuitarAdj, btnAceptar, btnCancelar;

        public FrmReclamoNuevo()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Nuevo reclamo";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(900, 700);

            root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 1, RowCount = 5 };
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            gbCliente = new GroupBox { Text = "Datos del cliente", Dock = DockStyle.Top, Padding = new Padding(12) };
            var cl = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 6, RowCount = 2, AutoSize = true };
            cl.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            cl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
            cl.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            cl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
            cl.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            cl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));

            var lblDni = new Label { Text = "DNI/CUIT:", AutoSize = true, Anchor = AnchorStyles.Left };
            txtDni = new TextBox { Dock = DockStyle.Fill };
            var lblNom = new Label { Text = "Nombre / Razón Social:", AutoSize = true, Anchor = AnchorStyles.Left };
            txtNombre = new TextBox { Dock = DockStyle.Fill };
            btnBuscarCliente = new Button { Text = "Buscar cliente…", Dock = DockStyle.Left };

            var lblTel = new Label { Text = "Teléfono:", AutoSize = true, Anchor = AnchorStyles.Left };
            txtTelefono = new TextBox { Dock = DockStyle.Fill };
            var lblEmail = new Label { Text = "Email:", AutoSize = true, Anchor = AnchorStyles.Left };
            txtEmail = new TextBox { Dock = DockStyle.Fill };
            var lblDom = new Label { Text = "Domicilio:", AutoSize = true, Anchor = AnchorStyles.Left };
            txtDomicilio = new TextBox { Dock = DockStyle.Fill };

            cl.Controls.Add(lblDni, 0, 0); cl.Controls.Add(txtDni, 1, 0);
            cl.Controls.Add(lblNom, 2, 0); cl.Controls.Add(txtNombre, 3, 0);
            cl.Controls.Add(btnBuscarCliente, 4, 0);
            cl.Controls.Add(lblTel, 0, 1); cl.Controls.Add(txtTelefono, 1, 1);
            cl.Controls.Add(lblEmail, 2, 1); cl.Controls.Add(txtEmail, 3, 1);
            cl.Controls.Add(lblDom, 4, 1); cl.Controls.Add(txtDomicilio, 5, 1);
            gbCliente.Controls.Add(cl);

            gbProducto = new GroupBox { Text = "Datos del producto", Dock = DockStyle.Top, Padding = new Padding(12) };
            var pr = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 8, RowCount = 2, AutoSize = true };
            pr.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            pr.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            pr.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            pr.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            pr.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            pr.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            pr.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            pr.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));

            var lblModelo = new Label { Text = "Modelo:", AutoSize = true };
            txtModelo = new TextBox { Dock = DockStyle.Fill };
            var lblSerie = new Label { Text = "N° de serie:", AutoSize = true };
            txtSerie = new TextBox { Dock = DockStyle.Fill };
            var lblCompra = new Label { Text = "Fecha de compra:", AutoSize = true };
            dpCompra = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Short };
            var lblGarantia = new Label { Text = "Garantía:", AutoSize = true };
            cmbGarantia = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbGarantia.Items.AddRange(new object[] { "En garantía", "Fuera de garantía", "Extendida" });
            var lblCanal = new Label { Text = "Canal de venta:", AutoSize = true };
            txtCanal = new TextBox { Dock = DockStyle.Fill };

            pr.Controls.Add(lblModelo, 0, 0); pr.Controls.Add(txtModelo, 1, 0);
            pr.Controls.Add(lblSerie, 2, 0); pr.Controls.Add(txtSerie, 3, 0);
            pr.Controls.Add(lblCompra, 4, 0); pr.Controls.Add(dpCompra, 5, 0);
            pr.Controls.Add(lblGarantia, 6, 0); pr.Controls.Add(cmbGarantia, 7, 0);
            pr.Controls.Add(lblCanal, 0, 1); pr.Controls.Add(txtCanal, 1, 1);
            gbProducto.Controls.Add(pr);

            gbDetalle = new GroupBox { Text = "Detalle del reclamo", Dock = DockStyle.Fill, Padding = new Padding(12) };
            var dt = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 4 };
            dt.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            dt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            dt.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            dt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            dt.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            dt.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            dt.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            dt.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var lblCategoria = new Label { Text = "Categoría:", AutoSize = true };
            cmbCategoria = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCategoria.Items.AddRange(new object[] { "Heladera", "Lavarropas", "Televisor", "Microondas", "Aire acondicionado", "Otro" });
            var lblTipo = new Label { Text = "Tipo de falla:", AutoSize = true };
            cmbTipoFalla = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTipoFalla.Items.AddRange(new object[] { "No enciende", "Ruidos", "No enfría", "Pérdidas", "No funciona un modo", "Otro" });
            var lblDesc = new Label { Text = "Descripción:", AutoSize = true };
            txtDescripcion = new TextBox { Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Vertical, Height = 120 };
            chkRetiro = new CheckBox { Text = "Retiro en domicilio requerido", AutoSize = true };
            var lblObs = new Label { Text = "Obs. internas:", AutoSize = true };
            txtObsInternas = new TextBox { Dock = DockStyle.Fill };

            dt.Controls.Add(lblCategoria, 0, 0); dt.Controls.Add(cmbCategoria, 1, 0);
            dt.Controls.Add(lblTipo, 2, 0); dt.Controls.Add(cmbTipoFalla, 3, 0);
            dt.Controls.Add(lblDesc, 0, 1);
            dt.Controls.Add(txtDescripcion, 1, 1); dt.SetColumnSpan(txtDescripcion, 3);
            dt.Controls.Add(chkRetiro, 1, 2);
            dt.Controls.Add(lblObs, 2, 2); dt.Controls.Add(txtObsInternas, 3, 2);
            gbDetalle.Controls.Add(dt);

            gbAdjuntos = new GroupBox { Text = "Adjuntos", Dock = DockStyle.Top, Padding = new Padding(12), Height = 160 };
            lstAdjuntos = new ListBox { Dock = DockStyle.Fill };
            var adjPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            adjPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            adjPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            var panelBtnsAdj = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, Width = 120 };
            btnAgregarAdj = new Button { Text = "Agregar…", Width = 100 };
            btnQuitarAdj = new Button { Text = "Quitar", Width = 100 };
            panelBtnsAdj.Controls.Add(btnAgregarAdj);
            panelBtnsAdj.Controls.Add(btnQuitarAdj);
            adjPanel.Controls.Add(lstAdjuntos, 0, 0);
            adjPanel.Controls.Add(panelBtnsAdj, 1, 0);
            gbAdjuntos.Controls.Add(adjPanel);

            var pnlAcciones = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.RightToLeft, Height = 48, Padding = new Padding(0, 8, 0, 0) };
            btnAceptar = new Button { Text = "Aceptar", Width = 100 };
            btnCancelar = new Button { Text = "Cancelar", Width = 100, DialogResult = DialogResult.Cancel };
            pnlAcciones.Controls.Add(btnAceptar);
            pnlAcciones.Controls.Add(btnCancelar);
            AcceptButton = btnAceptar;
            CancelButton = btnCancelar;

            root.Controls.Add(gbCliente, 0, 0);
            root.Controls.Add(gbProducto, 0, 1);
            root.Controls.Add(gbDetalle, 0, 2);
            root.Controls.Add(gbAdjuntos, 0, 3);
            root.Controls.Add(pnlAcciones, 0, 4);

            Controls.Add(root);
        }
    }
}