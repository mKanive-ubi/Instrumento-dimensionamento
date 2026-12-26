using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace EngenhariaHidraulicaESA
{
    public partial class ImpressionNoueInfiltration : Form
    {
        public ImpressionNoueInfiltration(string typenoue, string longueur, string largeur,
                                            string hauteur, string volume)
        {
            InitializeComponent();
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.ReportEmbeddedResource =
                "EngenhariaHidraulicaESA.ImpressionCalcul.ImpressionNouInfiltration.rdlc";
            
            Microsoft.Reporting.WinForms.ReportParameter[] p= new
                    Microsoft.Reporting.WinForms.ReportParameter[5];

            p[0] = new Microsoft.Reporting.WinForms.ReportParameter("typenoue", typenoue);
            p[1] = new Microsoft.Reporting.WinForms.ReportParameter("longueur", longueur);
            p[2] = new Microsoft.Reporting.WinForms.ReportParameter("largeur", largeur);
            p[3] = new Microsoft.Reporting.WinForms.ReportParameter("hauteur", hauteur);
            p[4] = new Microsoft.Reporting.WinForms.ReportParameter("volume", volume);
            
            reportViewer1.LocalReport.SetParameters(p);
            reportViewer1.LocalReport.Refresh();
            reportViewer1.RefreshReport();
        }

        private void ImpressionNoueInfiltration_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
        }
    }
}
