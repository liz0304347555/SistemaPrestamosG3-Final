using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaPrestamosG3
{
    public partial class Form_Login : Form
    {
        CD_Usuarios datosUsuario = new CD_Usuarios();

        public string RolUsuario { get; private set; }
        public int ClienteId { get; private set; }
        public string NombreUsuario { get; private set; }

        Label lblTitulo, lblSubtitulo, lblUsuario, lblContrasena, lblError;
        TextBox txtUsuario, txtContrasena;
        Button btnEntrar;

        public Form_Login()
        {
            InitializeComponent();
            this.Text = "Sistema de Préstamos - Login";
            this.BackColor = Color.FromArgb(30, 30, 60);
            this.Size = new Size(450, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            CrearInterfaz();
        }

        private void CrearInterfaz()
        {
            // ── ÍCONO ────────────────────────────────────────────────
            lblTitulo = new Label();
            lblTitulo.Text = "🏦";
            lblTitulo.Font = new Font("Segoe UI", 40);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(185, 30);
            this.Controls.Add(lblTitulo);

            // ── TÍTULO ───────────────────────────────────────────────
            lblSubtitulo = new Label();
            lblSubtitulo.Text = "Sistema de Préstamos";
            lblSubtitulo.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblSubtitulo.ForeColor = Color.White;
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Location = new Point(95, 110);
            this.Controls.Add(lblSubtitulo);

            Label lblBienvenido = new Label();
            lblBienvenido.Text = "Inicie sesión para continuar";
            lblBienvenido.Font = new Font("Segoe UI", 10);
            lblBienvenido.ForeColor = Color.LightGray;
            lblBienvenido.AutoSize = true;
            lblBienvenido.Location = new Point(125, 145);
            this.Controls.Add(lblBienvenido);

            // ── PANEL FORMULARIO ─────────────────────────────────────
            Panel panel = new Panel();
            panel.BackColor = Color.White;
            panel.Size = new Size(370, 240);
            panel.Location = new Point(35, 185);
            panel.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panel);

            // Usuario
            lblUsuario = new Label();
            lblUsuario.Text = "Usuario:";
            lblUsuario.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblUsuario.ForeColor = Color.FromArgb(30, 30, 60);
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(20, 20);
            panel.Controls.Add(lblUsuario);

            txtUsuario = new TextBox();
            txtUsuario.Font = new Font("Segoe UI", 11);
            txtUsuario.Size = new Size(325, 30);
            txtUsuario.Location = new Point(20, 42);
            txtUsuario.BorderStyle = BorderStyle.FixedSingle;
            panel.Controls.Add(txtUsuario);

            // Contraseña
            lblContrasena = new Label();
            lblContrasena.Text = "Contraseña:";
            lblContrasena.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblContrasena.ForeColor = Color.FromArgb(30, 30, 60);
            lblContrasena.AutoSize = true;
            lblContrasena.Location = new Point(20, 85);
            panel.Controls.Add(lblContrasena);

            txtContrasena = new TextBox();
            txtContrasena.Font = new Font("Segoe UI", 11);
            txtContrasena.Size = new Size(325, 30);
            txtContrasena.Location = new Point(20, 107);
            txtContrasena.BorderStyle = BorderStyle.FixedSingle;
            txtContrasena.PasswordChar = '●';
            panel.Controls.Add(txtContrasena);

            // Error
            lblError = new Label();
            lblError.Text = "";
            lblError.Font = new Font("Segoe UI", 9);
            lblError.ForeColor = Color.Red;
            lblError.AutoSize = true;
            lblError.Location = new Point(20, 150);
            panel.Controls.Add(lblError);

            // Botón Entrar
            btnEntrar = new Button();
            btnEntrar.Text = "Iniciar Sesión";
            btnEntrar.Size = new Size(325, 45);
            btnEntrar.Location = new Point(20, 175);
            btnEntrar.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnEntrar.BackColor = Color.FromArgb(0, 120, 215);
            btnEntrar.ForeColor = Color.White;
            btnEntrar.FlatStyle = FlatStyle.Flat;
            btnEntrar.FlatAppearance.BorderSize = 0;
            btnEntrar.Cursor = Cursors.Hand;
            btnEntrar.Click += BtnEntrar_Click;
            panel.Controls.Add(btnEntrar);

            this.AcceptButton = btnEntrar;

            // ── CREDENCIALES DE PRUEBA ───────────────────────────────
            Panel panelInfo = new Panel();
            panelInfo.BackColor = Color.FromArgb(20, 20, 50);
            panelInfo.Size = new Size(370, 90);
            panelInfo.Location = new Point(35, 440);
            this.Controls.Add(panelInfo);

            Label lblTituloCred = new Label();
            lblTituloCred.Text = "🔑 Credenciales de prueba:";
            lblTituloCred.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            lblTituloCred.ForeColor = Color.Yellow;
            lblTituloCred.AutoSize = true;
            lblTituloCred.Location = new Point(10, 8);
            panelInfo.Controls.Add(lblTituloCred);

            Label lblCredenciales = new Label();
            lblCredenciales.Text = "👑 Admin:   usuario: admin        clave: admin123\n" +
                                         "👤 Cliente: usuario: juan.perez   clave: 1234";
            lblCredenciales.Font = new Font("Segoe UI", 8);
            lblCredenciales.ForeColor = Color.LightGray;
            lblCredenciales.AutoSize = true;
            lblCredenciales.Location = new Point(10, 30);
            panelInfo.Controls.Add(lblCredenciales);
        }

        private void BtnEntrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtContrasena.Text))
            {
                lblError.Text = "⚠️ Ingrese usuario y contraseña.";
                return;
            }

            try
            {
                DataRow usuario = datosUsuario.Login(
                    txtUsuario.Text.Trim(),
                    txtContrasena.Text.Trim());

                if (usuario == null)
                {
                    lblError.Text = "❌ Usuario o contraseña incorrectos.";
                    txtContrasena.Clear();
                    return;
                }

                RolUsuario = usuario["Rol"].ToString();
                ClienteId = usuario["ClienteId"] == DBNull.Value ?
                                0 : Convert.ToInt32(usuario["ClienteId"]);
                NombreUsuario = usuario["NombreCompleto"] == DBNull.Value ?
                                usuario["Usuario"].ToString() :
                                usuario["NombreCompleto"].ToString();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
            }
        }
    }
}