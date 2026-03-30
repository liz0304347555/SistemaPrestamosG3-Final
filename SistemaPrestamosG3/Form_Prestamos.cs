using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaPrestamosG3
{
    public partial class Form_Prestamos : Form
    {
        CN_Prestamos negocio = new CN_Prestamos();
        CD_Prestamos datos = new CD_Prestamos();
        CD_Clientes datosCliente = new CD_Clientes();
        CE_Cliente clienteActual = null;

        Label lblTitulo, lblBuscar, lblNombre, lblSueldo,
              lblGarantia, lblMaxPrestamo, lblMonto, lblMeses,
              lblTasaResult, lblCuotaResult, lblInteresResult, lblTotalResult,
              lblTasaLbl, lblCuotaLbl, lblInteresLbl, lblTotalLbl;
        TextBox txtBuscar, txtMonto, txtMeses;
        Button btnBuscar, btnCalcular, btnRegistrar, btnAmortizacion;
        DataGridView dgvPrestamos;

        public Form_Prestamos()
        {
            InitializeComponent();
            this.Text = "Gestión de Préstamos";
            this.BackColor = Color.FromArgb(240, 245, 255);
            this.Size = new Size(1100, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            CrearInterfaz();
        }

        private void CrearInterfaz()
        {
            // ── TÍTULO ───────────────────────────────────────────────
            lblTitulo = new Label();
            lblTitulo.Text = "💰 Gestión de Préstamos";
            lblTitulo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(30, 30, 60);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(20, 15);
            this.Controls.Add(lblTitulo);

            // ── PANEL BÚSQUEDA ───────────────────────────────────────
            Panel panelBuscar = new Panel();
            panelBuscar.BackColor = Color.White;
            panelBuscar.Size = new Size(480, 70);
            panelBuscar.Location = new Point(20, 60);
            panelBuscar.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelBuscar);

            lblBuscar = new Label();
            lblBuscar.Text = "Buscar Cliente por ID:";
            lblBuscar.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblBuscar.ForeColor = Color.FromArgb(30, 30, 60);
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(10, 10);
            panelBuscar.Controls.Add(lblBuscar);

            txtBuscar = new TextBox();
            txtBuscar.Font = new Font("Segoe UI", 10);
            txtBuscar.Size = new Size(200, 28);
            txtBuscar.Location = new Point(10, 30);
            panelBuscar.Controls.Add(txtBuscar);

            btnBuscar = new Button();
            btnBuscar.Text = "🔍 Buscar";
            btnBuscar.Size = new Size(100, 30);
            btnBuscar.Location = new Point(220, 29);
            btnBuscar.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnBuscar.BackColor = Color.FromArgb(0, 120, 215);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.Cursor = Cursors.Hand;
            btnBuscar.Click += BtnBuscar_Click;
            panelBuscar.Controls.Add(btnBuscar);

            // ── PANEL INFO CLIENTE ───────────────────────────────────
            Panel panelInfo = new Panel();
            panelInfo.BackColor = Color.White;
            panelInfo.Size = new Size(480, 100);
            panelInfo.Location = new Point(20, 140);
            panelInfo.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelInfo);

            CrearLabel(panelInfo, "Cliente:", 10, 10, out Label l1);
            CrearLabel(panelInfo, "Sueldo:", 10, 40, out Label l2);
            CrearLabel(panelInfo, "Garantía:", 250, 10, out Label l3);
            CrearLabel(panelInfo, "Máx. Préstamo:", 250, 40, out Label l4);

            lblNombre = new Label(); lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblNombre.ForeColor = Color.FromArgb(0, 120, 215);
            lblNombre.Location = new Point(70, 10); lblNombre.Text = "-";
            panelInfo.Controls.Add(lblNombre);

            lblSueldo = new Label(); lblSueldo.AutoSize = true;
            lblSueldo.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblSueldo.ForeColor = Color.FromArgb(0, 150, 136);
            lblSueldo.Location = new Point(70, 40); lblSueldo.Text = "-";
            panelInfo.Controls.Add(lblSueldo);

            lblGarantia = new Label(); lblGarantia.AutoSize = true;
            lblGarantia.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblGarantia.ForeColor = Color.FromArgb(0, 120, 215);
            lblGarantia.Location = new Point(320, 10); lblGarantia.Text = "-";
            panelInfo.Controls.Add(lblGarantia);

            lblMaxPrestamo = new Label(); lblMaxPrestamo.AutoSize = true;
            lblMaxPrestamo.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblMaxPrestamo.ForeColor = Color.FromArgb(180, 50, 50);
            lblMaxPrestamo.Location = new Point(340, 40); lblMaxPrestamo.Text = "-";
            panelInfo.Controls.Add(lblMaxPrestamo);

            // ── PANEL FORMULARIO PRÉSTAMO ────────────────────────────
            Panel panelForm = new Panel();
            panelForm.BackColor = Color.White;
            panelForm.Size = new Size(480, 260);
            panelForm.Location = new Point(20, 250);
            panelForm.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelForm);

            CrearCampo(panelForm, "Monto del Préstamo:", 10, 15, out lblMonto, out txtMonto);
            CrearCampo(panelForm, "Plazo en Meses:", 10, 75, out lblMeses, out txtMeses);

            // Resultados
            int ry = 135;
            CrearLabel(panelForm, "Tasa de Interés:", 10, ry, out lblTasaLbl);
            CrearLabel(panelForm, "Cuota Mensual:", 10, ry + 25, out lblCuotaLbl);
            CrearLabel(panelForm, "Interés Total:", 250, ry, out lblInteresLbl);
            CrearLabel(panelForm, "Monto Total:", 250, ry + 25, out lblTotalLbl);

            lblTasaResult = CrearResultado(panelForm, new Point(140, ry));
            lblCuotaResult = CrearResultado(panelForm, new Point(140, ry + 25));
            lblInteresResult = CrearResultado(panelForm, new Point(360, ry));
            lblTotalResult = CrearResultado(panelForm, new Point(360, ry + 25));

            // Botones
            btnCalcular = CrearBoton("🧮 Calcular", new Point(10, 200), Color.FromArgb(0, 150, 136));
            btnRegistrar = CrearBoton("💾 Registrar", new Point(170, 200), Color.FromArgb(0, 120, 215));
            btnAmortizacion = CrearBoton("📊 Tabla", new Point(330, 200), Color.FromArgb(255, 140, 0));

            panelForm.Controls.Add(btnCalcular);
            panelForm.Controls.Add(btnRegistrar);
            panelForm.Controls.Add(btnAmortizacion);

            btnCalcular.Click += BtnCalcular_Click;
            btnRegistrar.Click += BtnRegistrar_Click;
            btnAmortizacion.Click += BtnAmortizacion_Click;

            // ── DATAGRIDVIEW ─────────────────────────────────────────
            dgvPrestamos = new DataGridView();
            dgvPrestamos.Location = new Point(520, 60);
            dgvPrestamos.Size = new Size(555, 500);
            dgvPrestamos.BackgroundColor = Color.White;
            dgvPrestamos.BorderStyle = BorderStyle.FixedSingle;
            dgvPrestamos.RowHeadersVisible = false;
            dgvPrestamos.AllowUserToAddRows = false;
            dgvPrestamos.ReadOnly = true;
            dgvPrestamos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPrestamos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPrestamos.Font = new Font("Segoe UI", 9);
            dgvPrestamos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 60);
            dgvPrestamos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPrestamos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvPrestamos.EnableHeadersVisualStyles = false;
            dgvPrestamos.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 240, 255);
            this.Controls.Add(dgvPrestamos);
        }

        private void CrearLabel(Panel panel, string texto, int x, int y, out Label lbl)
        {
            lbl = new Label();
            lbl.Text = texto;
            lbl.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(30, 30, 60);
            lbl.AutoSize = true;
            lbl.Location = new Point(x, y);
            panel.Controls.Add(lbl);
        }

        private Label CrearResultado(Panel panel, Point ubicacion)
        {
            Label lbl = new Label();
            lbl.Text = "-";
            lbl.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(0, 120, 215);
            lbl.AutoSize = true;
            lbl.Location = ubicacion;
            panel.Controls.Add(lbl);
            return lbl;
        }

        private void CrearCampo(Panel panel, string etiqueta, int x, int y,
                                 out Label lbl, out TextBox txt)
        {
            lbl = new Label();
            lbl.Text = etiqueta;
            lbl.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(30, 30, 60);
            lbl.AutoSize = true;
            lbl.Location = new Point(x, y);
            panel.Controls.Add(lbl);

            txt = new TextBox();
            txt.Font = new Font("Segoe UI", 10);
            txt.Size = new Size(450, 28);
            txt.Location = new Point(x, y + 20);
            txt.BorderStyle = BorderStyle.FixedSingle;
            panel.Controls.Add(txt);
        }

        private Button CrearBoton(string texto, Point ubicacion, Color color)
        {
            Button btn = new Button();
            btn.Text = texto;
            btn.Size = new Size(140, 35);
            btn.Location = ubicacion;
            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        // ── EVENTOS ──────────────────────────────────────────────────

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscar.Text)) return;
            if (!int.TryParse(txtBuscar.Text, out int id))
            {
                MessageBox.Show("⚠️ Ingrese un ID válido.", "Aviso");
                return;
            }

            DataTable dt = datosCliente.BuscarPorId(id);
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("⚠️ Cliente no encontrado.", "Aviso");
                LimpiarInfoCliente();
                return;
            }

            DataRow fila = dt.Rows[0];
            clienteActual = new CE_Cliente
            {
                Id = Convert.ToInt32(fila["Id"]),
                NombreCompleto = fila["NombreCompleto"].ToString(),
                Sueldo = Convert.ToDecimal(fila["Sueldo"]),
                Garantia = fila["Garantia"].ToString()
            };

            lblNombre.Text = clienteActual.NombreCompleto;
            lblSueldo.Text = clienteActual.Sueldo.ToString("C");
            lblGarantia.Text = clienteActual.Garantia;
            lblMaxPrestamo.Text = (clienteActual.Sueldo * 4).ToString("C");

            dgvPrestamos.DataSource = datos.ObtenerPorCliente(clienteActual.Id);
        }

        private void BtnCalcular_Click(object sender, EventArgs e)
        {
            if (clienteActual == null)
            { MessageBox.Show("⚠️ Primero busca un cliente.", "Aviso"); return; }

            if (!decimal.TryParse(txtMonto.Text, out decimal monto) ||
                !int.TryParse(txtMeses.Text, out int meses))
            { MessageBox.Show("⚠️ Ingresa monto y meses válidos.", "Aviso"); return; }

            decimal tasa = negocio.ObtenerTasa(meses);
            decimal cuota = negocio.CalcularCuota(monto, tasa, meses);
            decimal interes = negocio.CalcularInteres(monto, tasa, meses);
            decimal total = negocio.CalcularMontoTotal(monto, tasa, meses);

            lblTasaResult.Text = $"{tasa * 100:F2}%";
            lblCuotaResult.Text = cuota.ToString("C");
            lblInteresResult.Text = interes.ToString("C");
            lblTotalResult.Text = total.ToString("C");
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            if (clienteActual == null)
            { MessageBox.Show("⚠️ Primero busca un cliente.", "Aviso"); return; }

            if (!decimal.TryParse(txtMonto.Text, out decimal monto) ||
                !int.TryParse(txtMeses.Text, out int meses))
            { MessageBox.Show("⚠️ Ingresa monto y meses válidos.", "Aviso"); return; }

            decimal fondoDisponible = 10_000_000m;
            string error = negocio.Validar(clienteActual, monto, meses, fondoDisponible);
            if (error != null)
            { MessageBox.Show(error, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            decimal tasa = negocio.ObtenerTasa(meses);
            decimal cuota = negocio.CalcularCuota(monto, tasa, meses);
            decimal interes = negocio.CalcularInteres(monto, tasa, meses);
            decimal total = negocio.CalcularMontoTotal(monto, tasa, meses);

            CE_Prestamo nuevo = new CE_Prestamo
            {
                ClienteId = clienteActual.Id,
                Monto = monto,
                TiempoMeses = meses,
                TasaInteres = tasa,
                InteresGenerado = interes,
                MontoTotal = total,
                SaldoRestante = total,
                FechaInicio = DateTime.Now,
                Estado = "Activo"
            };

            if (datos.Registrar(nuevo))
            {
                MessageBox.Show("✅ Préstamo registrado exitosamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvPrestamos.DataSource = datos.ObtenerPorCliente(clienteActual.Id);
                txtMonto.Clear();
                txtMeses.Clear();
                lblTasaResult.Text = lblCuotaResult.Text =
                lblInteresResult.Text = lblTotalResult.Text = "-";
            }
        }

        private void BtnAmortizacion_Click(object sender, EventArgs e)
        {
            if (dgvPrestamos.SelectedRows.Count == 0)
            { MessageBox.Show("⚠️ Seleccione un préstamo de la tabla.", "Aviso"); return; }

            var fila = dgvPrestamos.SelectedRows[0];
            decimal monto = Convert.ToDecimal(fila.Cells["Monto"].Value);
            decimal tasa = Convert.ToDecimal(fila.Cells["TasaInteres"].Value);
            int meses = Convert.ToInt32(fila.Cells["TiempoMeses"].Value);

            var tabla = negocio.GenerarAmortizacion(monto, tasa, meses);
            Form_Amortizacion fa = new Form_Amortizacion(tabla);
            fa.ShowDialog();
        }

        private void LimpiarInfoCliente()
        {
            clienteActual = null;
            lblNombre.Text = "-";
            lblSueldo.Text = "-";
            lblGarantia.Text = "-";
            lblMaxPrestamo.Text = "-";
            dgvPrestamos.DataSource = null;
        }
    }
}