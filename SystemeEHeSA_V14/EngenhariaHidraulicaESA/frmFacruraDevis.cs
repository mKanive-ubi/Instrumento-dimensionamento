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
    public partial class frmFacruraDevis : Form
    {
        private int IdDevis;
        private string p;

        public int IDDevis
        {
            get { return IdDevis; }
            set { IdDevis = value; }
        }
        //public frmFacruraDevis()
        //{
        //    InitializeComponent();
        //}

        public frmFacruraDevis(string p)
        {
            // TODO: Complete member initialization
            this.p = p;
            InitializeComponent();
        }
        //public frmFacruraDevis(string p)
        //{
        //    this.p = p;
        //}
        private void frmFacruraDevis_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'eHeSA_BD1DataSet.Devis1' table. You can move, or remove it, as needed.
            this.devis1TableAdapter.Fill(this.eHeSA_BD1DataSet.Devis1);
            if (IdDevis != 0)
            {
                cryRapportFactureDevis miReporte = new cryRapportFactureDevis();
                EHeSA_BD1DataSet miDS = new EHeSA_BD1DataSet();
                RapportFactureDevisTableAdapter miAdaptador = new RapportFactureDevisTableAdapter();
                miAdaptador.FillIdDevis(miDS.RapportFactureDevis, IdDevis);
                miReporte.SetDataSource(miDS);

                crystalReportViewer1.ReportSource = miReporte;
                miReporte.SetParameterValue("Name", p);

                crystalReportViewer1.Refresh();

                //miReporte.SetParameterValue("Name", p);

                //frmDevis1 f = new frmDevis1();
                //crystalReportViewer1.ReportSource = f.Txt;
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                cryRapportFactureDevis1 miReporte = new cryRapportFactureDevis1();
                EHeSA_BD1DataSet miDS = new EHeSA_BD1DataSet();
                RapportFactureDevisTableAdapter miAdaptador = new RapportFactureDevisTableAdapter();
                miAdaptador.FillIdDevis(miDS.RapportFactureDevis, (int)comboBox1.SelectedValue);
                miReporte.SetDataSource(miDS);
                crystalReportViewer1.ReportSource = miReporte;
            }
            catch (Exception ex)
            {

                MessageBox.Show("Impossible d'afficher ce rapport - \n\n" + ex.Message, "Erreur");
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            IdDevis = comboBox1.SelectedIndex;
        }
    }
}
