using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using EngenhariaHidraulicaESA.EHeSA_BD1DataSetTableAdapters;

namespace EngenhariaHidraulicaESA
{
    public partial class frmRapportTypeActivite : Form
    {
        public frmRapportTypeActivite()
        {
            InitializeComponent();
        }

        private void frmRapportTypeActivite_Load(object sender, EventArgs e)
        {
            cryRapportActiviteDevis miReporte = new cryRapportActiviteDevis();
            EHeSA_BD1DataSet miDS = new EHeSA_BD1DataSet();
            RaportTypeEActiviteTableAdapter miAdaptador = new RaportTypeEActiviteTableAdapter();
            miAdaptador.Fill(miDS.RaportTypeEActivite);
            miReporte.SetDataSource(miDS);
            crystalReportViewer1.ReportSource = miReporte;

        }
    }
}
