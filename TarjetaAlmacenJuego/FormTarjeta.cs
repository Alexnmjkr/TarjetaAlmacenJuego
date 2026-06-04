using System.Drawing;
using System.Windows.Forms;

namespace TarjetaAlmacenJuego
{
    public partial class FormTarjeta : Form
    {
        public FormTarjeta()
        {
            InitializeComponent();
            CargarTarjetaCompleta();
        }

        private void CargarTarjetaCompleta()
        {
            var movimientos = TarjetaAlmacenLogic.GenerarEjercicio(1);
            dgvTarjeta.Rows.Clear();

            foreach (var mov in movimientos)
            {
                int idx = dgvTarjeta.Rows.Add(
                    mov.Numero,
                    mov.Fecha,
                    mov.Concepto,
                    mov.Tipo == TipoMovimiento.Entrada ? mov.Entradas.ToString("N2") : "",
                    mov.Tipo == TipoMovimiento.Salida ? mov.Salidas.ToString("N2") : "",
                    mov.SaldoUnidades.ToString("N0"),
                    mov.SaldoValor.ToString("N2")
                );

                dgvTarjeta.Rows[idx].DefaultCellStyle.BackColor =
                    mov.Tipo == TipoMovimiento.Entrada
                    ? Color.FromArgb(220, 255, 220)
                    : Color.FromArgb(255, 220, 220);
            }
        }
    }
}