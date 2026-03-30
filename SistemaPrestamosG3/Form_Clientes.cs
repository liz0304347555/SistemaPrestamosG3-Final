using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;


namespace SistemaPrestamosG3
{
    public partial class Form_Clientes : Form
    {
        CN_Clientes negocio = new CN_Clientes();
        int idSeleccionado = 0;

        Label lblTitulo, lblNombre, lblCorreo, lblTelefono,
              lblDireccion, lblGarantia, lblSueldo;
        TextBox txtNombre, txtCorreo, txtTelefono,
                txtDireccion, txtGarantia, txtSueldo;
        Button btnNuevo, btnGuardar, btnEditar, btnLimpiar;

        private void Form_Clientes_Load(object sender, EventArgs e)
        {

        }

        DataGridView dgvClientes;

        public Form_Clientes()
        {
            InitializeComponent();
            this.Text = "Gestión de Clientes";
            this.BackColor = Color.FromArgb(240, 245, 255);
            this.Size = new Size(1000, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            CrearInterfaz();
        }

        private void CrearInterfaz()
        {
            lblTitulo = new Label();
            lblTitulo.Text = "👥 Gestión de Clientes";
            lblTitulo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(30, 30, 60);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new System.Drawing.Point(20, 15);
            this.Controls.Add(lblTitulo);

            Panel panelForm = new Panel();
            panelForm.BackColor = Color.White;
            panelForm.Size = new Size(380, 420);
            panelForm.Location = new System.Drawing.Point(20, 60);
            panelForm.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelForm);

            int x = 15, y = 15, sepY = 55;
            CrearCampo(panelForm, "Nombre Completo:", x, y, out lblNombre, out txtNombre); y += sepY;
            CrearCampo(panelForm, "Correo:", x, y, out lblCorreo, out txtCorreo); y += sepY;
            CrearCampo(panelForm, "Teléfono:", x, y, out lblTelefono, out txtTelefono); y += sepY;
            CrearCampo(panelForm, "Dirección:", x, y, out lblDireccion, out txtDireccion); y += sepY;
            CrearCampo(panelForm, "Garantía:", x, y, out lblGarantia, out txtGarantia); y += sepY;
            CrearCampo(panelForm, "Sueldo:", x, y, out lblSueldo, out txtSueldo);

            btnNuevo = CrearBoton("➕ Nuevo", new System.Drawing.Point(15, 350), Color.FromArgb(0, 150, 136));
            btnGuardar = CrearBoton("💾 Guardar", new System.Drawing.Point(115, 350), Color.FromArgb(0, 120, 215));
            btnEditar = CrearBoton("✏️ Editar", new System.Drawing.Point(215, 350), Color.FromArgb(255, 140, 0));
            btnLimpiar = CrearBoton("🗑️ Limpiar", new System.Drawing.Point(315, 350), Color.FromArgb(180, 50, 50));

            panelForm.Controls.Add(btnNuevo);
            panelForm.Controls.Add(btnGuardar);
            panelForm.Controls.Add(btnEditar);
            panelForm.Controls.Add(btnLimpiar);

            btnNuevo.Click += BtnNuevo_Click;
            btnGuardar.Click += BtnGuardar_Click;
            btnEditar.Click += BtnEditar_Click;
            btnLimpiar.Click += BtnLimpiar_Click;

            dgvClientes = new DataGridView();
            dgvClientes.Location = new System.Drawing.Point(420, 60);
            dgvClientes.Size = new Size(555, 420);
            dgvClientes.BackgroundColor = Color.White;
            dgvClientes.BorderStyle = BorderStyle.FixedSingle;
            dgvClientes.RowHeadersVisible = false;
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.ReadOnly = true;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.Font = new Font("Segoe UI", 9);
            dgvClientes.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 60);
            dgvClientes.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvClientes.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvClientes.EnableHeadersVisualStyles = false;
            dgvClientes.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 240, 255);
            dgvClientes.CellClick += DgvClientes_CellClick;
            this.Controls.Add(dgvClientes);

            CargarClientes();
        }

        private void CrearCampo(Panel panel, string etiqueta, int x, int y,
                                 out Label lbl, out TextBox txt)
        {
            lbl = new Label();
            lbl.Text = etiqueta;
            lbl.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(30, 30, 60);
            lbl.AutoSize = true;
            lbl.Location = new System.Drawing.Point(x, y);
            panel.Controls.Add(lbl);

            txt = new TextBox();
            txt.Font = new Font("Segoe UI", 10);
            txt.Size = new Size(340, 28);
            txt.Location = new System.Drawing.Point(x, y + 18);
            txt.BorderStyle = BorderStyle.FixedSingle;
            panel.Controls.Add(txt);
        }

        private Button CrearBoton(string texto, System.Drawing.Point ubicacion, Color color)
        {
            Button btn = new Button();
            btn.Text = texto;
            btn.Size = new Size(90, 35);
            btn.Location = ubicacion;
            btn.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        private void CargarClientes()
        {
            try
            {
                dgvClientes.DataSource = negocio.ListarClientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow fila = dgvClientes.Rows[e.RowIndex];
            idSeleccionado = Convert.ToInt32(fila.Cells["Id"].Value);
            txtNombre.Text = fila.Cells["NombreCompleto"].Value.ToString();
            txtCorreo.Text = fila.Cells["Correo"].Value.ToString();
            txtTelefono.Text = fila.Cells["Telefono"].Value.ToString();
            txtDireccion.Text = fila.Cells["Direccion"].Value.ToString();
            txtGarantia.Text = fila.Cells["Garantia"].Value.ToString();
            txtSueldo.Text = fila.Cells["Sueldo"].Value.ToString();
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            txtNombre.Focus();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (!Validar()) return;
            try
            {
                CE_Cliente c = new CE_Cliente
                {
                    NombreCompleto = txtNombre.Text.Trim(),
                    Correo = txtCorreo.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Direccion = txtDireccion.Text.Trim(),
                    Garantia = txtGarantia.Text.Trim(),
                    Sueldo = decimal.Parse(txtSueldo.Text.Trim())
                };
                if (negocio.Registrar(c))
                {
                    MessageBox.Show("✅ Cliente registrado exitosamente.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarClientes();
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("⚠️ Seleccione un cliente de la tabla.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Validar()) return;
            try
            {
                CE_Cliente c = new CE_Cliente
                {
                    Id = idSeleccionado,
                    NombreCompleto = txtNombre.Text.Trim(),
                    Correo = txtCorreo.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Direccion = txtDireccion.Text.Trim(),
                    Garantia = txtGarantia.Text.Trim(),
                    Sueldo = decimal.Parse(txtSueldo.Text.Trim())
                };
                if (negocio.Actualizar(c))
                {
                    MessageBox.Show("✅ Cliente actualizado exitosamente.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarClientes();
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            idSeleccionado = 0;
            txtNombre.Text = "";
            txtCorreo.Text = "";
            txtTelefono.Text = "";
            txtDireccion.Text = "";
            txtGarantia.Text = "";
            txtSueldo.Text = "";
        }

        private bool Validar()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            { MessageBox.Show("⚠️ El nombre es obligatorio.", "Aviso"); return false; }
            if (string.IsNullOrWhiteSpace(txtGarantia.Text))
            { MessageBox.Show("⚠️ La garantía es obligatoria.", "Aviso"); return false; }
            if (!decimal.TryParse(txtSueldo.Text, out _))
            { MessageBox.Show("⚠️ El sueldo debe ser un número.", "Aviso"); return false; }
            return true;
        }
    }
}