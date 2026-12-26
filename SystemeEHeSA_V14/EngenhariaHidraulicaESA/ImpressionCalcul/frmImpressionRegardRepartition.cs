using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace EngenhariaHidraulicaESA.ImpressionCalcul
{
    public partial class frmImpressionRegardRepartition : Form
    {
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
    
        public frmImpressionRegardRepartition()
        {
            InitializeComponent();
            
        }

        private void InitializeComponent()
        {
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.SuspendLayout();
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "EngenhariaHidraulicaESA.ImpressionCalcul.ImpressionRegardRepartition.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(1073, 452);
            this.reportViewer1.TabIndex = 0;
            // 
            // frmImpressionRegardRepartition
            // 
            this.ClientSize = new System.Drawing.Size(1073, 452);
            this.Controls.Add(this.reportViewer1);
            this.Name = "frmImpressionRegardRepartition";
            this.Load += new System.EventHandler(this.frmImpressionRegardRepartition_Load);
            this.ResumeLayout(false);

        }

        private void frmImpressionRegardRepartition_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
        }

    }
}
