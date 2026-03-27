namespace GranjaAnimalSistem
{
    partial class FormRegistroAnimales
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRegistroAnimales));
            this.comboBoxSexo = new System.Windows.Forms.ComboBox();
            this.textNombreAnimal = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.comboBoxProcedencia = new System.Windows.Forms.ComboBox();
            this.AnimalID = new System.Windows.Forms.Label();
            this.textAnimalID = new System.Windows.Forms.TextBox();
            this.comboBoxRaza = new System.Windows.Forms.ComboBox();
            this.textPesoAnimal = new System.Windows.Forms.TextBox();
            this.comboBoxEspecie = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.guna2GroupBox2 = new Guna.UI2.WinForms.Guna2GroupBox();
            this.guna2ControlBox1 = new Guna.UI2.WinForms.Guna2ControlBox();
            this.btnActualizar = new Guna.UI2.WinForms.Guna2Button();
            this.toggleEditar = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            this.btnGuardar = new Guna.UI2.WinForms.Guna2Button();
            this.labelEditar = new System.Windows.Forms.Label();
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.guna2GroupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // comboBoxSexo
            // 
            this.comboBoxSexo.BackColor = System.Drawing.Color.White;
            this.comboBoxSexo.FormattingEnabled = true;
            this.comboBoxSexo.Location = new System.Drawing.Point(464, 327);
            this.comboBoxSexo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.comboBoxSexo.Name = "comboBoxSexo";
            this.comboBoxSexo.Size = new System.Drawing.Size(192, 36);
            this.comboBoxSexo.TabIndex = 27;
            // 
            // textNombreAnimal
            // 
            this.textNombreAnimal.BackColor = System.Drawing.Color.White;
            this.textNombreAnimal.Location = new System.Drawing.Point(67, 240);
            this.textNombreAnimal.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textNombreAnimal.Name = "textNombreAnimal";
            this.textNombreAnimal.Size = new System.Drawing.Size(308, 36);
            this.textNombreAnimal.TabIndex = 26;
            this.textNombreAnimal.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textNombreAnimal_KeyPress);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(62, 191);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 28);
            this.label2.TabIndex = 25;
            this.label2.Text = "Nombre";
            // 
            // comboBoxProcedencia
            // 
            this.comboBoxProcedencia.BackColor = System.Drawing.Color.White;
            this.comboBoxProcedencia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxProcedencia.FormattingEnabled = true;
            this.comboBoxProcedencia.Location = new System.Drawing.Point(464, 234);
            this.comboBoxProcedencia.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.comboBoxProcedencia.Name = "comboBoxProcedencia";
            this.comboBoxProcedencia.Size = new System.Drawing.Size(308, 36);
            this.comboBoxProcedencia.TabIndex = 24;
            // 
            // AnimalID
            // 
            this.AnimalID.AutoSize = true;
            this.AnimalID.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AnimalID.ForeColor = System.Drawing.Color.White;
            this.AnimalID.Location = new System.Drawing.Point(62, 99);
            this.AnimalID.Name = "AnimalID";
            this.AnimalID.Size = new System.Drawing.Size(112, 28);
            this.AnimalID.TabIndex = 23;
            this.AnimalID.Text = "AnimalID";
            // 
            // textAnimalID
            // 
            this.textAnimalID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.textAnimalID.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textAnimalID.Enabled = false;
            this.textAnimalID.Location = new System.Drawing.Point(67, 135);
            this.textAnimalID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textAnimalID.Name = "textAnimalID";
            this.textAnimalID.Size = new System.Drawing.Size(148, 29);
            this.textAnimalID.TabIndex = 22;
            // 
            // comboBoxRaza
            // 
            this.comboBoxRaza.BackColor = System.Drawing.Color.White;
            this.comboBoxRaza.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxRaza.FormattingEnabled = true;
            this.comboBoxRaza.Location = new System.Drawing.Point(67, 447);
            this.comboBoxRaza.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.comboBoxRaza.Name = "comboBoxRaza";
            this.comboBoxRaza.Size = new System.Drawing.Size(308, 36);
            this.comboBoxRaza.TabIndex = 20;
            // 
            // textPesoAnimal
            // 
            this.textPesoAnimal.BackColor = System.Drawing.Color.White;
            this.textPesoAnimal.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textPesoAnimal.Location = new System.Drawing.Point(464, 454);
            this.textPesoAnimal.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textPesoAnimal.Name = "textPesoAnimal";
            this.textPesoAnimal.Size = new System.Drawing.Size(197, 29);
            this.textPesoAnimal.TabIndex = 10;
            this.textPesoAnimal.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textPesoAnimal_KeyPress);
            // 
            // comboBoxEspecie
            // 
            this.comboBoxEspecie.BackColor = System.Drawing.Color.White;
            this.comboBoxEspecie.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxEspecie.FormattingEnabled = true;
            this.comboBoxEspecie.Location = new System.Drawing.Point(67, 344);
            this.comboBoxEspecie.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.comboBoxEspecie.Name = "comboBoxEspecie";
            this.comboBoxEspecie.Size = new System.Drawing.Size(308, 36);
            this.comboBoxEspecie.TabIndex = 8;
            this.comboBoxEspecie.SelectedIndexChanged += new System.EventHandler(this.comboBoxEspecie_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label4.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label4.Location = new System.Drawing.Point(62, 402);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 28);
            this.label4.TabIndex = 19;
            this.label4.Text = "Raza";
            this.label4.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label8.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label8.Location = new System.Drawing.Point(460, 402);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(63, 28);
            this.label8.TabIndex = 16;
            this.label8.Text = "Peso";
            this.label8.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label1.Location = new System.Drawing.Point(459, 295);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 28);
            this.label1.TabIndex = 0;
            this.label1.Text = "Sexo";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label3.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label3.Location = new System.Drawing.Point(459, 191);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(146, 28);
            this.label3.TabIndex = 2;
            this.label3.Text = "Procedencia";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label6.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label6.Location = new System.Drawing.Point(62, 295);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(97, 28);
            this.label6.TabIndex = 6;
            this.label6.Text = "Especie";
            this.label6.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // guna2GroupBox2
            // 
            this.guna2GroupBox2.Controls.Add(this.guna2ControlBox1);
            this.guna2GroupBox2.Controls.Add(this.btnActualizar);
            this.guna2GroupBox2.Controls.Add(this.toggleEditar);
            this.guna2GroupBox2.Controls.Add(this.btnGuardar);
            this.guna2GroupBox2.Controls.Add(this.labelEditar);
            this.guna2GroupBox2.Controls.Add(this.comboBoxSexo);
            this.guna2GroupBox2.Controls.Add(this.label8);
            this.guna2GroupBox2.Controls.Add(this.AnimalID);
            this.guna2GroupBox2.Controls.Add(this.label1);
            this.guna2GroupBox2.Controls.Add(this.comboBoxEspecie);
            this.guna2GroupBox2.Controls.Add(this.label3);
            this.guna2GroupBox2.Controls.Add(this.label6);
            this.guna2GroupBox2.Controls.Add(this.comboBoxProcedencia);
            this.guna2GroupBox2.Controls.Add(this.textNombreAnimal);
            this.guna2GroupBox2.Controls.Add(this.textPesoAnimal);
            this.guna2GroupBox2.Controls.Add(this.comboBoxRaza);
            this.guna2GroupBox2.Controls.Add(this.label2);
            this.guna2GroupBox2.Controls.Add(this.label4);
            this.guna2GroupBox2.Controls.Add(this.textAnimalID);
            this.guna2GroupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2GroupBox2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.guna2GroupBox2.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2GroupBox2.ForeColor = System.Drawing.Color.Black;
            this.guna2GroupBox2.Location = new System.Drawing.Point(0, 0);
            this.guna2GroupBox2.Name = "guna2GroupBox2";
            this.guna2GroupBox2.Size = new System.Drawing.Size(824, 702);
            this.guna2GroupBox2.TabIndex = 35;
            this.guna2GroupBox2.Text = "Registro de animales";
            // 
            // guna2ControlBox1
            // 
            this.guna2ControlBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2ControlBox1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.guna2ControlBox1.IconColor = System.Drawing.Color.Black;
            this.guna2ControlBox1.Location = new System.Drawing.Point(776, 12);
            this.guna2ControlBox1.Name = "guna2ControlBox1";
            this.guna2ControlBox1.Size = new System.Drawing.Size(45, 28);
            this.guna2ControlBox1.TabIndex = 36;
            // 
            // btnActualizar
            // 
            this.btnActualizar.Animated = true;
            this.btnActualizar.AutoRoundedCorners = true;
            this.btnActualizar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnActualizar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnActualizar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnActualizar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnActualizar.FillColor = System.Drawing.Color.Teal;
            this.btnActualizar.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActualizar.ForeColor = System.Drawing.Color.White;
            this.btnActualizar.Image = ((System.Drawing.Image)(resources.GetObject("btnActualizar.Image")));
            this.btnActualizar.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnActualizar.ImageSize = new System.Drawing.Size(30, 30);
            this.btnActualizar.Location = new System.Drawing.Point(423, 561);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(330, 70);
            this.btnActualizar.TabIndex = 35;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // toggleEditar
            // 
            this.toggleEditar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.toggleEditar.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.toggleEditar.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.toggleEditar.CheckedState.InnerBorderColor = System.Drawing.Color.White;
            this.toggleEditar.CheckedState.InnerColor = System.Drawing.Color.White;
            this.toggleEditar.Location = new System.Drawing.Point(605, 80);
            this.toggleEditar.Name = "toggleEditar";
            this.toggleEditar.Size = new System.Drawing.Size(56, 29);
            this.toggleEditar.TabIndex = 33;
            this.toggleEditar.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.toggleEditar.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.toggleEditar.UncheckedState.InnerBorderColor = System.Drawing.Color.White;
            this.toggleEditar.UncheckedState.InnerColor = System.Drawing.Color.White;
            this.toggleEditar.CheckedChanged += new System.EventHandler(this.toggleEditar_CheckedChanged);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Animated = true;
            this.btnGuardar.AutoRoundedCorners = true;
            this.btnGuardar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnGuardar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnGuardar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnGuardar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnGuardar.FillColor = System.Drawing.Color.Teal;
            this.btnGuardar.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Image = ((System.Drawing.Image)(resources.GetObject("btnGuardar.Image")));
            this.btnGuardar.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnGuardar.ImageSize = new System.Drawing.Size(25, 25);
            this.btnGuardar.Location = new System.Drawing.Point(67, 561);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(334, 70);
            this.btnGuardar.TabIndex = 32;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // labelEditar
            // 
            this.labelEditar.AutoSize = true;
            this.labelEditar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.labelEditar.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEditar.ForeColor = System.Drawing.Color.White;
            this.labelEditar.Location = new System.Drawing.Point(667, 80);
            this.labelEditar.Name = "labelEditar";
            this.labelEditar.Size = new System.Drawing.Size(124, 21);
            this.labelEditar.TabIndex = 34;
            this.labelEditar.Text = "Editar campos";
            // 
            // guna2BorderlessForm1
            // 
            this.guna2BorderlessForm1.BorderRadius = 40;
            this.guna2BorderlessForm1.ContainerControl = this;
            this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // FormRegistroAnimales
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.ClientSize = new System.Drawing.Size(824, 702);
            this.Controls.Add(this.guna2GroupBox2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "FormRegistroAnimales";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormRegistroAnimales";
            this.Load += new System.EventHandler(this.FormRegistroAnimales_Load);
            this.guna2GroupBox2.ResumeLayout(false);
            this.guna2GroupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textPesoAnimal;
        private System.Windows.Forms.ComboBox comboBoxEspecie;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox comboBoxRaza;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label AnimalID;
        private System.Windows.Forms.TextBox textAnimalID;
        private System.Windows.Forms.ComboBox comboBoxProcedencia;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textNombreAnimal;
        private System.Windows.Forms.ComboBox comboBoxSexo;
        private Guna.UI2.WinForms.Guna2Button btnGuardar;
        private Guna.UI2.WinForms.Guna2ToggleSwitch toggleEditar;
        private System.Windows.Forms.Label labelEditar;
        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox2;
        private Guna.UI2.WinForms.Guna2Button btnActualizar;
        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox1;
    }
}