using System;
using System.Data;
using System.Data.SqlClient;

namespace SistemaPrestamosG3
{
    public class CD_Usuarios : Conexion
    {
        public DataRow Login(string usuario, string contrasena)
        {
            try
            {
                Abrir();
                string sql = @"SELECT u.*, c.NombreCompleto 
                               FROM Usuarios u
                               LEFT JOIN Clientes c ON u.ClienteId = c.Id
                               WHERE u.Usuario = @Usuario 
                               AND u.Contrasena = @Contrasena";
                SqlCommand cmd = new SqlCommand(sql, conectar);
                cmd.Parameters.AddWithValue("@Usuario", usuario);
                cmd.Parameters.AddWithValue("@Contrasena", contrasena);
                SqlDataReader leer = cmd.ExecuteReader();
                DataTable tabla = new DataTable();
                tabla.Load(leer);
                if (tabla.Rows.Count > 0)
                    return tabla.Rows[0];
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al iniciar sesión: " + ex.Message);
            }
            finally { Cerrar(); }
        }
    }
}