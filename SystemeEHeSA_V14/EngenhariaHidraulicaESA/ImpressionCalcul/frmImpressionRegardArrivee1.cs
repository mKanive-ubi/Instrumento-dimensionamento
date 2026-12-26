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
    public partial class frmImpressionRegardArrivee1 : Form
    {
        public frmImpressionRegardArrivee1(string formgeom,
                                            string hauteur, string rayon,string volume)
        {
            InitializeComponent();
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.ReportEmbeddedResource =
                "EngenhariaHidraulicaESA.ImpressionCalcul.ImpressionRegardArrivee1.rdlc";

            Microsoft.Reporting.WinForms.ReportParameter[] p = new
                    Microsoft.Reporting.WinForms.ReportParameter[4];

            p[0] = new Microsoft.Reporting.WinForms.ReportParameter("formegeom", formgeom);
            p[1] = new Microsoft.Reporting.WinForms.ReportParameter("hauteur", hauteur);
            p[2] = new Microsoft.Reporting.WinForms.ReportParameter("rayon", rayon);
            p[3] = new Microsoft.Reporting.WinForms.ReportParameter("volume", volume);

            reportViewer1.LocalReport.SetParameters(p);
            reportViewer1.LocalReport.Refresh();
            reportViewer1.RefreshReport();
        }

        private void frmImpressionRegardArrivee1_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
        }
    }
}
