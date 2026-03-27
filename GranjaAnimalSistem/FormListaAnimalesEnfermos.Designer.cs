namespace GranjaAnimalSistem
{
    partial class FormListaAnimalesEnfermos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormListaAnimalesEnfermos));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.guna2GroupBox1 = new Guna.UI2.WinForms.Guna2GroupBox();
            this.btnCrearTratamiento = new Guna.UI2.WinForms.Guna2Button();
            this.dgvAnimalesEnfermos = new System.Windows.Forms.DataGridView();
            this.guna2GroupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAnimalesEnfermos)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2GroupBox1
            // 
            this.guna2GroupBox1.Controls.Add(this.btnCrearTratamiento);
            this.guna2GroupBox1.Controls.Add(this.dgvAnimalesEnfermos);
            this.guna2GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2GroupBox1.FillColor = System.Drawing.Color.Empty;
            this.guna2GroupBox1.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2GroupBox1.ForeColor = System.Drawing.Color.Black;
            this.guna2GroupBox1.Location = new System.Drawing.Point(0, 0);
            this.guna2GroupBox1.Name = "guna2GroupBox1";
            this.guna2GroupBox1.Size = new System.Drawing.Size(1562, 800);
            this.guna2GroupBox1.TabIndex = 0;
            this.guna2GroupBox1.Text = "Listado de animales enfermos";
            // 
            // btnCrearTratamiento
            // 
            this.btnCrearTratamiento.Animated = true;
            this.btnCrearTratamiento.AutoRoundedCorners = true;
            this.btnCrearTratamiento.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCrearTratamiento.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCrearTratamiento.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCrearTratamiento.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCrearTratamiento.FillColor = System.Drawing.Color.Teal;
            this.btnCrearTratamiento.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCrearTratamiento.ForeColor = System.Drawing.Color.White;
            this.btnCrearTratamiento.Image = ((System.Drawing.Image)(resources.GetObject("btnCrearTratamiento.Image")));
            this.btnCrearTratamiento.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnCrearTratamiento.ImageSize = new System.Drawing.Size(30, 30);
            this.btnCrearTratamiento.Location = new System.Drawing.Point(123, 150);
            this.btnCrearTratamiento.Name = "btnCrearTratamiento";
            this.btnCrearTratamiento.Size = new System.Drawing.Size(489, 60);
            this.btnCrearTratamiento.TabIndex = 1;
            this.btnCrearTratamiento.Text = "Asignar tratamiento";
            this.btnCrearTratamiento.Click += new System.EventHandler(this.btnCrearTratamiento_Click);
            // 
            // dgvAnimalesEnfermos
            // 
            this.dgvAnimalesEnfermos.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.dgvAnimalesEnfermos.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAnimalesEnfermos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvAnimalesEnfermos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAnimalesEnfermos.EnableHeadersVisualStyles = false;
            this.dgvAnimalesEnfermos.Location = new System.Drawing.Point(123, 231);
            this.dgvAnimalesEnfermos.Name = "dgvAnimalesEnfermos";
            this.dgvAnimalesEnfermos.RowHeadersWidth = 62;
            this.dgvAnimalesEnfermos.RowTemplate.Height = 28;
            this.dgvAnimalesEnfermos.Size = new System.Drawing.Size(1409, 512);
            this.dgvAnimalesEnfermos.TabIndex = 0;
            // 
            // FormListaAnimalesEnfermos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.ClientSize = new System.Drawing.Size(1562, 800);
            this.Controls.Add(this.guna2GroupBox1);
            this.Name = "FormListaAnimalesEnfermos";
            this.Text = "FormListaAnimalesEnfermos";
            this.Load += new System.EventHandler(this.FormListaAnimalesEnfermos_Load);
            this.guna2GroupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAnimalesEnfermos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox1;
        private System.Windows.Forms.DataGridView dgvAnimalesEnfermos;
        private Guna.UI2.WinForms.Guna2Button btnCrearTratamiento;
    }
}