namespace GranjaAnimalSistem
{
    partial class FormProduccionAnimal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormProduccionAnimal));
            this.cbTipoProduccion = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvDetallesProduccion = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dtpFechaProduccion = new System.Windows.Forms.DateTimePicker();
            this.label11 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtObservaciones = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnEliminarFila = new Guna.UI2.WinForms.Guna2Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTotalProduccion = new System.Windows.Forms.Label();
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.btnAgregarDetalles = new Guna.UI2.WinForms.Guna2Button();
            this.guna2GroupBox1 = new Guna.UI2.WinForms.Guna2GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetallesProduccion)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.guna2GroupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbTipoProduccion
            // 
            this.cbTipoProduccion.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbTipoProduccion.FormattingEnabled = true;
            this.cbTipoProduccion.Location = new System.Drawing.Point(27, 98);
            this.cbTipoProduccion.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cbTipoProduccion.Name = "cbTipoProduccion";
            this.cbTipoProduccion.Size = new System.Drawing.Size(282, 35);
            this.cbTipoProduccion.TabIndex = 5;
            this.cbTipoProduccion.SelectedIndexChanged += new System.EventHandler(this.cbTipoProduccion_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(22, 57);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(198, 27);
            this.label3.TabIndex = 8;
            this.label3.Text = "Tipo de produccion";
            // 
            // dgvDetallesProduccion
            // 
            this.dgvDetallesProduccion.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.dgvDetallesProduccion.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvDetallesProduccion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetallesProduccion.Location = new System.Drawing.Point(25, 146);
            this.dgvDetallesProduccion.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvDetallesProduccion.Name = "dgvDetallesProduccion";
            this.dgvDetallesProduccion.RowHeadersWidth = 51;
            this.dgvDetallesProduccion.RowTemplate.Height = 24;
            this.dgvDetallesProduccion.Size = new System.Drawing.Size(1063, 269);
            this.dgvDetallesProduccion.TabIndex = 16;
            this.dgvDetallesProduccion.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDetallesProduccion_CellEndEdit);
            this.dgvDetallesProduccion.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgvDetallesProduccion_EditingControlShowing);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.groupBox1.Controls.Add(this.dtpFechaProduccion);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txtObservaciones);
            this.groupBox1.Controls.Add(this.cbTipoProduccion);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Font = new System.Drawing.Font("Arial Black", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.White;
            this.groupBox1.Location = new System.Drawing.Point(278, 85);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Size = new System.Drawing.Size(1287, 163);
            this.groupBox1.TabIndex = 26;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Datos de la produccion";
            // 
            // dtpFechaProduccion
            // 
            this.dtpFechaProduccion.Location = new System.Drawing.Point(369, 98);
            this.dtpFechaProduccion.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpFechaProduccion.Name = "dtpFechaProduccion";
            this.dtpFechaProduccion.Size = new System.Drawing.Size(282, 30);
            this.dtpFechaProduccion.TabIndex = 18;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.White;
            this.label11.Location = new System.Drawing.Point(683, 52);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(153, 27);
            this.label11.TabIndex = 10;
            this.label11.Text = "Observaciones";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(364, 57);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(213, 27);
            this.label5.TabIndex = 11;
            this.label5.Text = "Fecha de produccion";
            // 
            // txtObservaciones
            // 
            this.txtObservaciones.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtObservaciones.Location = new System.Drawing.Point(688, 93);
            this.txtObservaciones.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtObservaciones.Multiline = true;
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.Size = new System.Drawing.Size(563, 35);
            this.txtObservaciones.TabIndex = 11;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnEliminarFila);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.lblTotalProduccion);
            this.groupBox2.Controls.Add(this.guna2Button1);
            this.groupBox2.Controls.Add(this.btnAgregarDetalles);
            this.groupBox2.Controls.Add(this.dgvDetallesProduccion);
            this.groupBox2.Font = new System.Drawing.Font("Arial Black", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.White;
            this.groupBox2.Location = new System.Drawing.Point(278, 270);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1287, 540);
            this.groupBox2.TabIndex = 27;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Agregar detalles";
            // 
            // btnEliminarFila
            // 
            this.btnEliminarFila.Animated = true;
            this.btnEliminarFila.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnEliminarFila.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnEliminarFila.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnEliminarFila.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnEliminarFila.FillColor = System.Drawing.Color.Teal;
            this.btnEliminarFila.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminarFila.ForeColor = System.Drawing.Color.White;
            this.btnEliminarFila.Image = ((System.Drawing.Image)(resources.GetObject("btnEliminarFila.Image")));
            this.btnEliminarFila.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnEliminarFila.Location = new System.Drawing.Point(412, 74);
            this.btnEliminarFila.Name = "btnEliminarFila";
            this.btnEliminarFila.Size = new System.Drawing.Size(261, 45);
            this.btnEliminarFila.TabIndex = 21;
            this.btnEliminarFila.Text = "Eliminar fila";
            this.btnEliminarFila.Click += new System.EventHandler(this.btnEliminarFila_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(21, 455);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(187, 23);
            this.label1.TabIndex = 20;
            this.label1.Text = "Total de produccion";
            // 
            // lblTotalProduccion
            // 
            this.lblTotalProduccion.AutoSize = true;
            this.lblTotalProduccion.ForeColor = System.Drawing.Color.White;
            this.lblTotalProduccion.Location = new System.Drawing.Point(214, 455);
            this.lblTotalProduccion.Name = "lblTotalProduccion";
            this.lblTotalProduccion.Size = new System.Drawing.Size(53, 23);
            this.lblTotalProduccion.TabIndex = 19;
            this.lblTotalProduccion.Text = " 0.00";
            // 
            // guna2Button1
            // 
            this.guna2Button1.Animated = true;
            this.guna2Button1.AutoRoundedCorners = true;
            this.guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button1.FillColor = System.Drawing.Color.Teal;
            this.guna2Button1.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button1.ForeColor = System.Drawing.Color.White;
            this.guna2Button1.Image = ((System.Drawing.Image)(resources.GetObject("guna2Button1.Image")));
            this.guna2Button1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.guna2Button1.ImageSize = new System.Drawing.Size(25, 25);
            this.guna2Button1.Location = new System.Drawing.Point(600, 436);
            this.guna2Button1.Name = "guna2Button1";
            this.guna2Button1.Size = new System.Drawing.Size(488, 58);
            this.guna2Button1.TabIndex = 18;
            this.guna2Button1.Text = "Guardar produccion";
            this.guna2Button1.Click += new System.EventHandler(this.guna2Button1_Click);
            // 
            // btnAgregarDetalles
            // 
            this.btnAgregarDetalles.Animated = true;
            this.btnAgregarDetalles.AutoRoundedCorners = true;
            this.btnAgregarDetalles.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAgregarDetalles.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAgregarDetalles.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAgregarDetalles.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAgregarDetalles.FillColor = System.Drawing.Color.Teal;
            this.btnAgregarDetalles.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btnAgregarDetalles.ForeColor = System.Drawing.Color.White;
            this.btnAgregarDetalles.Image = ((System.Drawing.Image)(resources.GetObject("btnAgregarDetalles.Image")));
            this.btnAgregarDetalles.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnAgregarDetalles.ImageSize = new System.Drawing.Size(25, 25);
            this.btnAgregarDetalles.Location = new System.Drawing.Point(25, 74);
            this.btnAgregarDetalles.Name = "btnAgregarDetalles";
            this.btnAgregarDetalles.Size = new System.Drawing.Size(371, 45);
            this.btnAgregarDetalles.TabIndex = 17;
            this.btnAgregarDetalles.Text = "Selecionar animal";
            this.btnAgregarDetalles.Click += new System.EventHandler(this.btnAgregarDetalles_Click);
            // 
            // guna2GroupBox1
            // 
            this.guna2GroupBox1.Controls.Add(this.groupBox2);
            this.guna2GroupBox1.Controls.Add(this.groupBox1);
            this.guna2GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2GroupBox1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.guna2GroupBox1.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2GroupBox1.ForeColor = System.Drawing.Color.Black;
            this.guna2GroupBox1.Location = new System.Drawing.Point(0, 0);
            this.guna2GroupBox1.Name = "guna2GroupBox1";
            this.guna2GroupBox1.Size = new System.Drawing.Size(1769, 914);
            this.guna2GroupBox1.TabIndex = 28;
            this.guna2GroupBox1.Text = "Gestion de produccion";
            // 
            // FormProduccionAnimal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.ClientSize = new System.Drawing.Size(1769, 914);
            this.Controls.Add(this.guna2GroupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "FormProduccionAnimal";
            this.Text = "FormProduccionAnimal";
            this.Load += new System.EventHandler(this.FormProduccionAnimal_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetallesProduccion)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.guna2GroupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ComboBox cbTipoProduccion;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvDetallesProduccion;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtObservaciones;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtpFechaProduccion;
        private System.Windows.Forms.GroupBox groupBox2;
        private Guna.UI2.WinForms.Guna2Button btnAgregarDetalles;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTotalProduccion;
        private Guna.UI2.WinForms.Guna2Button btnEliminarFila;
        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox1;
    }
}