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
    public partial class frmConsDevis : Form
    {
        public frmConsDevis()
        {
            InitializeComponent();
        }

        private void fillIdDevisToolStripButton_Click(object sender, EventArgs e)
        {
            try
            {
                this.rapportFactureDevisTableAdapter.FillIdDevis(this.eHeSA_BD1DataSet.RapportFactureDevis, ((int)(System.Convert.ChangeType(iDDevisToolStripTextBox.Text, typeof(int)))));
                rapportFactureDevisDataGridView.Columns[3].DefaultCellStyle.Format = "C2";
                rapportFactureDevisDataGridView.Columns[5].DefaultCellStyle.Format = "C2";
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            cryRapportFactureDevis miReporte = new cryRapportFactureDevis();
            EHeSA_BD1DataSet miDS = new EHeSA_BD1DataSet();
            RapportFactureDevisTableAdapter miAdaptador = new RapportFactureDevisTableAdapter();
            miAdaptador.FillIdDevis(miDS.RapportFactureDevis, Convert.ToInt32(iDDevisToolStripTextBox.Text));
            miReporte.SetDataSource(miDS);
            crystalReportViewer1.ReportSource = miReporte;
        }
    }
}
