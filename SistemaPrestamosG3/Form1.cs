using System;
using System.Windows.Forms;


namespace SistemaPrestamosG3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "Sistema de Préstamos - Menú Principal";
            this.BackColor = System.Drawing.Color.FromArgb(30, 30, 60);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new System.Drawing.Size(800, 500);
            CrearMenu();
        }

        private void CrearMenu()
        {
            // ── TÍTULO ───────────────────────────────────────────────
            Label lblTitulo = new Label();
            lblTitulo.Text = "🏦 Sistema de Préstamos";
            lblTitulo.Font = new System.Drawing.Font("Segoe UI", 22, System.Drawing.FontStyle.Bold);
            lblTitulo.ForeColor = System.Drawing.Color.White;
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new System.Drawing.Point(220, 40);
            this.Controls.Add(lblTitulo);

            Label lblSubtitulo = new Label();
            lblSubtitulo.Text = "Seleccione una opción";
            lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 11);
            lblSubtitulo.ForeColor = System.Drawing.Color.LightGray;
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Location = new System.Drawing.Point(310, 90);
            this.Controls.Add(lblSubtitulo);

            // ── BOTONES ──────────────────────────────────────────────
            CrearBoton("👥  Clientes", new System.Drawing.Point(80, 160), btnClientes_Click);
            CrearBoton("💰  Préstamos", new System.Drawing.Point(300, 160), btnPrestamos_Click);
            CrearBoton("💳  Pagos", new System.Drawing.Point(520, 160), btnPagos_Click);
            CrearBoton("📊  Reportes", new System.Drawing.Point(80, 290), btnReportes_Click);
            CrearBoton("⚠️  Morosos", new System.Drawing.Point(300, 290), btnMorosos_Click);
            CrearBoton("❌  Salir", new System.Drawing.Point(520, 290), btnSalir_Click);
        }

        private void CrearBoton(string texto, System.Drawing.Point ubicacion,
                                 EventHandler accion)
        {
            Button btn = new Button();
            btn.Text = texto;
            btn.Size = new System.Drawing.Size(180, 80);
            btn.Location = ubicacion;
            btn.Font = new System.Drawing.Font("Segoe UI", 11,
                                System.Drawing.FontStyle.Bold);
            btn.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            btn.ForeColor = System.Drawing.Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.Click += accion;

            // Efecto hover
            btn.MouseEnter += (s, e) =>
                ((Button)s).BackColor = System.Drawing.Color.FromArgb(0, 90, 170);
            btn.MouseLeave += (s, e) =>
                ((Button)s).BackColor = System.Drawing.Color.FromArgb(0, 120, 215);

            this.Controls.Add(btn);
        }

        // ── EVENTOS DE BOTONES ───────────────────────────────────────

        private void btnClientes_Click(object sender, EventArgs e)
        {
            Form_Clientes f = new Form_Clientes();
            f.ShowDialog();
        }

        private void btnPrestamos_Click(object sender, EventArgs e)
        {
            Form_Prestamos f = new Form_Prestamos();
            f.ShowDialog();
        }

        private void btnPagos_Click(object sender, EventArgs e)
        {
            Form_Pagos f = new Form_Pagos();
            f.ShowDialog();
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            Form_Reportes f = new Form_Reportes();
            f.ShowDialog();
        }

        private void btnMorosos_Click(object sender, EventArgs e)
        {
            Form_Morosos f = new Form_Morosos();
            f.ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea salir del sistema?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}