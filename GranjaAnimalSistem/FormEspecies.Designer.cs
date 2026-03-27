namespace GranjaAnimalSistem
{
    partial class FormEspecies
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormEspecies));
            this.dataGridViewEspecies = new System.Windows.Forms.DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            this.guna2GroupBox1 = new Guna.UI2.WinForms.Guna2GroupBox();
            this.btnActualizar = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnGuardar = new Guna.UI2.WinForms.Guna2GradientButton();
            this.textBoxEspecieID = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxDescripcionEspecie = new System.Windows.Forms.TextBox();
            this.textBoxHabitatEspecie = new System.Windows.Forms.TextBox();
            this.textBoxNombreEspecie = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.guna2GroupBox2 = new Guna.UI2.WinForms.Guna2GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEspecies)).BeginInit();
            this.guna2GroupBox1.SuspendLayout();
            this.guna2GroupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridViewEspecies
            // 
            this.dataGridViewEspecies.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.dataGridViewEspecies.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dataGridViewEspecies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewEspecies.Location = new System.Drawing.Point(23, 163);
            this.dataGridViewEspecies.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridViewEspecies.Name = "dataGridViewEspecies";
            this.dataGridViewEspecies.RowHeadersWidth = 51;
            this.dataGridViewEspecies.RowTemplate.Height = 24;
            this.dataGridViewEspecies.Size = new System.Drawing.Size(999, 552);
            this.dataGridViewEspecies.TabIndex = 1;
            this.dataGridViewEspecies.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewEspecies_CellClick);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(18, 120);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(228, 28);
            this.label5.TabIndex = 12;
            this.label5.Text = "Listado de especies";
            // 
            // guna2GroupBox1
            // 
            this.guna2GroupBox1.Controls.Add(this.btnActualizar);
            this.guna2GroupBox1.Controls.Add(this.btnGuardar);
            this.guna2GroupBox1.Controls.Add(this.textBoxEspecieID);
            this.guna2GroupBox1.Controls.Add(this.label1);
            this.guna2GroupBox1.Controls.Add(this.textBoxDescripcionEspecie);
            this.guna2GroupBox1.Controls.Add(this.textBoxHabitatEspecie);
            this.guna2GroupBox1.Controls.Add(this.textBoxNombreEspecie);
            this.guna2GroupBox1.Controls.Add(this.label2);
            this.guna2GroupBox1.Controls.Add(this.label3);
            this.guna2GroupBox1.Controls.Add(this.label4);
            this.guna2GroupBox1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.guna2GroupBox1.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2GroupBox1.ForeColor = System.Drawing.Color.Black;
            this.guna2GroupBox1.Location = new System.Drawing.Point(1042, 163);
            this.guna2GroupBox1.Name = "guna2GroupBox1";
            this.guna2GroupBox1.Size = new System.Drawing.Size(595, 552);
            this.guna2GroupBox1.TabIndex = 13;
            this.guna2GroupBox1.Text = "Agregar nueva especie";
            // 
            // btnActualizar
            // 
            this.btnActualizar.Animated = true;
            this.btnActualizar.AutoRoundedCorners = true;
            this.btnActualizar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnActualizar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnActualizar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnActualizar.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnActualizar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnActualizar.FillColor = System.Drawing.Color.Teal;
            this.btnActualizar.FillColor2 = System.Drawing.Color.Teal;
            this.btnActualizar.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActualizar.ForeColor = System.Drawing.Color.White;
            this.btnActualizar.Image = ((System.Drawing.Image)(resources.GetObject("btnActualizar.Image")));
            this.btnActualizar.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnActualizar.ImageSize = new System.Drawing.Size(30, 30);
            this.btnActualizar.Location = new System.Drawing.Point(72, 462);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(488, 58);
            this.btnActualizar.TabIndex = 28;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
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
            this.btnGuardar.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Image = ((System.Drawing.Image)(resources.GetObject("btnGuardar.Image")));
            this.btnGuardar.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnGuardar.ImageSize = new System.Drawing.Size(25, 25);
            this.btnGuardar.Location = new System.Drawing.Point(72, 381);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(488, 58);
            this.btnGuardar.TabIndex = 27;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // textBoxEspecieID
            // 
            this.textBoxEspecieID.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxEspecieID.Enabled = false;
            this.textBoxEspecieID.Location = new System.Drawing.Point(216, 79);
            this.textBoxEspecieID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textBoxEspecieID.Name = "textBoxEspecieID";
            this.textBoxEspecieID.Size = new System.Drawing.Size(122, 29);
            this.textBoxEspecieID.TabIndex = 26;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(67, 79);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 28);
            this.label1.TabIndex = 25;
            this.label1.Text = "Especie ID";
            // 
            // textBoxDescripcionEspecie
            // 
            this.textBoxDescripcionEspecie.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxDescripcionEspecie.Location = new System.Drawing.Point(72, 312);
            this.textBoxDescripcionEspecie.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textBoxDescripcionEspecie.Name = "textBoxDescripcionEspecie";
            this.textBoxDescripcionEspecie.Size = new System.Drawing.Size(488, 29);
            this.textBoxDescripcionEspecie.TabIndex = 24;
            this.textBoxDescripcionEspecie.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxDescripcionEspecie_KeyPress);
            // 
            // textBoxHabitatEspecie
            // 
            this.textBoxHabitatEspecie.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxHabitatEspecie.Location = new System.Drawing.Point(216, 200);
            this.textBoxHabitatEspecie.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textBoxHabitatEspecie.Name = "textBoxHabitatEspecie";
            this.textBoxHabitatEspecie.Size = new System.Drawing.Size(344, 29);
            this.textBoxHabitatEspecie.TabIndex = 23;
            this.textBoxHabitatEspecie.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxHabitatEspecie_KeyPress);
            // 
            // textBoxNombreEspecie
            // 
            this.textBoxNombreEspecie.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxNombreEspecie.Location = new System.Drawing.Point(216, 131);
            this.textBoxNombreEspecie.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textBoxNombreEspecie.Name = "textBoxNombreEspecie";
            this.textBoxNombreEspecie.Size = new System.Drawing.Size(344, 29);
            this.textBoxNombreEspecie.TabIndex = 22;
            this.textBoxNombreEspecie.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxNombreEspecie_KeyPress);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(67, 131);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 28);
            this.label2.TabIndex = 19;
            this.label2.Text = "Nombre";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(67, 200);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(93, 28);
            this.label3.TabIndex = 20;
            this.label3.Text = "Habitat";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(67, 261);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(141, 28);
            this.label4.TabIndex = 21;
            this.label4.Text = "Descripcion";
            // 
            // guna2GroupBox2
            // 
            this.guna2GroupBox2.Controls.Add(this.guna2GroupBox1);
            this.guna2GroupBox2.Controls.Add(this.label5);
            this.guna2GroupBox2.Controls.Add(this.dataGridViewEspecies);
            this.guna2GroupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2GroupBox2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.guna2GroupBox2.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2GroupBox2.ForeColor = System.Drawing.Color.Black;
            this.guna2GroupBox2.Location = new System.Drawing.Point(0, 0);
            this.guna2GroupBox2.Name = "guna2GroupBox2";
            this.guna2GroupBox2.Size = new System.Drawing.Size(1649, 813);
            this.guna2GroupBox2.TabIndex = 14;
            this.guna2GroupBox2.Text = "Gestion de especies";
            // 
            // FormEspecies
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.ClientSize = new System.Drawing.Size(1649, 813);
            this.Controls.Add(this.guna2GroupBox2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "FormEspecies";
            this.Text = "FormEspecies";
            this.Load += new System.EventHandler(this.FormEspecies_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEspecies)).EndInit();
            this.guna2GroupBox1.ResumeLayout(false);
            this.guna2GroupBox1.PerformLayout();
            this.guna2GroupBox2.ResumeLayout(false);
            this.guna2GroupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView dataGridViewEspecies;
        private System.Windows.Forms.Label label5;
        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox1;
        private System.Windows.Forms.TextBox textBoxEspecieID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxDescripcionEspecie;
        private System.Windows.Forms.TextBox textBoxHabitatEspecie;
        private System.Windows.Forms.TextBox textBoxNombreEspecie;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private Guna.UI2.WinForms.Guna2GradientButton btnGuardar;
        private Guna.UI2.WinForms.Guna2GradientButton btnActualizar;
        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox2;
    }
}