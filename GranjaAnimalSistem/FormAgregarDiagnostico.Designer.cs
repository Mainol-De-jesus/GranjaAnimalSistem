namespace GranjaAnimalSistem
{
    partial class FormAgregarDiagnostico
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAgregarDiagnostico));
            this.guna2GroupBox1 = new Guna.UI2.WinForms.Guna2GroupBox();
            this.btnAgregarDetalle = new Guna.UI2.WinForms.Guna2GradientButton();
            this.textBoxObservacionesDetalle = new Guna.UI2.WinForms.Guna2TextBox();
            this.dataGridViewDetalles = new System.Windows.Forms.DataGridView();
            this.btnCancelar = new Guna.UI2.WinForms.Guna2GradientButton();
            this.comboBoxTipoDiagnostico = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtAnimalID = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtEstabloID = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnGuardar = new Guna.UI2.WinForms.Guna2GradientButton();
            this.comboBoxEnfermedad = new System.Windows.Forms.ComboBox();
            this.textBoxDescripcion = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.comboBoxCondicion = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.guna2GroupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDetalles)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2GroupBox1
            // 
            this.guna2GroupBox1.Controls.Add(this.btnAgregarDetalle);
            this.guna2GroupBox1.Controls.Add(this.textBoxObservacionesDetalle);
            this.guna2GroupBox1.Controls.Add(this.dataGridViewDetalles);
            this.guna2GroupBox1.Controls.Add(this.btnCancelar);
            this.guna2GroupBox1.Controls.Add(this.comboBoxTipoDiagnostico);
            this.guna2GroupBox1.Controls.Add(this.label3);
            this.guna2GroupBox1.Controls.Add(this.txtAnimalID);
            this.guna2GroupBox1.Controls.Add(this.txtEstabloID);
            this.guna2GroupBox1.Controls.Add(this.btnGuardar);
            this.guna2GroupBox1.Controls.Add(this.comboBoxEnfermedad);
            this.guna2GroupBox1.Controls.Add(this.textBoxDescripcion);
            this.guna2GroupBox1.Controls.Add(this.label6);
            this.guna2GroupBox1.Controls.Add(this.label5);
            this.guna2GroupBox1.Controls.Add(this.comboBoxCondicion);
            this.guna2GroupBox1.Controls.Add(this.label4);
            this.guna2GroupBox1.Controls.Add(this.label2);
            this.guna2GroupBox1.Controls.Add(this.label1);
            this.guna2GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2GroupBox1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.guna2GroupBox1.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2GroupBox1.ForeColor = System.Drawing.Color.Black;
            this.guna2GroupBox1.Location = new System.Drawing.Point(0, 0);
            this.guna2GroupBox1.Name = "guna2GroupBox1";
            this.guna2GroupBox1.Size = new System.Drawing.Size(1214, 628);
            this.guna2GroupBox1.TabIndex = 0;
            this.guna2GroupBox1.Text = "Registrar diagnostico";
            // 
            // btnAgregarDetalle
            // 
            this.btnAgregarDetalle.Animated = true;
            this.btnAgregarDetalle.AutoRoundedCorners = true;
            this.btnAgregarDetalle.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAgregarDetalle.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAgregarDetalle.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAgregarDetalle.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAgregarDetalle.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAgregarDetalle.FillColor = System.Drawing.Color.Teal;
            this.btnAgregarDetalle.FillColor2 = System.Drawing.Color.Teal;
            this.btnAgregarDetalle.Font = new System.Drawing.Font("Arial Black", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarDetalle.ForeColor = System.Drawing.Color.White;
            this.btnAgregarDetalle.Image = ((System.Drawing.Image)(resources.GetObject("btnAgregarDetalle.Image")));
            this.btnAgregarDetalle.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnAgregarDetalle.ImageSize = new System.Drawing.Size(25, 25);
            this.btnAgregarDetalle.Location = new System.Drawing.Point(857, 191);
            this.btnAgregarDetalle.Name = "btnAgregarDetalle";
            this.btnAgregarDetalle.Size = new System.Drawing.Size(328, 53);
            this.btnAgregarDetalle.TabIndex = 32;
            this.btnAgregarDetalle.Text = "Agregar detalle";
            this.btnAgregarDetalle.Click += new System.EventHandler(this.btnAgregarDetalle_Click);
            // 
            // textBoxObservacionesDetalle
            // 
            this.textBoxObservacionesDetalle.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.textBoxObservacionesDetalle.DefaultText = "";
            this.textBoxObservacionesDetalle.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.textBoxObservacionesDetalle.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.textBoxObservacionesDetalle.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.textBoxObservacionesDetalle.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.textBoxObservacionesDetalle.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.textBoxObservacionesDetalle.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxObservacionesDetalle.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.textBoxObservacionesDetalle.Location = new System.Drawing.Point(367, 191);
            this.textBoxObservacionesDetalle.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.textBoxObservacionesDetalle.Name = "textBoxObservacionesDetalle";
            this.textBoxObservacionesDetalle.PlaceholderForeColor = System.Drawing.Color.Black;
            this.textBoxObservacionesDetalle.PlaceholderText = "Observaciones";
            this.textBoxObservacionesDetalle.SelectedText = "";
            this.textBoxObservacionesDetalle.Size = new System.Drawing.Size(455, 62);
            this.textBoxObservacionesDetalle.TabIndex = 31;
            // 
            // dataGridViewDetalles
            // 
            this.dataGridViewDetalles.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.dataGridViewDetalles.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dataGridViewDetalles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewDetalles.Location = new System.Drawing.Point(367, 261);
            this.dataGridViewDetalles.Name = "dataGridViewDetalles";
            this.dataGridViewDetalles.RowHeadersWidth = 62;
            this.dataGridViewDetalles.RowTemplate.Height = 28;
            this.dataGridViewDetalles.Size = new System.Drawing.Size(818, 247);
            this.dataGridViewDetalles.TabIndex = 30;
            // 
            // btnCancelar
            // 
            this.btnCancelar.Animated = true;
            this.btnCancelar.AutoRoundedCorners = true;
            this.btnCancelar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCancelar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCancelar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCancelar.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCancelar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCancelar.FillColor = System.Drawing.Color.Teal;
            this.btnCancelar.FillColor2 = System.Drawing.Color.Teal;
            this.btnCancelar.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.Image = ((System.Drawing.Image)(resources.GetObject("btnCancelar.Image")));
            this.btnCancelar.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnCancelar.ImageSize = new System.Drawing.Size(25, 25);
            this.btnCancelar.Location = new System.Drawing.Point(724, 531);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(301, 53);
            this.btnCancelar.TabIndex = 29;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // comboBoxTipoDiagnostico
            // 
            this.comboBoxTipoDiagnostico.FormattingEnabled = true;
            this.comboBoxTipoDiagnostico.Location = new System.Drawing.Point(367, 119);
            this.comboBoxTipoDiagnostico.Name = "comboBoxTipoDiagnostico";
            this.comboBoxTipoDiagnostico.Size = new System.Drawing.Size(294, 36);
            this.comboBoxTipoDiagnostico.TabIndex = 28;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(362, 72);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(225, 28);
            this.label3.TabIndex = 27;
            this.label3.Text = "Tipo de diagnostico";
            // 
            // txtAnimalID
            // 
            this.txtAnimalID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAnimalID.DefaultText = "";
            this.txtAnimalID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtAnimalID.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtAnimalID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAnimalID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAnimalID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtAnimalID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAnimalID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtAnimalID.Location = new System.Drawing.Point(33, 123);
            this.txtAnimalID.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtAnimalID.Name = "txtAnimalID";
            this.txtAnimalID.PlaceholderText = "";
            this.txtAnimalID.SelectedText = "";
            this.txtAnimalID.Size = new System.Drawing.Size(159, 28);
            this.txtAnimalID.TabIndex = 26;
            // 
            // txtEstabloID
            // 
            this.txtEstabloID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEstabloID.DefaultText = "";
            this.txtEstabloID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtEstabloID.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtEstabloID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtEstabloID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtEstabloID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtEstabloID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtEstabloID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtEstabloID.Location = new System.Drawing.Point(33, 205);
            this.txtEstabloID.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtEstabloID.Name = "txtEstabloID";
            this.txtEstabloID.PlaceholderText = "";
            this.txtEstabloID.SelectedText = "";
            this.txtEstabloID.Size = new System.Drawing.Size(274, 28);
            this.txtEstabloID.TabIndex = 25;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Animated = true;
            this.btnGuardar.AutoRoundedCorners = true;
            this.btnGuardar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnGuardar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnGuardar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnGuardar.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnGuardar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnGuardar.FillColor = System.Drawing.Color.Teal;
            this.btnGuardar.FillColor2 = System.Drawing.Color.Teal;
            this.btnGuardar.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Image = ((System.Drawing.Image)(resources.GetObject("btnGuardar.Image")));
            this.btnGuardar.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnGuardar.ImageSize = new System.Drawing.Size(25, 25);
            this.btnGuardar.Location = new System.Drawing.Point(367, 531);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(298, 53);
            this.btnGuardar.TabIndex = 24;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // comboBoxEnfermedad
            // 
            this.comboBoxEnfermedad.FormattingEnabled = true;
            this.comboBoxEnfermedad.Location = new System.Drawing.Point(685, 119);
            this.comboBoxEnfermedad.Name = "comboBoxEnfermedad";
            this.comboBoxEnfermedad.Size = new System.Drawing.Size(340, 36);
            this.comboBoxEnfermedad.TabIndex = 23;
            // 
            // textBoxDescripcion
            // 
            this.textBoxDescripcion.Location = new System.Drawing.Point(32, 424);
            this.textBoxDescripcion.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textBoxDescripcion.Multiline = true;
            this.textBoxDescripcion.Name = "textBoxDescripcion";
            this.textBoxDescripcion.Size = new System.Drawing.Size(275, 104);
            this.textBoxDescripcion.TabIndex = 22;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(27, 379);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(141, 28);
            this.label6.TabIndex = 21;
            this.label6.Text = "Descripcion";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(680, 72);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(142, 28);
            this.label5.TabIndex = 20;
            this.label5.Text = "Enfermedad";
            // 
            // comboBoxCondicion
            // 
            this.comboBoxCondicion.FormattingEnabled = true;
            this.comboBoxCondicion.Location = new System.Drawing.Point(33, 301);
            this.comboBoxCondicion.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.comboBoxCondicion.Name = "comboBoxCondicion";
            this.comboBoxCondicion.Size = new System.Drawing.Size(274, 36);
            this.comboBoxCondicion.TabIndex = 19;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(27, 261);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(120, 28);
            this.label4.TabIndex = 16;
            this.label4.Text = "Condicion";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(28, 72);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(112, 28);
            this.label2.TabIndex = 15;
            this.label2.Text = "AnimalID";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(28, 172);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 28);
            this.label1.TabIndex = 14;
            this.label1.Text = "Establo";
            // 
            // FormAgregarDiagnostico
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.ClientSize = new System.Drawing.Size(1214, 628);
            this.Controls.Add(this.guna2GroupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormAgregarDiagnostico";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormAgregarDiagnostico";
            this.guna2GroupBox1.ResumeLayout(false);
            this.guna2GroupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDetalles)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox1;
        private System.Windows.Forms.ComboBox comboBoxEnfermedad;
        private System.Windows.Forms.TextBox textBoxDescripcion;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox comboBoxCondicion;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2GradientButton btnGuardar;
        private Guna.UI2.WinForms.Guna2TextBox txtAnimalID;
        private Guna.UI2.WinForms.Guna2TextBox txtEstabloID;
        private System.Windows.Forms.ComboBox comboBoxTipoDiagnostico;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2GradientButton btnCancelar;
        private System.Windows.Forms.DataGridView dataGridViewDetalles;
        private Guna.UI2.WinForms.Guna2GradientButton btnAgregarDetalle;
        private Guna.UI2.WinForms.Guna2TextBox textBoxObservacionesDetalle;
    }
}