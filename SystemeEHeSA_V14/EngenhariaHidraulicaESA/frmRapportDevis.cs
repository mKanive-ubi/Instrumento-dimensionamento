using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using EngenhariaHidraulicaESA.DS1TableAdapters;

namespace EngenhariaHidraulicaESA
{
    public partial class frmRapportDevis : Form
    {
        public frmRapportDevis()
        {
            InitializeComponent();
        }

        private void frmRapportDevis_Load(object sender, EventArgs e)
        {
            cryRapportDevis miReporte = new cryRapportDevis();
            DS1 miDS = new DS1();
            RapportDevisActiviteTableAdapter miAdaptador = new RapportDevisActiviteTableAdapter();
            miAdaptador.FillRapportDevisActivite(miDS.RapportDevisActivite);
            miReporte.SetDataSource(miDS);
            crystalReportViewer1.ReportSource = miReporte;
        }
    }
}
