using System;
using System.Windows.Forms;

namespace SistemaPrestamosG3
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Form_Login login = new Form_Login();
            if (login.ShowDialog() == DialogResult.OK)
            {
                if (login.RolUsuario == "Admin")
                {
                    Application.Run(new Form1());
                }
                else
                {
                    Application.Run(new Form_Cliente(
                        login.ClienteId,
                        login.NombreUsuario));
                }
            }
        }
    }
}