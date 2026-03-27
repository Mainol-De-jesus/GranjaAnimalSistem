namespace GranjaAnimalSistem
{
    partial class FormAnimales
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAnimales));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.guna2GroupBox1 = new Guna.UI2.WinForms.Guna2GroupBox();
            this.btnVerEstadoSalud = new Guna.UI2.WinForms.Guna2Button();
            this.btnAplicarVacuna = new Guna.UI2.WinForms.Guna2Button();
            this.cmbRaza = new System.Windows.Forms.ComboBox();
            this.cmbEspecie = new System.Windows.Forms.ComboBox();
            this.dataGridAnimales = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnAsignarEstablo = new Guna.UI2.WinForms.Guna2Button();
            this.btnCrearDiagnostico = new Guna.UI2.WinForms.Guna2Button();
            this.btnSalidaAnimal = new Guna.UI2.WinForms.Guna2Button();
            this.txtID = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnBuscar = new Guna.UI2.WinForms.Guna2Button();
            this.btnAgregarNuevoAnimal = new Guna.UI2.WinForms.Guna2GradientButton();
            this.guna2GroupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridAnimales)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2GroupBox1
            // 
            this.guna2GroupBox1.Controls.Add(this.btnVerEstadoSalud);
            this.guna2GroupBox1.Controls.Add(this.btnAplicarVacuna);
            this.guna2GroupBox1.Controls.Add(this.cmbRaza);
            this.guna2GroupBox1.Controls.Add(this.cmbEspecie);
            this.guna2GroupBox1.Controls.Add(this.dataGridAnimales);
            this.guna2GroupBox1.Controls.Add(this.label3);
            this.guna2GroupBox1.Controls.Add(this.label2);
            this.guna2GroupBox1.Controls.Add(this.label1);
            this.guna2GroupBox1.Controls.Add(this.btnAsignarEstablo);
            this.guna2GroupBox1.Controls.Add(this.btnCrearDiagnostico);
            this.guna2GroupBox1.Controls.Add(this.btnSalidaAnimal);
            this.guna2GroupBox1.Controls.Add(this.txtID);
            this.guna2GroupBox1.Controls.Add(this.btnBuscar);
            this.guna2GroupBox1.Controls.Add(this.btnAgregarNuevoAnimal);
            this.guna2GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2GroupBox1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.guna2GroupBox1.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2GroupBox1.ForeColor = System.Drawing.Color.Black;
            this.guna2GroupBox1.Location = new System.Drawing.Point(0, 0);
            this.guna2GroupBox1.Name = "guna2GroupBox1";
            this.guna2GroupBox1.Size = new System.Drawing.Size(1764, 923);
            this.guna2GroupBox1.TabIndex = 15;
            this.guna2GroupBox1.Text = "Gestion de animales";
            // 
            // btnVerEstadoSalud
            // 
            this.btnVerEstadoSalud.Animated = true;
            this.btnVerEstadoSalud.AutoRoundedCorners = true;
            this.btnVerEstadoSalud.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnVerEstadoSalud.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnVerEstadoSalud.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnVerEstadoSalud.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnVerEstadoSalud.FillColor = System.Drawing.Color.Teal;
            this.btnVerEstadoSalud.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVerEstadoSalud.ForeColor = System.Drawing.Color.White;
            this.btnVerEstadoSalud.Image = ((System.Drawing.Image)(resources.GetObject("btnVerEstadoSalud.Image")));
            this.btnVerEstadoSalud.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnVerEstadoSalud.ImageSize = new System.Drawing.Size(25, 25);
            this.btnVerEstadoSalud.Location = new System.Drawing.Point(1434, 234);
            this.btnVerEstadoSalud.Name = "btnVerEstadoSalud";
            this.btnVerEstadoSalud.Size = new System.Drawing.Size(303, 46);
            this.btnVerEstadoSalud.TabIndex = 36;
            this.btnVerEstadoSalud.Text = "Ver estado de salud";
            this.btnVerEstadoSalud.Click += new System.EventHandler(this.btnVerEstadoSalud_Click);
            // 
            // btnAplicarVacuna
            // 
            this.btnAplicarVacuna.Animated = true;
            this.btnAplicarVacuna.AutoRoundedCorners = true;
            this.btnAplicarVacuna.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAplicarVacuna.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAplicarVacuna.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAplicarVacuna.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAplicarVacuna.FillColor = System.Drawing.Color.Teal;
            this.btnAplicarVacuna.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAplicarVacuna.ForeColor = System.Drawing.Color.White;
            this.btnAplicarVacuna.Image = ((System.Drawing.Image)(resources.GetObject("btnAplicarVacuna.Image")));
            this.btnAplicarVacuna.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnAplicarVacuna.ImageSize = new System.Drawing.Size(40, 40);
            this.btnAplicarVacuna.Location = new System.Drawing.Point(712, 234);
            this.btnAplicarVacuna.Name = "btnAplicarVacuna";
            this.btnAplicarVacuna.Size = new System.Drawing.Size(326, 46);
            this.btnAplicarVacuna.TabIndex = 35;
            this.btnAplicarVacuna.Text = "Vacunar animal";
            this.btnAplicarVacuna.Click += new System.EventHandler(this.btnAplicarVacuna_Click);
            // 
            // cmbRaza
            // 
            this.cmbRaza.FormattingEnabled = true;
            this.cmbRaza.Location = new System.Drawing.Point(532, 118);
            this.cmbRaza.Name = "cmbRaza";
            this.cmbRaza.Size = new System.Drawing.Size(230, 36);
            this.cmbRaza.TabIndex = 34;
            // 
            // cmbEspecie
            // 
            this.cmbEspecie.FormattingEnabled = true;
            this.cmbEspecie.Location = new System.Drawing.Point(275, 118);
            this.cmbEspecie.Name = "cmbEspecie";
            this.cmbEspecie.Size = new System.Drawing.Size(234, 36);
            this.cmbEspecie.TabIndex = 33;
            this.cmbEspecie.SelectedIndexChanged += new System.EventHandler(this.cmbEspecie_SelectedIndexChanged);
            // 
            // dataGridAnimales
            // 
            this.dataGridAnimales.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.dataGridAnimales.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridAnimales.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridAnimales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridAnimales.EnableHeadersVisualStyles = false;
            this.dataGridAnimales.Location = new System.Drawing.Point(23, 286);
            this.dataGridAnimales.Name = "dataGridAnimales";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridAnimales.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridAnimales.RowHeadersVisible = false;
            this.dataGridAnimales.RowHeadersWidth = 62;
            this.dataGridAnimales.RowTemplate.Height = 28;
            this.dataGridAnimales.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridAnimales.Size = new System.Drawing.Size(1714, 559);
            this.dataGridAnimales.TabIndex = 32;
            this.dataGridAnimales.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridAnimales_CellClick_1);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(18, 77);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(36, 28);
            this.label3.TabIndex = 31;
            this.label3.Text = "ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(527, 77);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 28);
            this.label2.TabIndex = 30;
            this.label2.Text = "Raza";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(270, 77);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 28);
            this.label1.TabIndex = 29;
            this.label1.Text = "Especie";
            // 
            // btnAsignarEstablo
            // 
            this.btnAsignarEstablo.Animated = true;
            this.btnAsignarEstablo.AutoRoundedCorners = true;
            this.btnAsignarEstablo.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAsignarEstablo.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAsignarEstablo.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAsignarEstablo.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAsignarEstablo.FillColor = System.Drawing.Color.Teal;
            this.btnAsignarEstablo.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAsignarEstablo.ForeColor = System.Drawing.Color.White;
            this.btnAsignarEstablo.Image = ((System.Drawing.Image)(resources.GetObject("btnAsignarEstablo.Image")));
            this.btnAsignarEstablo.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnAsignarEstablo.ImageSize = new System.Drawing.Size(25, 25);
            this.btnAsignarEstablo.Location = new System.Drawing.Point(23, 234);
            this.btnAsignarEstablo.Name = "btnAsignarEstablo";
            this.btnAsignarEstablo.Size = new System.Drawing.Size(308, 46);
            this.btnAsignarEstablo.TabIndex = 26;
            this.btnAsignarEstablo.Text = "Asignar establo";
            this.btnAsignarEstablo.Click += new System.EventHandler(this.btnAsignarEstablo_Click_1);
            // 
            // btnCrearDiagnostico
            // 
            this.btnCrearDiagnostico.Animated = true;
            this.btnCrearDiagnostico.AutoRoundedCorners = true;
            this.btnCrearDiagnostico.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCrearDiagnostico.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCrearDiagnostico.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCrearDiagnostico.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCrearDiagnostico.FillColor = System.Drawing.Color.Teal;
            this.btnCrearDiagnostico.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCrearDiagnostico.ForeColor = System.Drawing.Color.White;
            this.btnCrearDiagnostico.Image = ((System.Drawing.Image)(resources.GetObject("btnCrearDiagnostico.Image")));
            this.btnCrearDiagnostico.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnCrearDiagnostico.ImageSize = new System.Drawing.Size(25, 25);
            this.btnCrearDiagnostico.Location = new System.Drawing.Point(350, 234);
            this.btnCrearDiagnostico.Name = "btnCrearDiagnostico";
            this.btnCrearDiagnostico.Size = new System.Drawing.Size(346, 46);
            this.btnCrearDiagnostico.TabIndex = 25;
            this.btnCrearDiagnostico.Text = "Crear un diagnostico";
            this.btnCrearDiagnostico.Click += new System.EventHandler(this.btnCrearDiagnostico_Click);
            // 
            // btnSalidaAnimal
            // 
            this.btnSalidaAnimal.Animated = true;
            this.btnSalidaAnimal.AutoRoundedCorners = true;
            this.btnSalidaAnimal.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSalidaAnimal.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSalidaAnimal.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSalidaAnimal.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSalidaAnimal.FillColor = System.Drawing.Color.Teal;
            this.btnSalidaAnimal.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalidaAnimal.ForeColor = System.Drawing.Color.White;
            this.btnSalidaAnimal.Image = ((System.Drawing.Image)(resources.GetObject("btnSalidaAnimal.Image")));
            this.btnSalidaAnimal.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnSalidaAnimal.ImageSize = new System.Drawing.Size(25, 25);
            this.btnSalidaAnimal.Location = new System.Drawing.Point(1059, 234);
            this.btnSalidaAnimal.Name = "btnSalidaAnimal";
            this.btnSalidaAnimal.Size = new System.Drawing.Size(346, 46);
            this.btnSalidaAnimal.TabIndex = 24;
            this.btnSalidaAnimal.Text = "Dar salida a este animal";
            this.btnSalidaAnimal.Click += new System.EventHandler(this.btnSalidaAnimal_Click_1);
            // 
            // txtID
            // 
            this.txtID.Animated = true;
            this.txtID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtID.DefaultText = "";
            this.txtID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtID.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtID.Location = new System.Drawing.Point(23, 118);
            this.txtID.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtID.Name = "txtID";
            this.txtID.PlaceholderForeColor = System.Drawing.Color.Black;
            this.txtID.PlaceholderText = "Buscar por ID";
            this.txtID.SelectedText = "";
            this.txtID.Size = new System.Drawing.Size(233, 36);
            this.txtID.TabIndex = 18;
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
            this.btnBuscar.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnBuscar.Location = new System.Drawing.Point(806, 103);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(173, 51);
            this.btnBuscar.TabIndex = 17;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click_1);
            // 
            // btnAgregarNuevoAnimal
            // 
            this.btnAgregarNuevoAnimal.Animated = true;
            this.btnAgregarNuevoAnimal.AutoRoundedCorners = true;
            this.btnAgregarNuevoAnimal.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAgregarNuevoAnimal.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAgregarNuevoAnimal.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAgregarNuevoAnimal.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAgregarNuevoAnimal.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAgregarNuevoAnimal.FillColor = System.Drawing.Color.Teal;
            this.btnAgregarNuevoAnimal.FillColor2 = System.Drawing.Color.Teal;
            this.btnAgregarNuevoAnimal.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btnAgregarNuevoAnimal.ForeColor = System.Drawing.Color.White;
            this.btnAgregarNuevoAnimal.Image = ((System.Drawing.Image)(resources.GetObject("btnAgregarNuevoAnimal.Image")));
            this.btnAgregarNuevoAnimal.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnAgregarNuevoAnimal.ImageSize = new System.Drawing.Size(30, 30);
            this.btnAgregarNuevoAnimal.Location = new System.Drawing.Point(1038, 103);
            this.btnAgregarNuevoAnimal.Name = "btnAgregarNuevoAnimal";
            this.btnAgregarNuevoAnimal.Size = new System.Drawing.Size(394, 64);
            this.btnAgregarNuevoAnimal.TabIndex = 16;
            this.btnAgregarNuevoAnimal.Text = "Agregar nuevo animal";
            this.btnAgregarNuevoAnimal.Click += new System.EventHandler(this.btnAgregarNuevoAnimal_Click_1);
            // 
            // FormAnimales
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.ClientSize = new System.Drawing.Size(1764, 923);
            this.Controls.Add(this.guna2GroupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormAnimales";
            this.Load += new System.EventHandler(this.FormAnimales_Load);
            this.guna2GroupBox1.ResumeLayout(false);
            this.guna2GroupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridAnimales)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox1;
        private Guna.UI2.WinForms.Guna2Button btnAsignarEstablo;
        private Guna.UI2.WinForms.Guna2Button btnCrearDiagnostico;
        private Guna.UI2.WinForms.Guna2Button btnSalidaAnimal;
        private Guna.UI2.WinForms.Guna2TextBox txtID;
        private Guna.UI2.WinForms.Guna2Button btnBuscar;
        private Guna.UI2.WinForms.Guna2GradientButton btnAgregarNuevoAnimal;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridAnimales;
        private System.Windows.Forms.ComboBox cmbEspecie;
        private System.Windows.Forms.ComboBox cmbRaza;
        private Guna.UI2.WinForms.Guna2Button btnAplicarVacuna;
        private Guna.UI2.WinForms.Guna2Button btnVerEstadoSalud;
    }
}