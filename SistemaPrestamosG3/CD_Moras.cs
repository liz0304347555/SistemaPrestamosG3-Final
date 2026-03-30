using System;
using System.Data;
using System.Data.SqlClient;

namespace SistemaPrestamosG3
{
    public class CD_Moras : Conexion
    {
        // Registrar una mora
        public bool Registrar(int prestamoId, int clienteId,
                              decimal montoCuota, int mesMora)
        {
            try
            {
                Abrir();
                decimal montoMora = Math.Round(montoCuota * 0.10m, 2);
                string sql = @"INSERT INTO Moras 
                    (PrestamoId, ClienteId, FechaMora, MontoCuota, MontoMora, MesMora, Estado)
                    VALUES (@PrestamoId, @ClienteId, @Fecha, @MontoCuota, @MontoMora, @MesMora, 'Pendiente')";
                SqlCommand cmd = new SqlCommand(sql, conectar);
                cmd.Parameters.AddWithValue("@PrestamoId", prestamoId);
                cmd.Parameters.AddWithValue("@ClienteId", clienteId);
                cmd.Parameters.AddWithValue("@Fecha", DateTime.Now);
                cmd.Parameters.AddWithValue("@MontoCuota", montoCuota);
                cmd.Parameters.AddWithValue("@MontoMora", montoMora);
                cmd.Parameters.AddWithValue("@MesMora", mesMora);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al registrar mora: " + ex.Message);
            }
            finally { Cerrar(); }
        }

        // Contar moras de un cliente
        public int ContarMorasCliente(int clienteId)
        {
            try
            {
                Abrir();
                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Moras WHERE ClienteId = @ClienteId", conectar);
                cmd.Parameters.AddWithValue("@ClienteId", clienteId);
                return (int)cmd.ExecuteScalar();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al contar moras: " + ex.Message);
            }
            finally { Cerrar(); }
        }

        // Listar moras por cliente
        public DataTable ListarPorCliente(int clienteId)
        {
            DataTable tabla = new DataTable();
            try
            {
                Abrir();
                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Moras WHERE ClienteId = @ClienteId", conectar);
                cmd.Parameters.AddWithValue("@ClienteId", clienteId);
                SqlDataReader leer = cmd.ExecuteReader();
                tabla.Load(leer);
                return tabla;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar moras: " + ex.Message);
            }
            finally { Cerrar(); }
        }

        // Listar todos los clientes morosos (3 o más moras)
        public DataTable ListarMorosos()
        {
            DataTable tabla = new DataTable();
            try
            {
                Abrir();
                string sql = @"
                    SELECT c.Id, c.NombreCompleto, c.Correo, c.Telefono,
                           c.Garantia, COUNT(m.Id) as TotalMoras
                    FROM Clientes c
                    INNER JOIN Moras m ON c.Id = m.ClienteId
                    GROUP BY c.Id, c.NombreCompleto, c.Correo, 
                             c.Telefono, c.Garantia
                    HAVING COUNT(m.Id) >= 3";
                SqlCommand cmd = new SqlCommand(sql, conectar);
                SqlDataReader leer = cmd.ExecuteReader();
                tabla.Load(leer);
                return tabla;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar morosos: " + ex.Message);
            }
            finally { Cerrar(); }
        }

        // Reporte 4: Total moras por cliente
        public DataTable ReporteMorasPorCliente()
        {
            DataTable tabla = new DataTable();
            try
            {
                Abrir();
                string sql = @"
                    SELECT c.Id, c.NombreCompleto, 
                           COUNT(m.Id) as CantidadMoras,
                           SUM(m.MontoMora) as TotalMontoMoras,
                           CASE WHEN COUNT(m.Id) >= 3 
                                THEN 'Moroso' ELSE 'Normal' END as Estado
                    FROM Clientes c
                    LEFT JOIN Moras m ON c.Id = m.ClienteId
                    GROUP BY c.Id, c.NombreCompleto";
                SqlCommand cmd = new SqlCommand(sql, conectar);
                SqlDataReader leer = cmd.ExecuteReader();
                tabla.Load(leer);
                return tabla;
            }
            catch (Exception ex)
            {
                throw new Exception("Error: " + ex.Message);
            }
            finally { Cerrar(); }
        }

        // Marcar cliente como moroso
        public bool MarcarMoroso(int clienteId)
        {
            try
            {
                Abrir();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Clientes SET EsMoroso = 1 WHERE Id = @Id", conectar);
                cmd.Parameters.AddWithValue("@Id", clienteId);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error: " + ex.Message);
            }
            finally { Cerrar(); }
        }
    }
}