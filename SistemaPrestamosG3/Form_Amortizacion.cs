using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaPrestamosG3
{
    public partial class Form_Amortizacion : Form
    {
        public Form_Amortizacion(List<FilaAmortizacion> tabla)
        {
            InitializeComponent();
            this.Text = "Tabla de Amortización";
            this.BackColor = Color.FromArgb(240, 245, 255);
            this.Size = new Size(700, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            CrearInterfaz(tabla);
        }

        private void CrearInterfaz(List<FilaAmortizacion> tabla)
        {
            Label lblTitulo = new Label();
            lblTitulo.Text = "📊 Tabla de Amortización";
            lblTitulo.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(30, 30, 60);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(20, 15);
            this.Controls.Add(lblTitulo);

            DataGridView dgv = new DataGridView();
            dgv.Location = new Point(20, 60);
            dgv.Size = new Size(645, 390);
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.Font = new Font("Segoe UI", 9);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 60);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 240, 255);

            dgv.Columns.Add("Mes", "No. Cuota");
            dgv.Columns.Add("Cuota", "Cuota");
            dgv.Columns.Add("Interes", "Interés");
            dgv.Columns.Add("Amortizacion", "Amortización");
            dgv.Columns.Add("Saldo", "Saldo");

            foreach (var fila in tabla)
            {
                dgv.Rows.Add(
                    fila.Mes,
                    fila.Cuota.ToString("C"),
                    fila.Interes.ToString("C"),
                    fila.Amortizacion.ToString("C"),
                    fila.Saldo.ToString("C")
                );
            }

            this.Controls.Add(dgv);
        }
    }
}