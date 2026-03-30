using System;
using System.Collections.Generic;
using SistemaPrestamosG3.Capa_Entidades;

namespace SistemaPrestamosG3
{
    public class CN_Prestamos
    {
        // ── TASA ─────────────────────────────────────────────────────

        // Retorna la tasa anual según los meses
        public decimal ObtenerTasa(int meses)
        {
            if (meses <= 12)
                return 0.1325m;       // 13.25%
            else if (meses <= 24)
                return 0.15m;         // 15%
            else
                return 0.30m;         // 30%
        }

        // Tasa Efectiva Mensual (TEM)
        // Formula: TEM = (1 + TEA)^(1/12) - 1
        public decimal ObtenerTEM(decimal tasaAnual)
        {
            return (decimal)(Math.Pow((double)(1 + tasaAnual), 1.0 / 12) - 1);
        }

        // ── VALIDACIONES ─────────────────────────────────────────────

        public string Validar(CE_Cliente cliente, decimal monto,
                              int meses, decimal fondoDisponible)
        {
            if (string.IsNullOrWhiteSpace(cliente.Garantia))
                return "❌ El cliente no tiene garantía registrada.";

            if (monto <= 0)
                return "❌ El monto debe ser mayor a 0.";

            if (meses <= 0)
                return "❌ El plazo debe ser mayor a 0 meses.";

            if (monto > cliente.Sueldo * 4)
                return $"❌ El préstamo no puede superar 4 veces el sueldo.\n" +
                       $"Máximo permitido: {(cliente.Sueldo * 4):N2}";

            if (monto > fondoDisponible)
                return $"❌ Fondos insuficientes.\nDisponible: {fondoDisponible:N2}";

            return null; // Sin errores ✅
        }

        // ── CÁLCULOS ─────────────────────────────────────────────────

        // Cuota mensual - Sistema Francés con TEM
        public decimal CalcularCuota(decimal capital, decimal tasaAnual, int meses)
        {
            decimal tem = ObtenerTEM(tasaAnual);
            double factor = Math.Pow((double)(1 + tem), meses);
            decimal cuota = capital * (tem * (decimal)factor) / ((decimal)factor - 1);
            return Math.Round(cuota, 2);
        }

        // Interés total generado
        public decimal CalcularInteres(decimal capital, decimal tasaAnual, int meses)
        {
            decimal cuota = CalcularCuota(capital, tasaAnual, meses);
            return Math.Round((cuota * meses) - capital, 2);
        }

        // Monto total a pagar
        public decimal CalcularMontoTotal(decimal capital, decimal tasaAnual, int meses)
        {
            decimal cuota = CalcularCuota(capital, tasaAnual, meses);
            return Math.Round(cuota * meses, 2);
        }

        // ── TABLA DE AMORTIZACIÓN ─────────────────────────────────────

        public List<FilaAmortizacion> GenerarAmortizacion(decimal capital,
                                                          decimal tasaAnual, int meses)
        {
            var tabla = new List<FilaAmortizacion>();
            decimal saldo = capital;
            decimal tem = ObtenerTEM(tasaAnual);
            decimal cuota = CalcularCuota(capital, tasaAnual, meses);

            for (int mes = 1; mes <= meses; mes++)
            {
                decimal interesMes = Math.Round(saldo * tem, 2);
                decimal amortizacion = Math.Round(cuota - interesMes, 2);
                saldo = Math.Round(saldo - amortizacion, 2);

                tabla.Add(new FilaAmortizacion
                {
                    Mes = mes,
                    Cuota = cuota,
                    Interes = interesMes,
                    Amortizacion = amortizacion,
                    Saldo = saldo < 0 ? 0 : saldo
                });
            }
            return tabla;
        }
    }

    // ── CLASE AUXILIAR ────────────────────────────────────────────────

    public class FilaAmortizacion
    {
        public int Mes { get; set; }
        public decimal Cuota { get; set; }
        public decimal Interes { get; set; }
        public decimal Amortizacion { get; set; }
        public decimal Saldo { get; set; }
    }
}