namespace GranjaAnimalSistem
{
    partial class FormEstablos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormEstablos));
            this.dataGridViewEstablos = new System.Windows.Forms.DataGridView();
            this.btnAgregarNuevo = new Guna.UI2.WinForms.Guna2Button();
            this.btnEditar = new Guna.UI2.WinForms.Guna2Button();
            this.btnRefrescar = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEstablos)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewEstablos
            // 
            this.dataGridViewEstablos.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.dataGridViewEstablos.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewEstablos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewEstablos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewEstablos.EnableHeadersVisualStyles = false;
            this.dataGridViewEstablos.GridColor = System.Drawing.SystemColors.ControlLight;
            this.dataGridViewEstablos.Location = new System.Drawing.Point(177, 152);
            this.dataGridViewEstablos.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridViewEstablos.Name = "dataGridViewEstablos";
            this.dataGridViewEstablos.RowHeadersWidth = 51;
            this.dataGridViewEstablos.RowTemplate.Height = 24;
            this.dataGridViewEstablos.Size = new System.Drawing.Size(1471, 620);
            this.dataGridViewEstablos.TabIndex = 0;
            this.dataGridViewEstablos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewEstablos_CellClick);
            this.dataGridViewEstablos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewEstablos_CellContentClick);
            // 
            // btnAgregarNuevo
            // 
            this.btnAgregarNuevo.Animated = true;
            this.btnAgregarNuevo.AutoRoundedCorners = true;
            this.btnAgregarNuevo.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAgregarNuevo.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAgregarNuevo.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAgregarNuevo.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAgregarNuevo.FillColor = System.Drawing.Color.Teal;
            this.btnAgregarNuevo.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarNuevo.ForeColor = System.Drawing.Color.White;
            this.btnAgregarNuevo.Image = ((System.Drawing.Image)(resources.GetObject("btnAgregarNuevo.Image")));
            this.btnAgregarNuevo.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnAgregarNuevo.ImageSize = new System.Drawing.Size(30, 30);
            this.btnAgregarNuevo.Location = new System.Drawing.Point(1256, 73);
            this.btnAgregarNuevo.Name = "btnAgregarNuevo";
            this.btnAgregarNuevo.Size = new System.Drawing.Size(392, 57);
            this.btnAgregarNuevo.TabIndex = 21;
            this.btnAgregarNuevo.Text = "Agregar nuevo establo";
            this.btnAgregarNuevo.Click += new System.EventHandler(this.btnAgregarNuevo_Click);
            // 
            // btnEditar
            // 
            this.btnEditar.Animated = true;
            this.btnEditar.AutoRoundedCorners = true;
            this.btnEditar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnEditar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnEditar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnEditar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnEditar.FillColor = System.Drawing.Color.Teal;
            this.btnEditar.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditar.ForeColor = System.Drawing.Color.White;
            this.btnEditar.Image = ((System.Drawing.Image)(resources.GetObject("btnEditar.Image")));
            this.btnEditar.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnEditar.ImageSize = new System.Drawing.Size(30, 30);
            this.btnEditar.Location = new System.Drawing.Point(896, 73);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(331, 57);
            this.btnEditar.TabIndex = 22;
            this.btnEditar.Text = "Actualizar";
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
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
            this.btnRefrescar.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefrescar.ForeColor = System.Drawing.Color.White;
            this.btnRefrescar.Image = ((System.Drawing.Image)(resources.GetObject("btnRefrescar.Image")));
            this.btnRefrescar.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnRefrescar.ImageSize = new System.Drawing.Size(30, 30);
            this.btnRefrescar.Location = new System.Drawing.Point(177, 73);
            this.btnRefrescar.Name = "btnRefrescar";
            this.btnRefrescar.Size = new System.Drawing.Size(331, 57);
            this.btnRefrescar.TabIndex = 23;
            this.btnRefrescar.Text = "Refrescar lista";
            this.btnRefrescar.Click += new System.EventHandler(this.btnRefrescar_Click);
            // 
            // FormEstablos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.ClientSize = new System.Drawing.Size(1800, 954);
            this.Controls.Add(this.btnRefrescar);
            this.Controls.Add(this.btnEditar);
            this.Controls.Add(this.btnAgregarNuevo);
            this.Controls.Add(this.dataGridViewEstablos);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "FormEstablos";
            this.Text = "FormEstablos";
            this.Load += new System.EventHandler(this.FormEstablos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEstablos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewEstablos;
        private Guna.UI2.WinForms.Guna2Button btnAgregarNuevo;
        private Guna.UI2.WinForms.Guna2Button btnEditar;
        private Guna.UI2.WinForms.Guna2Button btnRefrescar;
    }
}