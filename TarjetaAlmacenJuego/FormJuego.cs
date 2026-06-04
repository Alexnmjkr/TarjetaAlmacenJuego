using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace TarjetaAlmacenJuego
{
    public partial class FormJuego : Form
    {
        private List<MovimientoAlmacen> _movimientos;
        private int _movimientoActual = 0;
        private int _puntaje = 0;
        private int _errores = 0;
        private int _nivel;

        public FormJuego(int nivel)
        {
            InitializeComponent();
            _nivel = nivel;
            _movimientos = TarjetaAlmacenLogic.GenerarEjercicio(nivel);
            MostrarMovimiento();
        }

        private void MostrarMovimiento()
        {
            if (_movimientoActual >= _movimientos.Count)
            {
                MostrarResultadoFinal();
                return;
            }

            var mov = _movimientos[_movimientoActual];

            lblProgreso.Text = $"Movimiento {_movimientoActual + 1} de {_movimientos.Count}";
            lblPuntaje.Text = $"Puntaje: {_puntaje}";
            lblFecha.Text = mov.Fecha;
            lblConcepto.Text = mov.Concepto;

            if (mov.Tipo == TipoMovimiento.Entrada)
            {
                lblTipo.Text = "ENTRADA";
                lblTipo.ForeColor = Color.Green;
                lblPregunta.Text = "Calcula el valor de la ENTRADA (Cantidad x Precio):";
            }
            else
            {
                lblTipo.Text = "SALIDA";
                lblTipo.ForeColor = Color.Red;
                lblPregunta.Text = "Calcula el valor de la SALIDA (Cantidad x Precio):";
            }

            lblCantidad.Text = mov.Cantidad.ToString("N0") + " unidades";
            lblPrecio.Text = "$" + mov.PrecioUnitario.ToString("N2");
            lblCampoAnterior.Text = "Saldo anterior: " + ObtenerSaldoAnteriorUnidades() +
                                    " uds  /  $" + ObtenerSaldoAnteriorValor().ToString("N2");

            txtRespuestaValor.Clear();
            txtRespuestaSaldo.Clear();
            txtRespuestaValor.Focus();
            lblResultado.Text = "";
            lblDetalle.Text = "";
        }

        private double ObtenerSaldoAnteriorUnidades()
        {
            if (_movimientoActual == 0) return 0;
            return _movimientos[_movimientoActual - 1].SaldoUnidades;
        }

        private double ObtenerSaldoAnteriorValor()
        {
            if (_movimientoActual == 0) return 0;
            return _movimientos[_movimientoActual - 1].SaldoValor;
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtRespuestaValor.Text.Replace("$", "").Replace(",", ""), out double respValor))
            {
                MessageBox.Show("Ingresa un numero valido para el valor.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!double.TryParse(txtRespuestaSaldo.Text.Replace(",", ""), out double respSaldo))
            {
                MessageBox.Show("Ingresa un numero valido para el saldo.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var mov = _movimientos[_movimientoActual];
            double valorCorrecto = mov.Tipo == TipoMovimiento.Entrada ? mov.Entradas : mov.Salidas;
            double saldoCorrecto = mov.SaldoUnidades;

            bool valorOk = Math.Abs(respValor - valorCorrecto) < 0.01;
            bool saldoOk = Math.Abs(respSaldo - saldoCorrecto) < 0.01;

            if (valorOk && saldoOk)
            {
                _puntaje += 10;
                lblResultado.Text = "CORRECTO! +10 puntos";
                lblResultado.ForeColor = Color.Green;
            }
            else
            {
                _errores++;
                string msg = "Incorrecto.\n";
                if (!valorOk) msg += $"  Valor correcto: ${valorCorrecto:N2}\n";
                if (!saldoOk) msg += $"  Saldo correcto: {saldoCorrecto:N0} unidades";
                lblResultado.Text = msg;
                lblResultado.ForeColor = Color.Red;
            }

            lblDetalle.Text = $"Formula: {mov.Cantidad:N0} x ${mov.PrecioUnitario:N2} = ${(mov.Cantidad * mov.PrecioUnitario):N2}" +
                              $"   |   Saldo uds: {mov.SaldoUnidades:N0}   |   Saldo valor: ${mov.SaldoValor:N2}";

            lblPuntaje.Text = $"Puntaje: {_puntaje}";
            btnVerificar.Enabled = false;
            btnSiguiente.Enabled = true;
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            _movimientoActual++;
            btnVerificar.Enabled = true;
            btnSiguiente.Enabled = false;
            MostrarMovimiento();
        }

        private void MostrarResultadoFinal()
        {
            int total = _movimientos.Count * 10;
            string cal = _puntaje >= total * 0.9 ? "Excelente" :
                         _puntaje >= total * 0.7 ? "Bien" :
                         _puntaje >= total * 0.5 ? "Regular" : "Necesitas practicar";

            MessageBox.Show(
                $"JUEGO TERMINADO\n\n" +
                $"Nivel: {_nivel}\n" +
                $"Puntaje: {_puntaje} / {total}\n" +
                $"Errores: {_errores}\n\n" +
                $"Calificacion: {cal}",
                "Resultado Final",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            this.Close();
        }
    }
}