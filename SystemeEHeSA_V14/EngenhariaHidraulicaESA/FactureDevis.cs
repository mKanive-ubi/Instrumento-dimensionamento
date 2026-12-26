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
    public partial class FactureDevis : Form
    {
        public FactureDevis()
        {
            InitializeComponent();
        }

        private void FactureDevis_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'EHeSA_BD1DataSet.Devis1' table. You can move, or remove it, as needed.
            this.devis1TableAdapter.Fill(this.EHeSA_BD1DataSet.Devis1);
            // TODO: This line of code loads data into the 'EHeSA_BD1DataSet.RapportFactureDevis' table. You can move, or remove it, as needed.
            //this.RapportFactureDevisTableAdapter.FillIdDevis(this.EHeSA_BD1DataSet.RapportFactureDevis,(int)comboBox1.SelectedValue);

            //this.reportViewer1.RefreshReport();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            EHeSA_BD1DataSet DS = new EHeSA_BD1DataSet();

            this.RapportFactureDevisTableAdapter.FillIdDevis(DS.RapportFactureDevis, (int)comboBox1.SelectedValue);

            this.reportViewer1.RefreshReport();
        }
    }
}
