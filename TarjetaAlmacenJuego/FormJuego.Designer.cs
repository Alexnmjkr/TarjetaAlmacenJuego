namespace TarjetaAlmacenJuego
{
    partial class FormJuego
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblProgreso;
        private System.Windows.Forms.Label lblPuntaje;
        private System.Windows.Forms.GroupBox grpMovimiento;
        private System.Windows.Forms.Label lblFechaLabel, lblFecha;
        private System.Windows.Forms.Label lblConceptoLabel, lblConcepto;
        private System.Windows.Forms.Label lblTipoLabel, lblTipo;
        private System.Windows.Forms.Label lblCantidadLabel, lblCantidad;
        private System.Windows.Forms.Label lblPrecioLabel, lblPrecio;
        private System.Windows.Forms.Label lblCampoAnterior;
        private System.Windows.Forms.GroupBox grpRespuesta;
        private System.Windows.Forms.Label lblPregunta;
        private System.Windows.Forms.Label lblPregunta2;
        private System.Windows.Forms.Label lblValorLabel;
        private System.Windows.Forms.TextBox txtRespuestaValor;
        private System.Windows.Forms.Label lblSaldoLabel;
        private System.Windows.Forms.TextBox txtRespuestaSaldo;
        private System.Windows.Forms.Button btnVerificar;
        private System.Windows.Forms.Button btnSiguiente;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.Label lblDetalle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblProgreso = new System.Windows.Forms.Label();
            this.lblPuntaje = new System.Windows.Forms.Label();
            this.grpMovimiento = new System.Windows.Forms.GroupBox();
            this.lblFechaLabel = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblConceptoLabel = new System.Windows.Forms.Label();
            this.lblConcepto = new System.Windows.Forms.Label();
            this.lblTipoLabel = new System.Windows.Forms.Label();
            this.lblTipo = new System.Windows.Forms.Label();
            this.lblCantidadLabel = new System.Windows.Forms.Label();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.lblPrecioLabel = new System.Windows.Forms.Label();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.lblCampoAnterior = new System.Windows.Forms.Label();
            this.grpRespuesta = new System.Windows.Forms.GroupBox();
            this.lblPregunta = new System.Windows.Forms.Label();
            this.lblPregunta2 = new System.Windows.Forms.Label();
            this.lblValorLabel = new System.Windows.Forms.Label();
            this.txtRespuestaValor = new System.Windows.Forms.TextBox();
            this.lblSaldoLabel = new System.Windows.Forms.Label();
            this.txtRespuestaSaldo = new System.Windows.Forms.TextBox();
            this.btnVerificar = new System.Windows.Forms.Button();
            this.btnSiguiente = new System.Windows.Forms.Button();
            this.lblResultado = new System.Windows.Forms.Label();
            this.lblDetalle = new System.Windows.Forms.Label();
            this.grpMovimiento.SuspendLayout();
            this.grpRespuesta.SuspendLayout();
            this.SuspendLayout();

            // --- lblProgreso ---
            this.lblProgreso.AutoSize = true;
            this.lblProgreso.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblProgreso.Location = new System.Drawing.Point(15, 12);
            this.lblProgreso.Text = "Movimiento 1 de 5";

            // --- lblPuntaje ---
            this.lblPuntaje.AutoSize = true;
            this.lblPuntaje.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPuntaje.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblPuntaje.Location = new System.Drawing.Point(400, 12);
            this.lblPuntaje.Text = "⭐ Puntaje: 0";

            // --- grpMovimiento ---
            this.grpMovimiento.Location = new System.Drawing.Point(15, 40);
            this.grpMovimiento.Size = new System.Drawing.Size(540, 175);
            this.grpMovimiento.Text = "📦 Datos del Movimiento";
            this.grpMovimiento.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            int col1 = 10, col2 = 110, col3 = 280, col4 = 380;

            // Fecha
            this.lblFechaLabel.AutoSize = true; this.lblFechaLabel.Location = new System.Drawing.Point(col1, 25);
            this.lblFechaLabel.Text = "Fecha:"; this.lblFechaLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFecha.AutoSize = true; this.lblFecha.Location = new System.Drawing.Point(col2, 25);
            this.lblFecha.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFecha.ForeColor = System.Drawing.Color.DarkBlue;

            // Concepto
            this.lblConceptoLabel.AutoSize = true; this.lblConceptoLabel.Location = new System.Drawing.Point(col1, 55);
            this.lblConceptoLabel.Text = "Concepto:"; this.lblConceptoLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblConcepto.AutoSize = true; this.lblConcepto.Location = new System.Drawing.Point(col2, 55);
            this.lblConcepto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            // Tipo
            this.lblTipoLabel.AutoSize = true; this.lblTipoLabel.Location = new System.Drawing.Point(col1, 85);
            this.lblTipoLabel.Text = "Tipo:"; this.lblTipoLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTipo.AutoSize = true; this.lblTipo.Location = new System.Drawing.Point(col2, 85);
            this.lblTipo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            // Cantidad
            this.lblCantidadLabel.AutoSize = true; this.lblCantidadLabel.Location = new System.Drawing.Point(col3, 25);
            this.lblCantidadLabel.Text = "Cantidad:"; this.lblCantidadLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCantidad.AutoSize = true; this.lblCantidad.Location = new System.Drawing.Point(col4, 25);
            this.lblCantidad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            // Precio
            this.lblPrecioLabel.AutoSize = true; this.lblPrecioLabel.Location = new System.Drawing.Point(col3, 55);
            this.lblPrecioLabel.Text = "Precio Unit.:"; this.lblPrecioLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPrecio.AutoSize = true; this.lblPrecio.Location = new System.Drawing.Point(col4, 55);
            this.lblPrecio.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPrecio.ForeColor = System.Drawing.Color.DarkGreen;

            // Saldo anterior
            this.lblCampoAnterior.AutoSize = true;
            this.lblCampoAnterior.Location = new System.Drawing.Point(col1, 120);
            this.lblCampoAnterior.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblCampoAnterior.ForeColor = System.Drawing.Color.DimGray;
            this.lblCampoAnterior.Text = "Saldo anterior: 0 uds  /  $0.00";

            this.grpMovimiento.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblFechaLabel, lblFecha, lblConceptoLabel, lblConcepto,
                lblTipoLabel, lblTipo, lblCantidadLabel, lblCantidad,
                lblPrecioLabel, lblPrecio, lblCampoAnterior
            });

            // --- grpRespuesta ---
            this.grpRespuesta.Location = new System.Drawing.Point(15, 225);
            this.grpRespuesta.Size = new System.Drawing.Size(540, 135);
            this.grpRespuesta.Text = "✏️ Tu Respuesta";
            this.grpRespuesta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            this.lblPregunta.AutoSize = true; this.lblPregunta.Location = new System.Drawing.Point(10, 22);
            this.lblPregunta.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPregunta.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblPregunta.Text = "💡 ¿Cuánto es el valor?";

            this.lblPregunta2.AutoSize = true; this.lblPregunta2.Location = new System.Drawing.Point(10, 42);
            this.lblPregunta2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPregunta2.Text = "¿Saldo de unidades?";

            this.lblValorLabel.AutoSize = true; this.lblValorLabel.Location = new System.Drawing.Point(10, 75);
            this.lblValorLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblValorLabel.Text = "Valor ($):";
            this.txtRespuestaValor.Location = new System.Drawing.Point(80, 72);
            this.txtRespuestaValor.Size = new System.Drawing.Size(120, 22);
            this.txtRespuestaValor.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.lblSaldoLabel.AutoSize = true; this.lblSaldoLabel.Location = new System.Drawing.Point(230, 75);
            this.lblSaldoLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSaldoLabel.Text = "Saldo (uds):";
            this.txtRespuestaSaldo.Location = new System.Drawing.Point(320, 72);
            this.txtRespuestaSaldo.Size = new System.Drawing.Size(100, 22);
            this.txtRespuestaSaldo.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.grpRespuesta.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblPregunta, lblPregunta2, lblValorLabel, txtRespuestaValor, lblSaldoLabel, txtRespuestaSaldo
            });

            // --- btnVerificar ---
            this.btnVerificar.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnVerificar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerificar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnVerificar.ForeColor = System.Drawing.Color.White;
            this.btnVerificar.Location = new System.Drawing.Point(15, 370);
            this.btnVerificar.Size = new System.Drawing.Size(140, 38);
            this.btnVerificar.Text = "✔ VERIFICAR";
            this.btnVerificar.Click += new System.EventHandler(this.btnVerificar_Click);

            // --- btnSiguiente ---
            this.btnSiguiente.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnSiguiente.Enabled = false;
            this.btnSiguiente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSiguiente.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSiguiente.ForeColor = System.Drawing.Color.White;
            this.btnSiguiente.Location = new System.Drawing.Point(170, 370);
            this.btnSiguiente.Size = new System.Drawing.Size(140, 38);
            this.btnSiguiente.Text = "SIGUIENTE ▶";
            this.btnSiguiente.Click += new System.EventHandler(this.btnSiguiente_Click);

            // --- lblResultado ---
            this.lblResultado.Location = new System.Drawing.Point(15, 415);
            this.lblResultado.Size = new System.Drawing.Size(540, 25);
            this.lblResultado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            // --- lblDetalle ---
            this.lblDetalle.Location = new System.Drawing.Point(15, 440);
            this.lblDetalle.Size = new System.Drawing.Size(540, 40);
            this.lblDetalle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetalle.ForeColor = System.Drawing.Color.DimGray;

            // --- FormJuego ---
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(575, 490);
            this.Controls.Add(this.lblProgreso);
            this.Controls.Add(this.lblPuntaje);
            this.Controls.Add(this.grpMovimiento);
            this.Controls.Add(this.grpRespuesta);
            this.Controls.Add(this.btnVerificar);
            this.Controls.Add(this.btnSiguiente);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.lblDetalle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormJuego";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tarjeta de Almacén - Jugando";
            this.grpMovimiento.ResumeLayout(false);
            this.grpMovimiento.PerformLayout();
            this.grpRespuesta.ResumeLayout(false);
            this.grpRespuesta.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}