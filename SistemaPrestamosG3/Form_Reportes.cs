using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaPrestamosG3
{
    public partial class Form_Reportes : Form
    {
        CD_Clientes datosCliente = new CD_Clientes();
        CD_Prestamos datosPrestamo = new CD_Prestamos();
        CN_Prestamos negocio = new CN_Prestamos();

        Label lblTitulo;
        DataGridView dgvReporte;
        Button btnR1, btnR2, btnR3, btnR4, btnR5;
        TextBox txtClienteId;
        Label lblClienteId;

        public Form_Reportes()
        {
            InitializeComponent();
            this.Text = "Reportes del Sistema";
            this.BackColor = Color.FromArgb(240, 245, 255);
            this.Size = new Size(1100, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            CrearInterfaz();
        }

        private void CrearInterfaz()
        {
            // ── TÍTULO ───────────────────────────────────────────────
            lblTitulo = new Label();
            lblTitulo.Text = "📊 Reportes del Sistema";
            lblTitulo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(30, 30, 60);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(20, 15);
            this.Controls.Add(lblTitulo);

            // ── PANEL BOTONES ────────────────────────────────────────
            Panel panelBotones = new Panel();
            panelBotones.BackColor = Color.White;
            panelBotones.Size = new Size(250, 500);
            panelBotones.Location = new Point(20, 60);
            panelBotones.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelBotones);

            Label lblReportes = new Label();
            lblReportes.Text = "Seleccione un Reporte:";
            lblReportes.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblReportes.ForeColor = Color.FromArgb(30, 30, 60);
            lblReportes.AutoSize = true;
            lblReportes.Location = new Point(10, 15);
            panelBotones.Controls.Add(lblReportes);

            // Campo ID cliente para reporte 1 y 2
            lblClienteId = new Label();
            lblClienteId.Text = "ID Cliente (R1 y R2):";
            lblClienteId.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblClienteId.ForeColor = Color.FromArgb(30, 30, 60);
            lblClienteId.AutoSize = true;
            lblClienteId.Location = new Point(10, 45);
            panelBotones.Controls.Add(lblClienteId);

            txtClienteId = new TextBox();
            txtClienteId.Font = new Font("Segoe UI", 10);
            txtClienteId.Size = new Size(220, 28);
            txtClienteId.Location = new Point(10, 65);
            panelBotones.Controls.Add(txtClienteId);

            // Botones de reportes
            btnR1 = CrearBotonReporte("📋 R1 - Amortización", new Point(10, 110), Color.FromArgb(0, 120, 215));
            btnR2 = CrearBotonReporte("👤 R2 - Info Cliente", new Point(10, 165), Color.FromArgb(0, 150, 136));
            btnR3 = CrearBotonReporte("💰 R3 - Total Prestado", new Point(10, 220), Color.FromArgb(255, 140, 0));
            btnR4 = CrearBotonReporte("⚠️ R4 - Moras", new Point(10, 275), Color.FromArgb(180, 50, 50));
            btnR5 = CrearBotonReporte("🚫 R5 - Morosos", new Point(10, 330), Color.FromArgb(80, 30, 30));

            panelBotones.Controls.Add(btnR1);
            panelBotones.Controls.Add(btnR2);
            panelBotones.Controls.Add(btnR3);
            panelBotones.Controls.Add(btnR4);
            panelBotones.Controls.Add(btnR5);

            btnR1.Click += BtnR1_Click;
            btnR2.Click += BtnR2_Click;
            btnR3.Click += BtnR3_Click;
            btnR4.Click += BtnR4_Click;
            btnR5.Click += BtnR5_Click;

            // ── DATAGRIDVIEW ─────────────────────────────────────────
            dgvReporte = new DataGridView();
            dgvReporte.Location = new Point(290, 60);
            dgvReporte.Size = new Size(785, 500);
            dgvReporte.BackgroundColor = Color.White;
            dgvReporte.BorderStyle = BorderStyle.FixedSingle;
            dgvReporte.RowHeadersVisible = false;
            dgvReporte.AllowUserToAddRows = false;
            dgvReporte.ReadOnly = true;
            dgvReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReporte.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReporte.Font = new Font("Segoe UI", 9);
            dgvReporte.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 60);
            dgvReporte.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvReporte.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvReporte.EnableHeadersVisualStyles = false;
            dgvReporte.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 240, 255);
            this.Controls.Add(dgvReporte);
        }

        private Button CrearBotonReporte(string texto, Point ubicacion, Color color)
        {
            Button btn = new Button();
            btn.Text = texto;
            btn.Size = new Size(220, 40);
            btn.Location = ubicacion;
            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.MouseEnter += (s, e) => ((Button)s).BackColor =
                ControlPaint.Dark(((Button)s).BackColor, 0.1f);
            btn.MouseLeave += (s, e) => ((Button)s).BackColor = color;
            return btn;
        }

        // ── REPORTE 1: Tabla de Amortización ─────────────────────────
        private void BtnR1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtClienteId.Text, out int id))
            { MessageBox.Show("⚠️ Ingrese un ID de cliente válido.", "Aviso"); return; }

            DataTable dt = datosPrestamo.ObtenerPorCliente(id);
            if (dt.Rows.Count == 0)
            { MessageBox.Show("⚠️ No se encontraron préstamos.", "Aviso"); return; }

            // Tomar el primer préstamo activo
            DataRow fila = dt.Rows[0];
            decimal monto = Convert.ToDecimal(fila["Monto"]);
            decimal tasa = Convert.ToDecimal(fila["TasaInteres"]);
            int meses = Convert.ToInt32(fila["TiempoMeses"]);

            var tabla = negocio.GenerarAmortizacion(monto, tasa, meses);

            dgvReporte.DataSource = null;
            dgvReporte.Columns.Clear();
            dgvReporte.Columns.Add("Mes", "No. Cuota");
            dgvReporte.Columns.Add("Cuota", "Cuota");
            dgvReporte.Columns.Add("Interes", "Interés");
            dgvReporte.Columns.Add("Amortizacion", "Amortización");
            dgvReporte.Columns.Add("Saldo", "Saldo");

            foreach (var f in tabla)
            {
                dgvReporte.Rows.Add(
                    f.Mes,
                    f.Cuota.ToString("C"),
                    f.Interes.ToString("C"),
                    f.Amortizacion.ToString("C"),
                    f.Saldo.ToString("C")
                );
            }
        }

        private void Form_Reportes_Load(object sender, EventArgs e)
        {

        }

        // ── REPORTE 2: Info Detallada del Cliente ────────────────────
        private void BtnR2_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtClienteId.Text, out int id))
            { MessageBox.Show("⚠️ Ingrese un ID de cliente válido.", "Aviso"); return; }

            DataTable dt = datosCliente.BuscarPorId(id);
            if (dt.Rows.Count == 0)
            { MessageBox.Show("⚠️ Cliente no encontrado.", "Aviso"); return; }

            DataTable dtPrestamos = datosPrestamo.ObtenerPorCliente(id);

            dgvReporte.DataSource = null;
            dgvReporte.Columns.Clear();
            dgvReporte.Columns.Add("Campo", "Campo");
            dgvReporte.Columns.Add("Valor", "Valor");

            DataRow c = dt.Rows[0];
            dgvReporte.Rows.Add("ID", c["Id"]);
            dgvReporte.Rows.Add("Nombre Completo", c["NombreCompleto"]);
            dgvReporte.Rows.Add("Correo", c["Correo"]);
            dgvReporte.Rows.Add("Teléfono", c["Telefono"]);
            dgvReporte.Rows.Add("Dirección", c["Direccion"]);
            dgvReporte.Rows.Add("Garantía", c["Garantia"]);
            dgvReporte.Rows.Add("Sueldo",
                Convert.ToDecimal(c["Sueldo"]).ToString("C"));
            dgvReporte.Rows.Add("Máx. Préstamo",
                (Convert.ToDecimal(c["Sueldo"]) * 4).ToString("C"));
            dgvReporte.Rows.Add("── PRÉSTAMOS ──", "──────────────");
            dgvReporte.Rows.Add("Total Préstamos", dtPrestamos.Rows.Count);

            decimal totalDeuda = 0;
            foreach (DataRow p in dtPrestamos.Rows)
                totalDeuda += Convert.ToDecimal(p["SaldoRestante"]);
            dgvReporte.Rows.Add("Deuda Total", totalDeuda.ToString("C"));
        }

        // ── REPORTE 3: Total Prestado e Intereses ───────────────────
        private void BtnR3_Click(object sender, EventArgs e)
        {
            DataTable dt = datosPrestamo.ObtenerTodos();

            decimal totalPrestado = 0;
            decimal totalIntereses = 0;

            foreach (DataRow fila in dt.Rows)
            {
                totalPrestado += Convert.ToDecimal(fila["Monto"]);
                totalIntereses += Convert.ToDecimal(fila["InteresGenerado"]);
            }

            dgvReporte.DataSource = null;
            dgvReporte.Columns.Clear();
            dgvReporte.Columns.Add("Descripcion", "Descripción");
            dgvReporte.Columns.Add("Valor", "Valor");

            dgvReporte.Rows.Add("Total de Préstamos Otorgados", dt.Rows.Count);
            dgvReporte.Rows.Add("Total Dinero Prestado", totalPrestado.ToString("C"));
            dgvReporte.Rows.Add("Total Intereses Generados", totalIntereses.ToString("C"));
            dgvReporte.Rows.Add("Total a Recuperar",
                (totalPrestado + totalIntereses).ToString("C"));
            dgvReporte.Rows.Add("Fondo Base", "$10,000,000.00");
            dgvReporte.Rows.Add("Fondo Disponible",
                (10_000_000m - totalPrestado).ToString("C"));
        }

        // ── REPORTE 4: Moras por Cliente ─────────────────────────────
        private void BtnR4_Click(object sender, EventArgs e)
        {
            CD_Moras datosMoras = new CD_Moras();
            DataTable dt = datosMoras.ReporteMorasPorCliente();

            dgvReporte.DataSource = null;
            dgvReporte.Columns.Clear();
            dgvReporte.Columns.Add("Id", "ID");
            dgvReporte.Columns.Add("Cliente", "Cliente");
            dgvReporte.Columns.Add("CantidadMoras", "Cantidad Moras");
            dgvReporte.Columns.Add("TotalMonto", "Total Monto Moras");
            dgvReporte.Columns.Add("Estado", "Estado");

            foreach (DataRow fila in dt.Rows)
            {
                dgvReporte.Rows.Add(
                    fila["Id"],
                    fila["NombreCompleto"],
                    fila["CantidadMoras"],
                    (fila["TotalMontoMoras"] == DBNull.Value ? 0 : Convert.ToDecimal(fila["TotalMontoMoras"])).ToString("C"),
                    fila["Estado"]
                );
            }
        }

        private void BtnR5_Click(object sender, EventArgs e)
        {
            CD_Moras datosMoras = new CD_Moras();
            DataTable dt = datosMoras.ListarMorosos();

            dgvReporte.DataSource = null;
            dgvReporte.Columns.Clear();
            dgvReporte.Columns.Add("Id", "ID");
            dgvReporte.Columns.Add("Cliente", "Cliente");
            dgvReporte.Columns.Add("Correo", "Correo");
            dgvReporte.Columns.Add("Telefono", "Teléfono");
            dgvReporte.Columns.Add("TotalMoras", "Total Moras");

            foreach (DataRow fila in dt.Rows)
            {
                dgvReporte.Rows.Add(
                    fila["Id"],
                    fila["NombreCompleto"],
                    fila["Correo"],
                    fila["Telefono"],
                    fila["TotalMoras"]
                );
            }

            if (dgvReporte.Rows.Count == 0)
                MessageBox.Show("✅ No hay clientes morosos.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}