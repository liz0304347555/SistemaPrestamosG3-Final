using System.Data;
using SistemaPrestamosG3.Capa_Datos;
using SistemaPrestamosG3.Capa_Entidades;

namespace SistemaPrestamosG3
{
    public class CN_Clientes
    {
        private CD_Clientes datos = new CD_Clientes();

        public DataTable ListarClientes()
        {
            return datos.ListarClientes();
        }

        public DataTable BuscarPorId(int id)
        {
            return datos.BuscarPorId(id);
        }

        public bool Registrar(CE_Cliente c)
        {
            return datos.Registrar(c);
        }

        public bool Actualizar(CE_Cliente c)
        {
            return datos.Actualizar(c);
        }
    }
}