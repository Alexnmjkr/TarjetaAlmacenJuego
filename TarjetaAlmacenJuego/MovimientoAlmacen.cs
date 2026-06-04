namespace TarjetaAlmacenJuego
{
    public enum TipoMovimiento
    {
        Entrada,
        Salida
    }

    public class MovimientoAlmacen
    {
        public int Numero { get; set; }
        public string Fecha { get; set; }
        public string Concepto { get; set; }
        public TipoMovimiento Tipo { get; set; }
        public double Cantidad { get; set; }
        public double PrecioUnitario { get; set; }
        public double Entradas { get; set; }
        public double Salidas { get; set; }
        public double SaldoUnidades { get; set; }
        public double SaldoValor { get; set; }
    }
}