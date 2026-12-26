using EngenhariaHidraulicaESA.EHeSA_BD1DataSetTableAdapters;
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
    public partial class frmConsDevis1 : Form
    {
        public frmConsDevis1()
        {
            InitializeComponent();
        }

        private void fillIdDevisToolStripButton_Click(object sender, EventArgs e)
        {
            try
            {
                this.rapportFactureDevisTableAdapter.FillIdDevis(this.eHeSA_BD1DataSet.RapportFactureDevis, ((int)(System.Convert.ChangeType(iDDevisToolStripTextBox.Text, typeof(int)))));
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            cryRapportFactureDevis1 miReporte = new cryRapportFactureDevis1();
            EHeSA_BD1DataSet miDS = new EHeSA_BD1DataSet();
            RapportFactureDevisTableAdapter miAdaptador = new RapportFactureDevisTableAdapter();
            miAdaptador.FillIdDevis(miDS.RapportFactureDevis, Convert.ToInt32(iDDevisToolStripTextBox.Text));
            miReporte.SetDataSource(miDS);
            crystalReportViewer1.ReportSource = miReporte;
        }
    }
}
