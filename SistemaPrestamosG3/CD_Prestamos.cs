using System;
using System.Data;
using System.Data.SqlClient;
using SistemaPrestamosG3;
namespace SistemaPrestamosG3
{
    public class CD_Prestamos : Conexion
    {
        // Registrar nuevo préstamo
        public bool Registrar(CE_Prestamo p)
        {
            try
            {
                Abrir();
                string sql = @"INSERT INTO Prestamos 
                    (ClienteId, Monto, TiempoMeses, TasaInteres, InteresGenerado, 
                     MontoTotal, SaldoRestante, FechaInicio, Estado)
                    VALUES (@ClienteId, @Monto, @TiempoMeses, @TasaInteres, @InteresGenerado,
                            @MontoTotal, @SaldoRestante, @FechaInicio, @Estado)";
                SqlCommand cmd = new SqlCommand(sql, conectar);
                cmd.Parameters.AddWithValue("@ClienteId", p.ClienteId);
                cmd.Parameters.AddWithValue("@Monto", p.Monto);
                cmd.Parameters.AddWithValue("@TiempoMeses", p.TiempoMeses);
                cmd.Parameters.AddWithValue("@TasaInteres", p.TasaInteres);
                cmd.Parameters.AddWithValue("@InteresGenerado", p.InteresGenerado);
                cmd.Parameters.AddWithValue("@MontoTotal", p.MontoTotal);
                cmd.Parameters.AddWithValue("@SaldoRestante", p.SaldoRestante);
                cmd.Parameters.AddWithValue("@FechaInicio", p.FechaInicio);
                cmd.Parameters.AddWithValue("@Estado", p.Estado);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al registrar préstamo: " + ex.Message);
            }
            finally { Cerrar(); }
        }

        // Obtener préstamos de un cliente
        public DataTable ObtenerPorCliente(int clienteId)
        {
            DataTable tabla = new DataTable();
            try
            {
                Abrir();
                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Prestamos WHERE ClienteId = @ClienteId", conectar);
                cmd.Parameters.AddWithValue("@ClienteId", clienteId);
                SqlDataReader leer = cmd.ExecuteReader();
                tabla.Load(leer);
                return tabla;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener préstamos: " + ex.Message);
            }
            finally { Cerrar(); }
        }

        // Obtener todos los préstamos (para reportes)
        public DataTable ObtenerTodos()
        {
            DataTable tabla = new DataTable();
            try
            {
                Abrir();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Prestamos", conectar);
                SqlDataReader leer = cmd.ExecuteReader();
                tabla.Load(leer);
                return tabla;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener préstamos: " + ex.Message);
            }
            finally { Cerrar(); }
        }
    }
}