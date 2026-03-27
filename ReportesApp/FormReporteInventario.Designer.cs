namespace ReportesApp
{
    partial class FormReporteInventario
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
            this.reportViewerInventario = new Microsoft.Reporting.WinForms.ReportViewer();
            this.SuspendLayout();
            // 
            // reportViewerInventario
            // 
            this.reportViewerInventario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewerInventario.Location = new System.Drawing.Point(0, 0);
            this.reportViewerInventario.Name = "reportViewerInventario";
            this.reportViewerInventario.ServerReport.BearerToken = null;
            this.reportViewerInventario.Size = new System.Drawing.Size(1297, 645);
            this.reportViewerInventario.TabIndex = 0;
            // 
            // FormReporteInventario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1297, 645);
            this.Controls.Add(this.reportViewerInventario);
            this.Name = "FormReporteInventario";
            this.Text = "FormReporteInventario";
            this.Load += new System.EventHandler(this.FormReporteInventario_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewerInventario;
    }
}