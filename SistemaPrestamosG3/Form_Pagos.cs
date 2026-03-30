using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaPrestamosG3
{
    public partial class Form_Pagos : Form
    {
        CD_Prestamos datosPrestamo = new CD_Prestamos();
        CD_Clientes datosCliente = new CD_Clientes();
        CN_Prestamos negocio = new CN_Prestamos();
        CE_Prestamo prestamoActual = null;

        Label lblTitulo, lblBuscar, lblNombre,
              lblMontoAnt, lblMontoAntVal,
              lblInteresPagar, lblInteresPagarVal,
              lblNuevoMonto, lblNuevoMontoVal,
              lblCuota, lblCuotaVal,
              lblMesesRestantes, lblMesesRestantesVal,
              lblTotalIntereses, lblTotalInteresesVal,
              lblTasa, lblTasaVal,
              lblMora, lblMoraVal;

        private void Form_Pagos_Load(object sender, EventArgs e)
        {

        }

        TextBox txtBuscarCliente;
        Button btnBuscar, btnPagar;
        DataGridView dgvPrestamos;

        public Form_Pagos()
        {
            InitializeComponent();
            this.Text = "Formulario de Pagos";
            this.BackColor = Color.FromArgb(240, 245, 255);
            this.Size = new Size(1100, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            CrearInterfaz();
        }

        private void CrearInterfaz()
        {
            // ── TÍTULO ───────────────────────────────────────────────
            lblTitulo = new Label();
            lblTitulo.Text = "💳 Formulario de Pagos";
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

            txtBuscarCliente = new TextBox();
            txtBuscarCliente.Font = new Font("Segoe UI", 10);
            txtBuscarCliente.Size = new Size(200, 28);
            txtBuscarCliente.Location = new Point(10, 30);
            panelBuscar.Controls.Add(txtBuscarCliente);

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

            // ── PANEL INFO PAGO ──────────────────────────────────────
            Panel panelInfo = new Panel();
            panelInfo.BackColor = Color.White;
            panelInfo.Size = new Size(480, 360);
            panelInfo.Location = new Point(20, 140);
            panelInfo.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelInfo);

            // Cliente
            lblNombre = new Label();
            lblNombre.Text = "Cliente: -";
            lblNombre.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblNombre.ForeColor = Color.FromArgb(0, 120, 215);
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(10, 10);
            panelInfo.Controls.Add(lblNombre);

            // Campos de pago
            int y = 45, sep = 35;
            CrearFilaPago(panelInfo, "Monto Anterior:", y, out lblMontoAnt, out lblMontoAntVal); y += sep;
            CrearFilaPago(panelInfo, "Interés a Pagar:", y, out lblInteresPagar, out lblInteresPagarVal); y += sep;
            CrearFilaPago(panelInfo, "Nuevo Monto a Deber:", y, out lblNuevoMonto, out lblNuevoMontoVal); y += sep;
            CrearFilaPago(panelInfo, "Cuota:", y, out lblCuota, out lblCuotaVal); y += sep;
            CrearFilaPago(panelInfo, "Meses Restantes:", y, out lblMesesRestantes, out lblMesesRestantesVal); y += sep;
            CrearFilaPago(panelInfo, "Total Acum. Intereses:", y, out lblTotalIntereses, out lblTotalInteresesVal); y += sep;
            CrearFilaPago(panelInfo, "Tasa del Préstamo:", y, out lblTasa, out lblTasaVal); y += sep;
            CrearFilaPago(panelInfo, "Mora (si aplica):", y, out lblMora, out lblMoraVal);

            // Botón Pagar
            btnPagar = new Button();
            btnPagar.Text = "💰 Registrar Pago";
            btnPagar.Size = new Size(200, 40);
            btnPagar.Location = new Point(140, 310);
            btnPagar.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnPagar.BackColor = Color.FromArgb(0, 150, 136);
            btnPagar.ForeColor = Color.White;
            btnPagar.FlatStyle = FlatStyle.Flat;
            btnPagar.FlatAppearance.BorderSize = 0;
            btnPagar.Cursor = Cursors.Hand;
            btnPagar.Click += BtnPagar_Click;
            panelInfo.Controls.Add(btnPagar);

            // ── DATAGRIDVIEW PRÉSTAMOS ───────────────────────────────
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
            dgvPrestamos.CellClick += DgvPrestamos_CellClick;
            this.Controls.Add(dgvPrestamos);
        }

        private void CrearFilaPago(Panel panel, string etiqueta, int y,
                                    out Label lbl, out Label val)
        {
            lbl = new Label();
            lbl.Text = etiqueta;
            lbl.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(30, 30, 60);
            lbl.AutoSize = true;
            lbl.Location = new Point(10, y);
            panel.Controls.Add(lbl);

            val = new Label();
            val.Text = "-";
            val.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            val.ForeColor = Color.FromArgb(0, 120, 215);
            val.AutoSize = true;
            val.Location = new Point(220, y);
            panel.Controls.Add(val);
        }

        // ── EVENTOS ──────────────────────────────────────────────────

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBuscarCliente.Text, out int id))
            {
                MessageBox.Show("⚠️ Ingrese un ID válido.", "Aviso");
                return;
            }

            DataTable dt = datosPrestamo.ObtenerPorCliente(id);
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("⚠️ No se encontraron préstamos para este cliente.", "Aviso");
                return;
            }

            DataTable dtCliente = datosCliente.BuscarPorId(id);
            if (dtCliente.Rows.Count > 0)
                lblNombre.Text = "Cliente: " + dtCliente.Rows[0]["NombreCompleto"].ToString();

            dgvPrestamos.DataSource = dt;
        }

        private void DgvPrestamos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var fila = dgvPrestamos.Rows[e.RowIndex];

            prestamoActual = new CE_Prestamo
            {
                Id = Convert.ToInt32(fila.Cells["Id"].Value),
                ClienteId = Convert.ToInt32(fila.Cells["ClienteId"].Value),
                Monto = Convert.ToDecimal(fila.Cells["Monto"].Value),
                TiempoMeses = Convert.ToInt32(fila.Cells["TiempoMeses"].Value),
                TasaInteres = Convert.ToDecimal(fila.Cells["TasaInteres"].Value),
                InteresGenerado = Convert.ToDecimal(fila.Cells["InteresGenerado"].Value),
                MontoTotal = Convert.ToDecimal(fila.Cells["MontoTotal"].Value),
                SaldoRestante = Convert.ToDecimal(fila.Cells["SaldoRestante"].Value),
                Estado = fila.Cells["Estado"].Value.ToString()
            };

            CargarInfoPago();
        }

        private void CargarInfoPago()
        {
            if (prestamoActual == null) return;

            decimal tem = negocio.ObtenerTEM(prestamoActual.TasaInteres);
            decimal cuota = negocio.CalcularCuota(prestamoActual.Monto,
                                    prestamoActual.TasaInteres, prestamoActual.TiempoMeses);
            decimal interesMes = Math.Round(prestamoActual.SaldoRestante * tem, 2);
            decimal nuevoSaldo = Math.Round(prestamoActual.SaldoRestante - (cuota - interesMes), 2);
            decimal mora = Math.Round(cuota * 0.10m, 2);

            // Calcular meses restantes
            int mesesPagados = 0;
            decimal saldoTemp = prestamoActual.Monto;
            decimal tem2 = negocio.ObtenerTEM(prestamoActual.TasaInteres);
            while (saldoTemp > 0 && mesesPagados < prestamoActual.TiempoMeses)
            {
                decimal intTemp = Math.Round(saldoTemp * tem2, 2);
                saldoTemp = Math.Round(saldoTemp - (cuota - intTemp), 2);
                if (saldoTemp <= prestamoActual.SaldoRestante) break;
                mesesPagados++;
            }
            int mesesRestantes = prestamoActual.TiempoMeses - mesesPagados;

            // Mostrar valores
            lblMontoAntVal.Text = prestamoActual.SaldoRestante.ToString("C");
            lblInteresPagarVal.Text = interesMes.ToString("C");
            lblNuevoMontoVal.Text = (nuevoSaldo < 0 ? 0 : nuevoSaldo).ToString("C");
            lblCuotaVal.Text = cuota.ToString("C");
            lblMesesRestantesVal.Text = mesesRestantes.ToString();
            lblTotalInteresesVal.Text = prestamoActual.InteresGenerado.ToString("C");
            lblTasaVal.Text = $"{prestamoActual.TasaInteres * 100:F2}%";
            lblMoraVal.Text = mora.ToString("C");
            lblMoraVal.ForeColor = Color.FromArgb(180, 50, 50);
        }

        private void BtnPagar_Click(object sender, EventArgs e)
        {
            if (prestamoActual == null)
            {
                MessageBox.Show("⚠️ Seleccione un préstamo de la tabla.", "Aviso");
                return;
            }

            if (prestamoActual.Estado == "Pagado")
            {
                MessageBox.Show("✅ Este préstamo ya está pagado.", "Aviso");
                return;
            }

            // Preguntar si pagó o no pagó
            DialogResult resultado = MessageBox.Show(
                "¿El cliente realizó el pago de esta cuota?",
                "Registrar Pago",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            decimal cuota = negocio.CalcularCuota(prestamoActual.Monto,
                                    prestamoActual.TasaInteres, prestamoActual.TiempoMeses);
            decimal tem = negocio.ObtenerTEM(prestamoActual.TasaInteres);
            decimal interesMes = Math.Round(prestamoActual.SaldoRestante * tem, 2);
            decimal nuevoSaldo = Math.Round(prestamoActual.SaldoRestante - (cuota - interesMes), 2);
            decimal mora = Math.Round(cuota * 0.10m, 2);

            CD_Moras datosMoras = new CD_Moras();

            if (resultado == DialogResult.Yes)
            {
                // ── PAGÓ ─────────────────────────────────────────────────
                MessageBox.Show(
                    $"✅ Pago registrado exitosamente!\n\n" +
                    $"Cuota pagada:  {cuota:C}\n" +
                    $"Interés:       {interesMes:C}\n" +
                    $"Nuevo saldo:   {(nuevoSaldo < 0 ? 0 : nuevoSaldo):C}",
                    "Pago Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                // ── NO PAGÓ - Registrar mora ──────────────────────────────
                try
                {
                    // Calcular mes actual del préstamo
                    int mesMora = prestamoActual.TiempoMeses; // simplificado

                    datosMoras.Registrar(
                        prestamoActual.Id,
                        prestamoActual.ClienteId,
                        cuota,
                        mesMora);

                    // Verificar si tiene 3 o más moras
                    int totalMoras = datosMoras.ContarMorasCliente(prestamoActual.ClienteId);

                    if (totalMoras >= 3)
                    {
                        datosMoras.MarcarMoroso(prestamoActual.ClienteId);
                        MessageBox.Show(
                            $"⚠️ Mora registrada.\n\n" +
                            $"Monto mora: {mora:C}\n\n" +
                            $"🚨 ATENCIÓN: Este cliente acumula {totalMoras} moras\n" +
                            $"y ha sido marcado como MOROSO.",
                            "Cliente Moroso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show(
                            $"⚠️ Mora registrada.\n\n" +
                            $"Monto mora: {mora:C}\n" +
                            $"Total moras acumuladas: {totalMoras}/3",
                            "Mora Registrada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al registrar mora: " + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            // Recargar tabla
            DataTable dt = datosPrestamo.ObtenerPorCliente(prestamoActual.ClienteId);
            dgvPrestamos.DataSource = dt;
            prestamoActual = null;
            LimpiarInfoPago();
        }

        private void LimpiarInfoPago()
        {
            lblMontoAntVal.Text = "-";
            lblInteresPagarVal.Text = "-";
            lblNuevoMontoVal.Text = "-";
            lblCuotaVal.Text = "-";
            lblMesesRestantesVal.Text = "-";
            lblTotalInteresesVal.Text = "-";
            lblTasaVal.Text = "-";
            lblMoraVal.Text = "-";
        }
    }
}