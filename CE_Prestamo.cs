using System;

namespace SistemaPrestamosG3
{
    public class CE_Prestamo
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public decimal Monto { get; set; }
        public int TiempoMeses { get; set; }
        public decimal TasaInteres { get; set; }
        public decimal InteresGenerado { get; set; }
        public decimal MontoTotal { get; set; }
        public decimal SaldoRestante { get; set; }
        public DateTime FechaInicio { get; set; }
        public string Estado { get; set; }
    }
}