namespace ReportesApp
{
    partial class ReporteStockCritico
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
            this.reportViewerCritico = new Microsoft.Reporting.WinForms.ReportViewer();
            this.SuspendLayout();
            // 
            // reportViewerCritico
            // 
            this.reportViewerCritico.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewerCritico.Location = new System.Drawing.Point(0, 0);
            this.reportViewerCritico.Name = "reportViewerCritico";
            this.reportViewerCritico.ServerReport.BearerToken = null;
            this.reportViewerCritico.Size = new System.Drawing.Size(1131, 610);
            this.reportViewerCritico.TabIndex = 0;
            // 
            // ReporteStockCritico
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1131, 610);
            this.Controls.Add(this.reportViewerCritico);
            this.Name = "ReporteStockCritico";
            this.Text = "ReporteStockCritico";
            this.Load += new System.EventHandler(this.ReporteStockCritico_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewerCritico;
    }
}