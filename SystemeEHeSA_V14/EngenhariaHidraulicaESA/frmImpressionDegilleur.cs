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
    public partial class frmImpressionDegilleur : Form
    {
        public frmImpressionDegilleur(string typegrille, string epaisseurbarreau,
            string espacelibre, string vitessefluide, string debitpointe,
            string coefficientcolmatage, string forme, string coefficientforme,
            string angle, string tiranteau, string longueur, string largeur,
            string hauteur, string surface, string rapportespaceepaisseur,
            string pertecharge)
        {
            InitializeComponent();
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.ReportEmbeddedResource =
                "EngenhariaHidraulicaESA.ImpressionDegrilleur.rdlc";

            Microsoft.Reporting.WinForms.ReportParameter[] p = new
                    Microsoft.Reporting.WinForms.ReportParameter[16];

            p[0] = new Microsoft.Reporting.WinForms.ReportParameter("typegrille", typegrille);
            p[1] = new Microsoft.Reporting.WinForms.ReportParameter("epaisseurbarreau", epaisseurbarreau);
            p[2] = new Microsoft.Reporting.WinForms.ReportParameter("espacelibre", espacelibre);
            p[3] = new Microsoft.Reporting.WinForms.ReportParameter("vitessefluide", vitessefluide);
            p[4] = new Microsoft.Reporting.WinForms.ReportParameter("debitpointe", debitpointe);
            p[5] = new Microsoft.Reporting.WinForms.ReportParameter("coefficientcolmatage", coefficientcolmatage);
            p[6] = new Microsoft.Reporting.WinForms.ReportParameter("forme", forme);
            p[7] = new Microsoft.Reporting.WinForms.ReportParameter("coeficientforme", coefficientforme);
            p[8] = new Microsoft.Reporting.WinForms.ReportParameter("angle", angle);
            p[9] = new Microsoft.Reporting.WinForms.ReportParameter("tiranteau", tiranteau);
            p[10] = new Microsoft.Reporting.WinForms.ReportParameter("longueur", longueur);
            p[11] = new Microsoft.Reporting.WinForms.ReportParameter("largeur", largeur);
            p[12] = new Microsoft.Reporting.WinForms.ReportParameter("hauteur", hauteur);
            p[13] = new Microsoft.Reporting.WinForms.ReportParameter("surface", surface);
            p[14] = new Microsoft.Reporting.WinForms.ReportParameter("rapportespaceepaisseur", rapportespaceepaisseur);
            p[15] = new Microsoft.Reporting.WinForms.ReportParameter("pertecharge", pertecharge);

            reportViewer1.LocalReport.SetParameters(p);
            reportViewer1.LocalReport.Refresh();
            reportViewer1.RefreshReport();
        }

        private void frmImpressionDegilleur_Load(object sender, EventArgs e)
        {
            try
            {
                this.reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {

                MessageBox.Show("Erreur de chargement de rapport\n\n"+ex.Message,
                    "Erreur");
            }
            
        }
    }
}
