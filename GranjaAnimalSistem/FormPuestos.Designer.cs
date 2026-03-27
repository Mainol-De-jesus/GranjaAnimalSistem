namespace GranjaAnimalSistem
{
    partial class FormPuestos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPuestos));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.guna2GroupBox1 = new Guna.UI2.WinForms.Guna2GroupBox();
            this.guna2GroupBox2 = new Guna.UI2.WinForms.Guna2GroupBox();
            this.btnGuardarPuesto = new Guna.UI2.WinForms.Guna2Button();
            this.textDescripcionPuesto = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textNombrePuesto = new System.Windows.Forms.TextBox();
            this.textID = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dataGridViewPuestos = new Guna.UI2.WinForms.Guna2DataGridView();
            this.guna2GroupBox1.SuspendLayout();
            this.guna2GroupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPuestos)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2GroupBox1
            // 
            this.guna2GroupBox1.Controls.Add(this.guna2GroupBox2);
            this.guna2GroupBox1.Controls.Add(this.dataGridViewPuestos);
            this.guna2GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2GroupBox1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.guna2GroupBox1.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2GroupBox1.ForeColor = System.Drawing.Color.Black;
            this.guna2GroupBox1.Location = new System.Drawing.Point(0, 0);
            this.guna2GroupBox1.Name = "guna2GroupBox1";
            this.guna2GroupBox1.Size = new System.Drawing.Size(1532, 738);
            this.guna2GroupBox1.TabIndex = 0;
            this.guna2GroupBox1.Text = "Gestion de puestos";
            // 
            // guna2GroupBox2
            // 
            this.guna2GroupBox2.Controls.Add(this.btnGuardarPuesto);
            this.guna2GroupBox2.Controls.Add(this.textDescripcionPuesto);
            this.guna2GroupBox2.Controls.Add(this.label2);
            this.guna2GroupBox2.Controls.Add(this.textNombrePuesto);
            this.guna2GroupBox2.Controls.Add(this.textID);
            this.guna2GroupBox2.Controls.Add(this.label4);
            this.guna2GroupBox2.Controls.Add(this.label3);
            this.guna2GroupBox2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.guna2GroupBox2.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2GroupBox2.ForeColor = System.Drawing.Color.Black;
            this.guna2GroupBox2.Location = new System.Drawing.Point(864, 132);
            this.guna2GroupBox2.Name = "guna2GroupBox2";
            this.guna2GroupBox2.Size = new System.Drawing.Size(581, 466);
            this.guna2GroupBox2.TabIndex = 41;
            this.guna2GroupBox2.Text = "Agregar nuevo puesto";
            this.guna2GroupBox2.Click += new System.EventHandler(this.guna2GroupBox2_Click);
            // 
            // btnGuardarPuesto
            // 
            this.btnGuardarPuesto.Animated = true;
            this.btnGuardarPuesto.AutoRoundedCorners = true;
            this.btnGuardarPuesto.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnGuardarPuesto.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnGuardarPuesto.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnGuardarPuesto.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnGuardarPuesto.FillColor = System.Drawing.Color.Teal;
            this.btnGuardarPuesto.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btnGuardarPuesto.ForeColor = System.Drawing.Color.White;
            this.btnGuardarPuesto.Image = ((System.Drawing.Image)(resources.GetObject("btnGuardarPuesto.Image")));
            this.btnGuardarPuesto.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnGuardarPuesto.ImageSize = new System.Drawing.Size(30, 30);
            this.btnGuardarPuesto.Location = new System.Drawing.Point(38, 356);
            this.btnGuardarPuesto.Name = "btnGuardarPuesto";
            this.btnGuardarPuesto.Size = new System.Drawing.Size(527, 58);
            this.btnGuardarPuesto.TabIndex = 39;
            this.btnGuardarPuesto.Text = "Guardar";
            this.btnGuardarPuesto.Click += new System.EventHandler(this.btnGuardarPuesto_Click);
            // 
            // textDescripcionPuesto
            // 
            this.textDescripcionPuesto.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textDescripcionPuesto.Location = new System.Drawing.Point(38, 290);
            this.textDescripcionPuesto.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textDescripcionPuesto.Name = "textDescripcionPuesto";
            this.textDescripcionPuesto.Size = new System.Drawing.Size(527, 26);
            this.textDescripcionPuesto.TabIndex = 36;
            this.textDescripcionPuesto.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textDescripcionPuesto_KeyPress);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(34, 164);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(198, 26);
            this.label2.TabIndex = 33;
            this.label2.Text = "Nombre del puesto";
            // 
            // textNombrePuesto
            // 
            this.textNombrePuesto.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textNombrePuesto.Location = new System.Drawing.Point(38, 202);
            this.textNombrePuesto.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textNombrePuesto.Name = "textNombrePuesto";
            this.textNombrePuesto.Size = new System.Drawing.Size(392, 26);
            this.textNombrePuesto.TabIndex = 35;
            this.textNombrePuesto.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textNombrePuesto_KeyPress);
            // 
            // textID
            // 
            this.textID.Enabled = false;
            this.textID.Location = new System.Drawing.Point(38, 98);
            this.textID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textID.Name = "textID";
            this.textID.ReadOnly = true;
            this.textID.Size = new System.Drawing.Size(134, 33);
            this.textID.TabIndex = 38;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(34, 65);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(107, 26);
            this.label4.TabIndex = 37;
            this.label4.Text = "Puesto ID";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(34, 252);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(129, 26);
            this.label3.TabIndex = 34;
            this.label3.Text = "Descripcion";
            // 
            // dataGridViewPuestos
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dataGridViewPuestos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewPuestos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewPuestos.ColumnHeadersHeight = 4;
            this.dataGridViewPuestos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewPuestos.DefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridViewPuestos.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dataGridViewPuestos.Location = new System.Drawing.Point(82, 132);
            this.dataGridViewPuestos.Name = "dataGridViewPuestos";
            this.dataGridViewPuestos.RowHeadersVisible = false;
            this.dataGridViewPuestos.RowHeadersWidth = 62;
            this.dataGridViewPuestos.RowTemplate.Height = 28;
            this.dataGridViewPuestos.Size = new System.Drawing.Size(712, 466);
            this.dataGridViewPuestos.TabIndex = 40;
            this.dataGridViewPuestos.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dataGridViewPuestos.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dataGridViewPuestos.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dataGridViewPuestos.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dataGridViewPuestos.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dataGridViewPuestos.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dataGridViewPuestos.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dataGridViewPuestos.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dataGridViewPuestos.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dataGridViewPuestos.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dataGridViewPuestos.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dataGridViewPuestos.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dataGridViewPuestos.ThemeStyle.HeaderStyle.Height = 4;
            this.dataGridViewPuestos.ThemeStyle.ReadOnly = false;
            this.dataGridViewPuestos.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dataGridViewPuestos.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridViewPuestos.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dataGridViewPuestos.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Black;
            this.dataGridViewPuestos.ThemeStyle.RowsStyle.Height = 28;
            this.dataGridViewPuestos.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dataGridViewPuestos.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dataGridViewPuestos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewPuestos_CellClick_1);
            // 
            // FormPuestos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.ClientSize = new System.Drawing.Size(1532, 738);
            this.Controls.Add(this.guna2GroupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "FormPuestos";
            this.Text = "FormPuestos";
            this.Load += new System.EventHandler(this.FormPuestos_Load);
            this.guna2GroupBox1.ResumeLayout(false);
            this.guna2GroupBox2.ResumeLayout(false);
            this.guna2GroupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPuestos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox1;
        private System.Windows.Forms.TextBox textID;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textDescripcionPuesto;
        private System.Windows.Forms.TextBox textNombrePuesto;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2Button btnGuardarPuesto;
        private Guna.UI2.WinForms.Guna2DataGridView dataGridViewPuestos;
        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox2;
    }
}