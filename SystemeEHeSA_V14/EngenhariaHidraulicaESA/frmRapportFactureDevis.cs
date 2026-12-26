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
    public partial class frmRapportFactureDevis : Form
    {
        private int IdDevis;

        public int IDDevis
        {
            get { return IdDevis; }
            set { IdDevis = value; }
        }

        public frmRapportFactureDevis()
        {
            InitializeComponent();
        }

        private void frmRapportFactureDevis_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'eHeSA_BD1DataSet.Devis1' table. You can move, or remove it, as needed.
            this.devis1TableAdapter.Fill(this.eHeSA_BD1DataSet.Devis1);
            if (IDDevis != 0)
            {
                cryRapportFactureDevis miReporte = new cryRapportFactureDevis();
                EHeSA_BD1DataSet miDS = new EHeSA_BD1DataSet();
                RapportFactureDevisTableAdapter miAdaptador = new RapportFactureDevisTableAdapter();
                miAdaptador.FillIdDevis(miDS.RapportFactureDevis, IdDevis);
                miReporte.SetDataSource(miDS);
                crystalReportViewer1.ReportSource = miReporte;
            }

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                IdDevis = comboBox1.SelectedIndex;
                cryRapportFactureDevis miReporte = new cryRapportFactureDevis();
                EHeSA_BD1DataSet miDS = new EHeSA_BD1DataSet();
                RapportFactureDevisTableAdapter miAdaptador = new RapportFactureDevisTableAdapter();
                miAdaptador.FillIdDevis(miDS.RapportFactureDevis, IdDevis);
                miReporte.SetDataSource(miDS);
                crystalReportViewer1.ReportSource = miReporte;
            }
            catch (Exception ex)
            {

                MessageBox.Show("Impossible d'afficher ce rapport - \n\n" + ex.Message, "Erreur");
            }
   
        }

    }
}
