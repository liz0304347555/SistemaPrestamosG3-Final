using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaPrestamosG3
{
    public partial class Form_Cliente : Form
    {
        int clienteId;
        string nombreCliente;
        CD_Clientes datosCliente = new CD_Clientes();
        CD_Prestamos datosPrestamo = new CD_Prestamos();
        CN_Prestamos negocio = new CN_Prestamos();

        public Form_Cliente(int clienteId, string nombreCliente)
        {
            InitializeComponent();
            this.clienteId = clienteId;
            this.nombreCliente = nombreCliente;
            this.Text = "Portal del Cliente";
            this.BackColor = Color.FromArgb(240, 245, 255);
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            CrearInterfaz();
        }

        private void CrearInterfaz()
        {
            // ── TÍTULO ───────────────────────────────────────────────
            Label lblTitulo = new Label();
            lblTitulo.Text = $"👤 Bienvenido, {nombreCliente}";
            lblTitulo.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(30, 30, 60);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(20, 15);
            this.Controls.Add(lblTitulo);

            // ── BOTONES ──────────────────────────────────────────────
            Button btnVerInfo = CrearBoton("👤 Mi Información",
                new Point(20, 60), Color.FromArgb(0, 120, 215));
            Button btnEditarInfo = CrearBoton("✏️ Editar Información",
                new Point(220, 60), Color.FromArgb(0, 150, 136));
            Button btnVerPrestamos = CrearBoton("💰 Mis Préstamos",
                new Point(420, 60), Color.FromArgb(255, 140, 0));
            Button btnAmortizacion = CrearBoton("📊 Amortización",
                new Point(620, 60), Color.FromArgb(100, 50, 200));

            this.Controls.Add(btnVerInfo);
            this.Controls.Add(btnEditarInfo);
            this.Controls.Add(btnVerPrestamos);
            this.Controls.Add(btnAmortizacion);

            btnVerInfo.Click += BtnVerInfo_Click;
            btnEditarInfo.Click += BtnEditarInfo_Click;
            btnVerPrestamos.Click += BtnVerPrestamos_Click;
            btnAmortizacion.Click += BtnAmortizacion_Click;

            // ── DATAGRIDVIEW ─────────────────────────────────────────
            DataGridView dgv = new DataGridView();
            dgv.Name = "dgvCliente";
            dgv.Location = new Point(20, 130);
            dgv.Size = new Size(845, 420);
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.Font = new Font("Segoe UI", 9);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 60);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 240, 255);
            this.Controls.Add(dgv);

            // Cargar info por defecto
            BtnVerInfo_Click(null, null);
        }

        private Button CrearBoton(string texto, Point ubicacion, Color color)
        {
            Button btn = new Button();
            btn.Text = texto;
            btn.Size = new Size(170, 50);
            btn.Location = ubicacion;
            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        private DataGridView ObtenerDgv()
        {
            return (DataGridView)this.Controls["dgvCliente"];
        }

        private void BtnVerInfo_Click(object sender, EventArgs e)
        {
            DataTable dt = datosCliente.BuscarPorId(clienteId);
            if (dt.Rows.Count == 0) return;

            DataGridView dgv = ObtenerDgv();
            dgv.DataSource = null;
            dgv.Columns.Clear();
            dgv.Columns.Add("Campo", "Campo");
            dgv.Columns.Add("Valor", "Valor");

            DataRow c = dt.Rows[0];
            dgv.Rows.Add("Nombre Completo", c["NombreCompleto"]);
            dgv.Rows.Add("Correo", c["Correo"]);
            dgv.Rows.Add("Teléfono", c["Telefono"]);
            dgv.Rows.Add("Dirección", c["Direccion"]);
            dgv.Rows.Add("Garantía", c["Garantia"]);
            dgv.Rows.Add("Sueldo",
                Convert.ToDecimal(c["Sueldo"]).ToString("C"));
        }

        private void BtnEditarInfo_Click(object sender, EventArgs e)
        {
            DataTable dt = datosCliente.BuscarPorId(clienteId);
            if (dt.Rows.Count == 0) return;
            DataRow c = dt.Rows[0];

            // Formulario simple de edición
            Form fEditar = new Form();
            fEditar.Text = "Editar Mi Información";
            fEditar.Size = new Size(420, 380);
            fEditar.StartPosition = FormStartPosition.CenterScreen;
            fEditar.BackColor = Color.FromArgb(240, 245, 255);

            int y = 20;
            TextBox txtCorreo = AgregarCampoEdicion(fEditar, "Correo:", c["Correo"].ToString(), 20, y); y += 55;
            TextBox txtTelefono = AgregarCampoEdicion(fEditar, "Teléfono:", c["Telefono"].ToString(), 20, y); y += 55;
            TextBox txtDireccion = AgregarCampoEdicion(fEditar, "Dirección:", c["Direccion"].ToString(), 20, y); y += 55;

            Button btnGuardar = new Button();
            btnGuardar.Text = "💾 Guardar Cambios";
            btnGuardar.Size = new Size(360, 45);
            btnGuardar.Location = new Point(20, y + 10);
            btnGuardar.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnGuardar.BackColor = Color.FromArgb(0, 120, 215);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += (s, ev) =>
            {
                CE_Cliente cliente = new CE_Cliente
                {
                    Id = clienteId,
                    NombreCompleto = c["NombreCompleto"].ToString(),
                    Correo = txtCorreo.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Direccion = txtDireccion.Text.Trim(),
                    Garantia = c["Garantia"].ToString(),
                    Sueldo = Convert.ToDecimal(c["Sueldo"])
                };
                CD_Clientes datos = new CD_Clientes();
                if (datos.Actualizar(cliente))
                {
                    MessageBox.Show("✅ Información actualizada.", "Éxito");
                    fEditar.Close();
                    BtnVerInfo_Click(null, null);
                }
            };
            fEditar.Controls.Add(btnGuardar);
            fEditar.ShowDialog();
        }

        private TextBox AgregarCampoEdicion(Form f, string label,
                                             string valor, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = label;
            lbl.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lbl.AutoSize = true;
            lbl.Location = new Point(x, y);
            f.Controls.Add(lbl);

            TextBox txt = new TextBox();
            txt.Text = valor;
            txt.Font = new Font("Segoe UI", 10);
            txt.Size = new Size(360, 28);
            txt.Location = new Point(x, y + 20);
            f.Controls.Add(txt);
            return txt;
        }

        private void BtnVerPrestamos_Click(object sender, EventArgs e)
        {
            DataTable dt = datosPrestamo.ObtenerPorCliente(clienteId);
            ObtenerDgv().DataSource = dt;
        }

        private void BtnAmortizacion_Click(object sender, EventArgs e)
        {
            DataTable dt = datosPrestamo.ObtenerPorCliente(clienteId);
            if (dt.Rows.Count == 0)
            { MessageBox.Show("⚠️ No tienes préstamos activos.", "Aviso"); return; }

            DataRow fila = dt.Rows[0];
            decimal monto = Convert.ToDecimal(fila["Monto"]);
            decimal tasa = Convert.ToDecimal(fila["TasaInteres"]);
            int meses = Convert.ToInt32(fila["TiempoMeses"]);

            var tabla = negocio.GenerarAmortizacion(monto, tasa, meses);
            Form_Amortizacion fa = new Form_Amortizacion(tabla);
            fa.ShowDialog();
        }
    }
}