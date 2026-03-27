namespace GranjaAnimalSistem
{
    partial class FormReportesGestionSalud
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
            this.guna2GroupBox1 = new Guna.UI2.WinForms.Guna2GroupBox();
            this.btnDiagnosticos = new Guna.UI2.WinForms.Guna2TileButton();
            this.btnHistorialClinico = new Guna.UI2.WinForms.Guna2TileButton();
            this.btnAnimalesTratados = new Guna.UI2.WinForms.Guna2TileButton();
            this.guna2GroupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2GroupBox1
            // 
            this.guna2GroupBox1.Controls.Add(this.btnDiagnosticos);
            this.guna2GroupBox1.Controls.Add(this.btnHistorialClinico);
            this.guna2GroupBox1.Controls.Add(this.btnAnimalesTratados);
            this.guna2GroupBox1.CustomBorderColor = System.Drawing.Color.Teal;
            this.guna2GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2GroupBox1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.guna2GroupBox1.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2GroupBox1.ForeColor = System.Drawing.Color.White;
            this.guna2GroupBox1.Location = new System.Drawing.Point(0, 0);
            this.guna2GroupBox1.Name = "guna2GroupBox1";
            this.guna2GroupBox1.Size = new System.Drawing.Size(1306, 588);
            this.guna2GroupBox1.TabIndex = 0;
            this.guna2GroupBox1.Text = "Gestion de salud";
            // 
            // btnDiagnosticos
            // 
            this.btnDiagnosticos.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDiagnosticos.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDiagnosticos.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDiagnosticos.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDiagnosticos.FillColor = System.Drawing.Color.Teal;
            this.btnDiagnosticos.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDiagnosticos.ForeColor = System.Drawing.Color.White;
            this.btnDiagnosticos.Location = new System.Drawing.Point(648, 89);
            this.btnDiagnosticos.Name = "btnDiagnosticos";
            this.btnDiagnosticos.Size = new System.Drawing.Size(267, 132);
            this.btnDiagnosticos.TabIndex = 2;
            this.btnDiagnosticos.Text = "Diagnosticos registrados por periodos";
            this.btnDiagnosticos.Click += new System.EventHandler(this.btnDiagnosticos_Click);
            // 
            // btnHistorialClinico
            // 
            this.btnHistorialClinico.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnHistorialClinico.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnHistorialClinico.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnHistorialClinico.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnHistorialClinico.FillColor = System.Drawing.Color.Teal;
            this.btnHistorialClinico.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHistorialClinico.ForeColor = System.Drawing.Color.White;
            this.btnHistorialClinico.Location = new System.Drawing.Point(341, 89);
            this.btnHistorialClinico.Name = "btnHistorialClinico";
            this.btnHistorialClinico.Size = new System.Drawing.Size(267, 132);
            this.btnHistorialClinico.TabIndex = 1;
            this.btnHistorialClinico.Text = "Historial clínico completo por animal";
            this.btnHistorialClinico.Click += new System.EventHandler(this.btnHistorialClinico_Click);
            // 
            // btnAnimalesTratados
            // 
            this.btnAnimalesTratados.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAnimalesTratados.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAnimalesTratados.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAnimalesTratados.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAnimalesTratados.FillColor = System.Drawing.Color.Teal;
            this.btnAnimalesTratados.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAnimalesTratados.ForeColor = System.Drawing.Color.White;
            this.btnAnimalesTratados.Location = new System.Drawing.Point(38, 89);
            this.btnAnimalesTratados.Name = "btnAnimalesTratados";
            this.btnAnimalesTratados.Size = new System.Drawing.Size(267, 132);
            this.btnAnimalesTratados.TabIndex = 0;
            this.btnAnimalesTratados.Text = "Animales tratados";
            this.btnAnimalesTratados.Click += new System.EventHandler(this.btnAnimalesTratados_Click);
            // 
            // FormReportesGestionSalud
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.ClientSize = new System.Drawing.Size(1306, 588);
            this.Controls.Add(this.guna2GroupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormReportesGestionSalud";
            this.Text = "FormReportesGestionSalud";
            this.guna2GroupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox1;
        private Guna.UI2.WinForms.Guna2TileButton btnAnimalesTratados;
        private Guna.UI2.WinForms.Guna2TileButton btnHistorialClinico;
        private Guna.UI2.WinForms.Guna2TileButton btnDiagnosticos;
    }
}