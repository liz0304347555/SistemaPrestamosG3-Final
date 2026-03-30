using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using SistemaPrestamosG3;
namespace SistemaPrestamosG3
{
    public class CD_Clientes : Conexion
    {
        // Listar todos los clientes
        public DataTable ListarClientes()
        {
            DataTable tabla = new DataTable();
            try
            {
                Abrir();
                SqlCommand comando = new SqlCommand("SELECT * FROM Clientes", conectar);
                SqlDataReader leer = comando.ExecuteReader();
                tabla.Load(leer);
                return tabla;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar clientes: " + ex.Message);
            }
            finally
            {
                Cerrar();
            }
        }

        // Buscar cliente por ID
        public DataTable BuscarPorId(int id)
        {
            DataTable tabla = new DataTable();
            try
            {
                Abrir();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Clientes WHERE Id = @Id", conectar);
                cmd.Parameters.AddWithValue("@Id", id);
                SqlDataReader leer = cmd.ExecuteReader();
                tabla.Load(leer);
                return tabla;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar cliente: " + ex.Message);
            }
            finally { Cerrar(); }
        }

        // Registrar nuevo cliente
        public bool Registrar(CE_Cliente c)
        {
            try
            {
                Abrir();
                string sql = @"INSERT INTO Clientes 
                    (NombreCompleto, Correo, Telefono, Direccion, Garantia, Sueldo)
                    VALUES (@Nombre, @Correo, @Telefono, @Direccion, @Garantia, @Sueldo)";
                SqlCommand cmd = new SqlCommand(sql, conectar);
                cmd.Parameters.AddWithValue("@Nombre", c.NombreCompleto);
                cmd.Parameters.AddWithValue("@Correo", c.Correo);
                cmd.Parameters.AddWithValue("@Telefono", c.Telefono);
                cmd.Parameters.AddWithValue("@Direccion", c.Direccion);
                cmd.Parameters.AddWithValue("@Garantia", c.Garantia);
                cmd.Parameters.AddWithValue("@Sueldo", c.Sueldo);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al registrar cliente: " + ex.Message);
            }
            finally { Cerrar(); }
        }

        // Actualizar cliente
        public bool Actualizar(CE_Cliente c)
        {
            try
            {
                Abrir();
                string sql = @"UPDATE Clientes SET 
                    NombreCompleto = @Nombre,
                    Correo = @Correo,
                    Telefono = @Telefono,
                    Direccion = @Direccion,
                    Garantia = @Garantia,
                    Sueldo = @Sueldo
                    WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(sql, conectar);
                cmd.Parameters.AddWithValue("@Nombre", c.NombreCompleto);
                cmd.Parameters.AddWithValue("@Correo", c.Correo);
                cmd.Parameters.AddWithValue("@Telefono", c.Telefono);
                cmd.Parameters.AddWithValue("@Direccion", c.Direccion);
                cmd.Parameters.AddWithValue("@Garantia", c.Garantia);
                cmd.Parameters.AddWithValue("@Sueldo", c.Sueldo);
                cmd.Parameters.AddWithValue("@Id", c.Id);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar cliente: " + ex.Message);
            }
            finally { Cerrar(); }
        }
    }
}