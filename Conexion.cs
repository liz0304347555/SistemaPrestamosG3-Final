using System;
using System.Data;
using System.Data.SqlClient;

namespace SistemaPrestamosG3
{
    public class Conexion
    {
        // Usamos @ para que reconozca la barra invertida "\" de tu servidor MSSQLSERVER02
        protected SqlConnection conectar = new SqlConnection(@"Server=localhost\MSSQLSERVER02;Database=ReporteGrupo3;Integrated Security=True");

        public void Abrir()
        {
            try
            {
                if (conectar.State == ConnectionState.Closed)
                    conectar.Open();
            }
            catch (Exception ex)
            {
                // Esto te avisará si algo falla al conectar
                throw new Exception("Error al conectar a SQL: " + ex.Message);
            }
        }

        public void Cerrar()
        {
            if (conectar.State == ConnectionState.Open)
                conectar.Close();
        }
    }
}