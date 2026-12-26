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
    public partial class frmRegardRepartitionCylindre : Form
    {
        public frmRegardRepartitionCylindre(string typerepartition, string hauteur, string rayon,string volume)
        {
            InitializeComponent();

            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.ReportEmbeddedResource =
                "EngenhariaHidraulicaESA.ImpressionCalcul.ImpressionRegardRepartition1.rdlc";

            Microsoft.Reporting.WinForms.ReportParameter[] p = new
                    Microsoft.Reporting.WinForms.ReportParameter[4];

            p[0] = new Microsoft.Reporting.WinForms.ReportParameter("typerepart", typerepartition);
            p[1] = new Microsoft.Reporting.WinForms.ReportParameter("hauteur", hauteur);
            p[2] = new Microsoft.Reporting.WinForms.ReportParameter("rayon", rayon);
            p[3] = new Microsoft.Reporting.WinForms.ReportParameter("volume", volume);

            reportViewer1.LocalReport.SetParameters(p);
            reportViewer1.LocalReport.Refresh();
            reportViewer1.RefreshReport();

        }

        private void frmRegardRepartitionCylindre_Load(object sender, EventArgs e)
        {

            try
            {
                this.reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {

                MessageBox.Show("Impossible de charger le rapport. \n" + ex.Message);
            }
        }
    }
}
