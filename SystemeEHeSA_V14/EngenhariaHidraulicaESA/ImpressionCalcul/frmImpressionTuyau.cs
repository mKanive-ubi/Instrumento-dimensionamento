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
    public partial class frmImpressionTuyau : Form
    {
        public frmImpressionTuyau(string typetuyau, string debitpointe,
            string coeffmanning, string facteuruniform, string penteradier, 
            string diametre, string vitesseVH, string hauteur,
            string sectionplendiam, string debit, string vitesse_vh,string rapportDebit, string rapportVitesse, string tauxRemplissage)
        {
            InitializeComponent();

            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.ReportEmbeddedResource =
                "EngenhariaHidraulicaESA.ImpressionCalcul.ImpressionTuyau.rdlc";

            Microsoft.Reporting.WinForms.ReportParameter[] p = new
                    Microsoft.Reporting.WinForms.ReportParameter[14];

            p[0] = new Microsoft.Reporting.WinForms.ReportParameter("typetuyau", typetuyau);
            p[1] = new Microsoft.Reporting.WinForms.ReportParameter("debitpointe", debitpointe);
            p[2] = new Microsoft.Reporting.WinForms.ReportParameter("coeffmanning", coeffmanning);
            p[3] = new Microsoft.Reporting.WinForms.ReportParameter("facteuruniform", facteuruniform);
            p[4] = new Microsoft.Reporting.WinForms.ReportParameter("penteradier", penteradier);
            p[5] = new Microsoft.Reporting.WinForms.ReportParameter("diametre", diametre);
            p[6] = new Microsoft.Reporting.WinForms.ReportParameter("vitesseVH", vitesseVH);
            p[7] = new Microsoft.Reporting.WinForms.ReportParameter("hauteur", hauteur);
            p[8] = new Microsoft.Reporting.WinForms.ReportParameter("sectionplenediam", sectionplendiam);
            p[9] = new Microsoft.Reporting.WinForms.ReportParameter("debit", debitpointe);
            p[10] = new Microsoft.Reporting.WinForms.ReportParameter("vitesse_Vh", vitesse_vh);
            p[11] = new Microsoft.Reporting.WinForms.ReportParameter("rapportDebit", rapportDebit);
            p[12] = new Microsoft.Reporting.WinForms.ReportParameter("rapportVitesse", rapportVitesse);
            p[13] = new Microsoft.Reporting.WinForms.ReportParameter("tauxRemplis", tauxRemplissage);

            reportViewer1.LocalReport.SetParameters(p);
            reportViewer1.LocalReport.Refresh();
            reportViewer1.RefreshReport();
        }

        private void frmImpressionTuyau_Load(object sender, EventArgs e)
        {
            try
            {
                this.reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {

                MessageBox.Show("Erreur de chargement de rapport\n\n" + ex.Message,
                    "Erreur");
            }

        }
    }
}
