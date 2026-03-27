namespace ReportesApp
{
    partial class ReporteUbicacionFisica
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
            this.reportViewerUbicacion = new Microsoft.Reporting.WinForms.ReportViewer();
            this.SuspendLayout();
            // 
            // reportViewerUbicacion
            // 
            this.reportViewerUbicacion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewerUbicacion.Location = new System.Drawing.Point(0, 0);
            this.reportViewerUbicacion.Name = "reportViewerUbicacion";
            this.reportViewerUbicacion.ServerReport.BearerToken = null;
            this.reportViewerUbicacion.Size = new System.Drawing.Size(1132, 702);
            this.reportViewerUbicacion.TabIndex = 0;
            // 
            // ReporteUbicacionFisica
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1132, 702);
            this.Controls.Add(this.reportViewerUbicacion);
            this.Name = "ReporteUbicacionFisica";
            this.Text = "ReporteUbicacionFisica";
            this.Load += new System.EventHandler(this.ReporteUbicacionFisica_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewerUbicacion;
    }
}