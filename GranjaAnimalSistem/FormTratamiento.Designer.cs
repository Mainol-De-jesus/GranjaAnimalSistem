namespace GranjaAnimalSistem
{
    partial class FormTratamiento
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormTratamiento));
            this.dgvTratamientosActivos = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.btnActualizarCondicion = new Guna.UI2.WinForms.Guna2Button();
            this.btnAplicarTratamiento = new Guna.UI2.WinForms.Guna2GradientButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnBuscar = new Guna.UI2.WinForms.Guna2Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.btnRefrescar = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTratamientosActivos)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvTratamientosActivos
            // 
            this.dgvTratamientosActivos.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.dgvTratamientosActivos.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTratamientosActivos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvTratamientosActivos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTratamientosActivos.EnableHeadersVisualStyles = false;
            this.dgvTratamientosActivos.Location = new System.Drawing.Point(32, 274);
            this.dgvTratamientosActivos.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvTratamientosActivos.Name = "dgvTratamientosActivos";
            this.dgvTratamientosActivos.RowHeadersWidth = 51;
            this.dgvTratamientosActivos.RowTemplate.Height = 24;
            this.dgvTratamientosActivos.Size = new System.Drawing.Size(1637, 485);
            this.dgvTratamientosActivos.TabIndex = 9;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(28, 222);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(436, 33);
            this.label1.TabIndex = 11;
            this.label1.Text = "Listado de tratamientos activos";
            // 
            // btnActualizarCondicion
            // 
            this.btnActualizarCondicion.Animated = true;
            this.btnActualizarCondicion.AutoRoundedCorners = true;
            this.btnActualizarCondicion.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnActualizarCondicion.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnActualizarCondicion.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnActualizarCondicion.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnActualizarCondicion.FillColor = System.Drawing.Color.Teal;
            this.btnActualizarCondicion.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActualizarCondicion.ForeColor = System.Drawing.Color.White;
            this.btnActualizarCondicion.Image = ((System.Drawing.Image)(resources.GetObject("btnActualizarCondicion.Image")));
            this.btnActualizarCondicion.ImageSize = new System.Drawing.Size(30, 30);
            this.btnActualizarCondicion.Location = new System.Drawing.Point(1253, 214);
            this.btnActualizarCondicion.Name = "btnActualizarCondicion";
            this.btnActualizarCondicion.Size = new System.Drawing.Size(416, 53);
            this.btnActualizarCondicion.TabIndex = 13;
            this.btnActualizarCondicion.Text = " Actualizar Condición Animal";
            this.btnActualizarCondicion.Click += new System.EventHandler(this.btnActualizarCondicion_Click);
            // 
            // btnAplicarTratamiento
            // 
            this.btnAplicarTratamiento.Animated = true;
            this.btnAplicarTratamiento.AutoRoundedCorners = true;
            this.btnAplicarTratamiento.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAplicarTratamiento.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAplicarTratamiento.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAplicarTratamiento.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAplicarTratamiento.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAplicarTratamiento.FillColor = System.Drawing.Color.Teal;
            this.btnAplicarTratamiento.FillColor2 = System.Drawing.Color.Teal;
            this.btnAplicarTratamiento.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold);
            this.btnAplicarTratamiento.ForeColor = System.Drawing.Color.White;
            this.btnAplicarTratamiento.Image = ((System.Drawing.Image)(resources.GetObject("btnAplicarTratamiento.Image")));
            this.btnAplicarTratamiento.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnAplicarTratamiento.ImageSize = new System.Drawing.Size(25, 25);
            this.btnAplicarTratamiento.Location = new System.Drawing.Point(807, 214);
            this.btnAplicarTratamiento.Name = "btnAplicarTratamiento";
            this.btnAplicarTratamiento.Size = new System.Drawing.Size(425, 53);
            this.btnAplicarTratamiento.TabIndex = 12;
            this.btnAplicarTratamiento.Text = "Aplicar tratamiento";
            this.btnAplicarTratamiento.Click += new System.EventHandler(this.btnAplicarTratamiento_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnBuscar);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.dtpHasta);
            this.groupBox1.Controls.Add(this.dtpDesde);
            this.groupBox1.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.White;
            this.groupBox1.Location = new System.Drawing.Point(32, 45);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(987, 118);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Buscar tratamientos finalizados";
            // 
            // btnBuscar
            // 
            this.btnBuscar.Animated = true;
            this.btnBuscar.AutoRoundedCorners = true;
            this.btnBuscar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBuscar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBuscar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBuscar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBuscar.FillColor = System.Drawing.Color.Teal;
            this.btnBuscar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnBuscar.ForeColor = System.Drawing.Color.White;
            this.btnBuscar.Image = ((System.Drawing.Image)(resources.GetObject("btnBuscar.Image")));
            this.btnBuscar.Location = new System.Drawing.Point(784, 47);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(168, 45);
            this.btnBuscar.TabIndex = 4;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(26, 62);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 28);
            this.label3.TabIndex = 3;
            this.label3.Text = "Desde";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(409, 62);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 28);
            this.label2.TabIndex = 2;
            this.label2.Text = "Hasta";
            // 
            // dtpHasta
            // 
            this.dtpHasta.Location = new System.Drawing.Point(491, 56);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.Size = new System.Drawing.Size(265, 36);
            this.dtpHasta.TabIndex = 1;
            // 
            // dtpDesde
            // 
            this.dtpDesde.Location = new System.Drawing.Point(111, 56);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Size = new System.Drawing.Size(265, 36);
            this.dtpDesde.TabIndex = 0;
            // 
            // btnRefrescar
            // 
            this.btnRefrescar.Animated = true;
            this.btnRefrescar.AutoRoundedCorners = true;
            this.btnRefrescar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnRefrescar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnRefrescar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnRefrescar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnRefrescar.FillColor = System.Drawing.Color.Teal;
            this.btnRefrescar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRefrescar.ForeColor = System.Drawing.Color.White;
            this.btnRefrescar.Image = ((System.Drawing.Image)(resources.GetObject("btnRefrescar.Image")));
            this.btnRefrescar.ImageSize = new System.Drawing.Size(30, 30);
            this.btnRefrescar.Location = new System.Drawing.Point(470, 214);
            this.btnRefrescar.Name = "btnRefrescar";
            this.btnRefrescar.Size = new System.Drawing.Size(74, 45);
            this.btnRefrescar.TabIndex = 5;
            this.btnRefrescar.Click += new System.EventHandler(this.btnRefrescar_Click);
            // 
            // FormTratamiento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.ClientSize = new System.Drawing.Size(1700, 949);
            this.Controls.Add(this.btnRefrescar);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnActualizarCondicion);
            this.Controls.Add(this.btnAplicarTratamiento);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvTratamientosActivos);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "FormTratamiento";
            this.Text = "FormTratamiento";
            this.Load += new System.EventHandler(this.FormTratamiento_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTratamientosActivos)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView dgvTratamientosActivos;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2GradientButton btnAplicarTratamiento;
        private Guna.UI2.WinForms.Guna2Button btnActualizarCondicion;
        private System.Windows.Forms.GroupBox groupBox1;
        private Guna.UI2.WinForms.Guna2Button btnBuscar;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private Guna.UI2.WinForms.Guna2Button btnRefrescar;
    }
}