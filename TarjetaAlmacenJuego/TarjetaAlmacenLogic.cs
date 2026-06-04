using System.Collections.Generic;

namespace TarjetaAlmacenJuego
{
    public class TarjetaAlmacenLogic
    {
        public static List<MovimientoAlmacen> GenerarEjercicio(int nivel)
        {
            var movimientos = new List<MovimientoAlmacen>();
            double saldoUnidades = 0;
            double saldoValor = 0;

            var datos = ObtenerDatosPorNivel(nivel);

            for (int i = 0; i < datos.Count; i++)
            {
                var d = datos[i];
                var mov = new MovimientoAlmacen
                {
                    Numero = i + 1,
                    Fecha = d.fecha,
                    Concepto = d.concepto,
                    Tipo = d.tipo,
                    Cantidad = d.cantidad,
                    PrecioUnitario = d.precio
                };

                if (d.tipo == TipoMovimiento.Entrada)
                {
                    mov.Entradas = d.cantidad * d.precio;
                    mov.Salidas = 0;
                    saldoUnidades += d.cantidad;
                    saldoValor += mov.Entradas;
                }
                else
                {
                    mov.Entradas = 0;
                    mov.Salidas = d.cantidad * d.precio;
                    saldoUnidades -= d.cantidad;
                    saldoValor -= mov.Salidas;
                }

                mov.SaldoUnidades = saldoUnidades;
                mov.SaldoValor = saldoValor;
                movimientos.Add(mov);
            }

            return movimientos;
        }

        private static List<(string fecha, string concepto, TipoMovimiento tipo, double cantidad, double precio)>
            ObtenerDatosPorNivel(int nivel)
        {
            if (nivel == 1)
                return new List<(string, string, TipoMovimiento, double, double)>
                {
                    ("01/Ene", "Compra inicial",    TipoMovimiento.Entrada, 100, 10.00),
                    ("05/Ene", "Compra adicional",  TipoMovimiento.Entrada,  50, 12.00),
                    ("10/Ene", "Venta al cliente",  TipoMovimiento.Salida,   80, 11.00),
                    ("15/Ene", "Nueva compra",      TipoMovimiento.Entrada, 200, 10.50),
                    ("20/Ene", "Venta mayorista",   TipoMovimiento.Salida,  100, 11.50),
                };

            if (nivel == 2)
                return new List<(string, string, TipoMovimiento, double, double)>
                {
                    ("02/Feb", "Inventario inicial", TipoMovimiento.Entrada, 500,  5.00),
                    ("06/Feb", "Compra proveedor A", TipoMovimiento.Entrada, 300,  5.50),
                    ("08/Feb", "Venta factura 001",  TipoMovimiento.Salida,  200,  5.25),
                    ("12/Feb", "Devolución cliente", TipoMovimiento.Entrada,  50,  5.25),
                    ("14/Feb", "Venta factura 002",  TipoMovimiento.Salida,  400,  5.40),
                    ("18/Feb", "Compra proveedor B", TipoMovimiento.Entrada, 600,  5.60),
                    ("25/Feb", "Venta factura 003",  TipoMovimiento.Salida,  700,  5.50),
                };

            return new List<(string, string, TipoMovimiento, double, double)>
            {
                ("01/Mar", "Saldo inicial",         TipoMovimiento.Entrada, 1000, 20.00),
                ("03/Mar", "Compra orden #101",     TipoMovimiento.Entrada,  500, 21.00),
                ("05/Mar", "Venta factura A-001",   TipoMovimiento.Salida,   600, 20.50),
                ("07/Mar", "Ajuste por merma",      TipoMovimiento.Salida,    50, 20.50),
                ("10/Mar", "Compra orden #102",     TipoMovimiento.Entrada,  800, 22.00),
                ("12/Mar", "Devolución prov. #101", TipoMovimiento.Salida,   100, 21.00),
                ("15/Mar", "Venta factura A-002",   TipoMovimiento.Salida,   900, 21.50),
                ("20/Mar", "Compra orden #103",     TipoMovimiento.Entrada,  700, 22.50),
                ("25/Mar", "Venta factura A-003",   TipoMovimiento.Salida,   600, 22.00),
                ("30/Mar", "Cierre de mes",         TipoMovimiento.Salida,   200, 22.00),
            };
        }
    }
}