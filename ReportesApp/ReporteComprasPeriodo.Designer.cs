namespace ReportesApp
{
    partial class ReporteComprasPeriodo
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.dtpInicio = new System.Windows.Forms.DateTimePicker();
            this.dtpFin = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnGenrar = new System.Windows.Forms.Button();
            this.reportViewerCompras = new Microsoft.Reporting.WinForms.ReportViewer();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnGenrar);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.dtpFin);
            this.panel1.Controls.Add(this.dtpInicio);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1064, 100);
            this.panel1.TabIndex = 0;
            // 
            // dtpInicio
            // 
            this.dtpInicio.Location = new System.Drawing.Point(90, 50);
            this.dtpInicio.Name = "dtpInicio";
            this.dtpInicio.Size = new System.Drawing.Size(200, 26);
            this.dtpInicio.TabIndex = 0;
            // 
            // dtpFin
            // 
            this.dtpFin.Location = new System.Drawing.Point(370, 50);
            this.dtpFin.Name = "dtpFin";
            this.dtpFin.Size = new System.Drawing.Size(200, 26);
            this.dtpFin.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(312, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Hasta";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(28, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "Desde";
            // 
            // btnGenrar
            // 
            this.btnGenrar.Location = new System.Drawing.Point(607, 44);
            this.btnGenrar.Name = "btnGenrar";
            this.btnGenrar.Size = new System.Drawing.Size(203, 41);
            this.btnGenrar.TabIndex = 4;
            this.btnGenrar.Text = "Generar reporte";
            this.btnGenrar.UseVisualStyleBackColor = true;
            this.btnGenrar.Click += new System.EventHandler(this.btnGenrar_Click);
            // 
            // reportViewerCompras
            // 
            this.reportViewerCompras.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewerCompras.Location = new System.Drawing.Point(0, 100);
            this.reportViewerCompras.Name = "reportViewerCompras";
            this.reportViewerCompras.ServerReport.BearerToken = null;
            this.reportViewerCompras.Size = new System.Drawing.Size(1064, 566);
            this.reportViewerCompras.TabIndex = 1;
            // 
            // ReporteComprasPeriodo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1064, 666);
            this.Controls.Add(this.reportViewerCompras);
            this.Controls.Add(this.panel1);
            this.Name = "ReporteComprasPeriodo";
            this.Text = "ReporteComprasPeriodo";
            this.Load += new System.EventHandler(this.ReporteComprasPeriodo_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DateTimePicker dtpInicio;
        private System.Windows.Forms.Button btnGenrar;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpFin;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewerCompras;
    }
}