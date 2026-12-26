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
    public partial class frmImpressionFiltre : Form
    {
        public frmImpressionFiltre(string type_filtre, string ratio, string dens_plant_roseau,
            string debit_jour, string nbr_requi_vhabitant, 
            string lame_eau, string surface_unit, string charge_hydraulique,
            string nbrbachejour, string debitalim, string surftotal,
            string volumeunit, string nbrerosfiltre)
        {
            InitializeComponent();

            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.ReportEmbeddedResource =
                "EngenhariaHidraulicaESA.ImpressionCalcul.ImpressionFiltre.rdlc";

            Microsoft.Reporting.WinForms.ReportParameter[] p = new
                    Microsoft.Reporting.WinForms.ReportParameter[13];

            p[0] = new Microsoft.Reporting.WinForms.ReportParameter("typefiltre", type_filtre);
            p[1] = new Microsoft.Reporting.WinForms.ReportParameter("ratio", ratio);
            p[2] = new Microsoft.Reporting.WinForms.ReportParameter("densplantroseau", dens_plant_roseau);
            p[3] = new Microsoft.Reporting.WinForms.ReportParameter("debitjour", debit_jour);
            p[4] = new Microsoft.Reporting.WinForms.ReportParameter("nbrequivhabitant", nbr_requi_vhabitant);
            p[5] = new Microsoft.Reporting.WinForms.ReportParameter("lameeau", lame_eau);
            p[6] = new Microsoft.Reporting.WinForms.ReportParameter("surfaceunit", surface_unit);
            p[7] = new Microsoft.Reporting.WinForms.ReportParameter("chargehydaulique", charge_hydraulique);
            p[8] = new Microsoft.Reporting.WinForms.ReportParameter("nbrebachejour", nbrbachejour);
            p[9] = new Microsoft.Reporting.WinForms.ReportParameter("debitalim", debitalim);
            p[10] = new Microsoft.Reporting.WinForms.ReportParameter("surftotal", surftotal);
            p[11] = new Microsoft.Reporting.WinForms.ReportParameter("volumeunit", volumeunit);
            p[12] = new Microsoft.Reporting.WinForms.ReportParameter("nobrerosfiltre", nbrerosfiltre);
           
            reportViewer1.LocalReport.SetParameters(p);
            reportViewer1.LocalReport.Refresh();
            reportViewer1.RefreshReport();

        }

        private void frmImpressionFiltre_Load(object sender, EventArgs e)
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
