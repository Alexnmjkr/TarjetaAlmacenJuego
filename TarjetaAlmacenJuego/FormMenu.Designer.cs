namespace TarjetaAlmacenJuego
{
    partial class FormMenu
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.GroupBox grpNivel;
        private System.Windows.Forms.RadioButton rbNivel1;
        private System.Windows.Forms.RadioButton rbNivel2;
        private System.Windows.Forms.RadioButton rbNivel3;
        private System.Windows.Forms.Button btnJugar;
        private System.Windows.Forms.Button btnVerEjemplo;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Label lblInstrucciones;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.grpNivel = new System.Windows.Forms.GroupBox();
            this.rbNivel1 = new System.Windows.Forms.RadioButton();
            this.rbNivel2 = new System.Windows.Forms.RadioButton();
            this.rbNivel3 = new System.Windows.Forms.RadioButton();
            this.btnJugar = new System.Windows.Forms.Button();
            this.btnVerEjemplo = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.lblInstrucciones = new System.Windows.Forms.Label();
            this.grpNivel.SuspendLayout();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitulo.Location = new System.Drawing.Point(50, 20);
            this.lblTitulo.Text = "Juego: Tarjeta de Almacen";

            // lblSubtitulo
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitulo.Location = new System.Drawing.Point(120, 65);
            this.lblSubtitulo.Text = "Aprende contabilidad de inventarios jugando";

            // lblInstrucciones
            this.lblInstrucciones.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblInstrucciones.Location = new System.Drawing.Point(30, 100);
            this.lblInstrucciones.Size = new System.Drawing.Size(500, 60);
            this.lblInstrucciones.Text =
                "INSTRUCCIONES: Se te mostraran movimientos de almacen.\r\n" +
                "Debes calcular el valor de Entradas, Salidas y Saldo correctamente.\r\n" +
                "Ganas puntos por cada respuesta correcta!";

            // grpNivel
            this.grpNivel.Controls.Add(this.rbNivel1);
            this.grpNivel.Controls.Add(this.rbNivel2);
            this.grpNivel.Controls.Add(this.rbNivel3);
            this.grpNivel.Location = new System.Drawing.Point(30, 175);
            this.grpNivel.Size = new System.Drawing.Size(500, 55);
            this.grpNivel.Text = "Selecciona el Nivel";

            // rbNivel1
            this.rbNivel1.AutoSize = true;
            this.rbNivel1.Checked = true;
            this.rbNivel1.Location = new System.Drawing.Point(20, 22);
            this.rbNivel1.Text = "Nivel 1 - Facil (5 movimientos)";

            // rbNivel2
            this.rbNivel2.AutoSize = true;
            this.rbNivel2.Location = new System.Drawing.Point(200, 22);
            this.rbNivel2.Text = "Nivel 2 - Medio (7 mov.)";

            // rbNivel3
            this.rbNivel3.AutoSize = true;
            this.rbNivel3.Location = new System.Drawing.Point(360, 22);
            this.rbNivel3.Text = "Nivel 3 - Dificil (10 mov.)";

            // btnJugar
            this.btnJugar.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnJugar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnJugar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnJugar.ForeColor = System.Drawing.Color.White;
            this.btnJugar.Location = new System.Drawing.Point(30, 250);
            this.btnJugar.Size = new System.Drawing.Size(150, 45);
            this.btnJugar.Text = "JUGAR";
            this.btnJugar.Click += new System.EventHandler(this.btnJugar_Click);

            // btnVerEjemplo
            this.btnVerEjemplo.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnVerEjemplo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerEjemplo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnVerEjemplo.ForeColor = System.Drawing.Color.White;
            this.btnVerEjemplo.Location = new System.Drawing.Point(200, 250);
            this.btnVerEjemplo.Size = new System.Drawing.Size(160, 45);
            this.btnVerEjemplo.Text = "VER EJEMPLO";
            this.btnVerEjemplo.Click += new System.EventHandler(this.btnVerEjemplo_Click);

            // btnSalir
            this.btnSalir.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSalir.ForeColor = System.Drawing.Color.White;
            this.btnSalir.Location = new System.Drawing.Point(380, 250);
            this.btnSalir.Size = new System.Drawing.Size(150, 45);
            this.btnSalir.Text = "SALIR";
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);

            // FormMenu
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(564, 320);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblSubtitulo);
            this.Controls.Add(this.lblInstrucciones);
            this.Controls.Add(this.grpNivel);
            this.Controls.Add(this.btnJugar);
            this.Controls.Add(this.btnVerEjemplo);
            this.Controls.Add(this.btnSalir);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tarjeta de Almacen - Menu Principal";
            this.grpNivel.ResumeLayout(false);
            this.grpNivel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}