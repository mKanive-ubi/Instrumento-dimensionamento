using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using BLL;

namespace EngenhariaHidraulicaESA
{
    public partial class frmDevis : Form
    {
        BLL.clsDevis Devis = new BLL.clsDevis();
        clsDetailleActivite Detalle = new clsDetailleActivite();

        public frmDevis()
        {
            InitializeComponent();
        }

        private void compteurBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            //this.compteurBindingSource.EndEdit();
            //this.tableAdapterManager.UpdateAll(this.dS);

        }

        private void frmConsCompteur_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dS.Compteur' table. You can move, or remove it, as needed.
            //this.compteurTableAdapter.Fill(this.dS.Compteur);
            GenererIdDevis();
            gdvItens.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

        }

        private void GenererIdDevis()
        {
            txtIdDevis.Text = Devis.GenererIdDevis();
        }

        private void btnAddicionner_Click(object sender, EventArgs e)
        {
            frmRechercheActivite P = new frmRechercheActivite();
            P.Show();
        }

        private void frmDevis_Activated(object sender, EventArgs e)
        {
            
            txtIdActivite.Text = Program.IdActivite + "";
            txtActivite.Text = Program.Activite;
            txtPU.Text = Program.PrixActivite + "";

        }
    }
}
