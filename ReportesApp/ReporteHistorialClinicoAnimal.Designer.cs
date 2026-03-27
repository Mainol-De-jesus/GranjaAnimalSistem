namespace ReportesApp
{
    partial class ReporteHistorialClinicoAnimal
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
            this.reportViewerHistorial = new Microsoft.Reporting.WinForms.ReportViewer();
            this.SuspendLayout();
            // 
            // reportViewerHistorial
            // 
            this.reportViewerHistorial.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewerHistorial.Location = new System.Drawing.Point(0, 0);
            this.reportViewerHistorial.Name = "reportViewerHistorial";
            this.reportViewerHistorial.ServerReport.BearerToken = null;
            this.reportViewerHistorial.Size = new System.Drawing.Size(1187, 740);
            this.reportViewerHistorial.TabIndex = 5;
            // 
            // ReporteHistorialClinicoAnimal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1187, 740);
            this.Controls.Add(this.reportViewerHistorial);
            this.Name = "ReporteHistorialClinicoAnimal";
            this.Text = "ReporteHistorialClinicoAnimal";
            this.Load += new System.EventHandler(this.ReporteHistorialClinicoAnimal_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private Microsoft.Reporting.WinForms.ReportViewer reportViewerHistorial;
    }
}