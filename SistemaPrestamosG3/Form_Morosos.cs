using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaPrestamosG3
{
    public partial class Form_Morosos : Form
    {
        CD_Clientes datosCliente = new CD_Clientes();

        Label lblTitulo;
        DataGridView dgvMorosos;

        public Form_Morosos()
        {
            InitializeComponent();
            this.Text = "Clientes Morosos";
            this.BackColor = Color.FromArgb(240, 245, 255);
            this.Size = new Size(900, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            CrearInterfaz();
        }

        private void CrearInterfaz()
        {
            // ── TÍTULO ───────────────────────────────────────────────
            lblTitulo = new Label();
            lblTitulo.Text = "⚠️ Clientes Morosos";
            lblTitulo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(180, 50, 50);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(20, 15);
            this.Controls.Add(lblTitulo);

            // ── INFO ─────────────────────────────────────────────────
            Label lblInfo = new Label();
            lblInfo.Text = "Clientes con 3 o más moras acumuladas";
            lblInfo.Font = new Font("Segoe UI", 10);
            lblInfo.ForeColor = Color.Gray;
            lblInfo.AutoSize = true;
            lblInfo.Location = new Point(20, 55);
            this.Controls.Add(lblInfo);

            // ── DATAGRIDVIEW ─────────────────────────────────────────
            dgvMorosos = new DataGridView();
            dgvMorosos.Location = new Point(20, 85);
            dgvMorosos.Size = new Size(845, 410);
            dgvMorosos.BackgroundColor = Color.White;
            dgvMorosos.BorderStyle = BorderStyle.FixedSingle;
            dgvMorosos.RowHeadersVisible = false;
            dgvMorosos.AllowUserToAddRows = false;
            dgvMorosos.ReadOnly = true;
            dgvMorosos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMorosos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMorosos.Font = new Font("Segoe UI", 9);
            dgvMorosos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(180, 50, 50);
            dgvMorosos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMorosos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvMorosos.EnableHeadersVisualStyles = false;
            dgvMorosos.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 235, 235);
            this.Controls.Add(dgvMorosos);

            CargarMorosos();
        }

        private void CargarMorosos()
        {
            try
            {
                CD_Moras datosMoras = new CD_Moras();
                DataTable dt = datosMoras.ListarMorosos();

                dgvMorosos.Columns.Clear();
                dgvMorosos.Columns.Add("Id", "ID");
                dgvMorosos.Columns.Add("Nombre", "Nombre Completo");
                dgvMorosos.Columns.Add("Correo", "Correo");
                dgvMorosos.Columns.Add("Telefono", "Teléfono");
                dgvMorosos.Columns.Add("Garantia", "Garantía");
                dgvMorosos.Columns.Add("TotalMoras", "Total Moras");
                dgvMorosos.Columns.Add("Estado", "Estado");

                foreach (DataRow fila in dt.Rows)
                {
                    dgvMorosos.Rows.Add(
                        fila["Id"],
                        fila["NombreCompleto"],
                        fila["Correo"],
                        fila["Telefono"],
                        fila["Garantia"],
                        fila["TotalMoras"],
                        "🚨 Moroso"
                    );
                }

                if (dgvMorosos.Rows.Count == 0)
                    MessageBox.Show("✅ No hay clientes morosos registrados.", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form_Morosos_Load(object sender, EventArgs e)
        {

        }
    }
}