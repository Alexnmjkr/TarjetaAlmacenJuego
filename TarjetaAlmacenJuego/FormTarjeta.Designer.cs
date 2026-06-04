namespace TarjetaAlmacenJuego
{
    partial class FormTarjeta
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblExplicacion;
        private System.Windows.Forms.DataGridView dgvTarjeta;
        private System.Windows.Forms.Label lblLeyenda;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblExplicacion = new System.Windows.Forms.Label();
            this.dgvTarjeta = new System.Windows.Forms.DataGridView();
            this.lblLeyenda = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTarjeta)).BeginInit();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.Dock = System.Windows.Forms.DockStyle.None;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitulo.Location = new System.Drawing.Point(15, 10);
            this.lblTitulo.Text = "📋 TARJETA DE ALMACÉN (Kárdex)";
            this.lblTitulo.AutoSize = true;

            // lblExplicacion
            this.lblExplicacion.Location = new System.Drawing.Point(15, 45);
            this.lblExplicacion.Size = new System.Drawing.Size(750, 50);
            this.lblExplicacion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblExplicacion.Text =
                "Una Tarjeta de Almacén (Kárdex) registra todas las ENTRADAS y SALIDAS de mercancía.\n" +
                "Cada movimiento actualiza el SALDO de unidades y el valor total del inventario.\n" +
                "Verde = Entrada (compra) | Rojo = Salida (venta o baja)";

            // dgvTarjeta
            this.dgvTarjeta.AllowUserToAddRows = false;
            this.dgvTarjeta.AllowUserToDeleteRows = false;
            this.dgvTarjeta.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTarjeta.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTarjeta.Location = new System.Drawing.Point(15, 105);
            this.dgvTarjeta.ReadOnly = true;
            this.dgvTarjeta.RowHeadersVisible = false;
            this.dgvTarjeta.Size = new System.Drawing.Size(750, 230);
            this.dgvTarjeta.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvTarjeta.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvTarjeta.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.DarkBlue;
            this.dgvTarjeta.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvTarjeta.EnableHeadersVisualStyles = false;

            // Columnas
            string[] headers = { "No.", "Fecha", "Concepto", "Entradas ($)", "Salidas ($)", "Saldo Uds.", "Saldo Valor ($)" };
            foreach (var h in headers)
            {
                var col = new System.Windows.Forms.DataGridViewTextBoxColumn();
                col.HeaderText = h;
                col.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
                this.dgvTarjeta.Columns.Add(col);
            }

            // lblLeyenda
            this.lblLeyenda.Location = new System.Drawing.Point(15, 345);
            this.lblLeyenda.Size = new System.Drawing.Size(750, 20);
            this.lblLeyenda.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblLeyenda.ForeColor = System.Drawing.Color.DimGray;
            this.lblLeyenda.Text = "💡 Fórmula clave:  Entradas/Salidas = Cantidad × Precio Unitario  |  Nuevo Saldo = Saldo Anterior ± Movimiento";

            // FormTarjeta
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(785, 380);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblExplicacion);
            this.Controls.Add(this.dgvTarjeta);
            this.Controls.Add(this.lblLeyenda);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormTarjeta";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ejemplo: Tarjeta de Almacén Completa";
            ((System.ComponentModel.ISupportInitialize)(this.dgvTarjeta)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}