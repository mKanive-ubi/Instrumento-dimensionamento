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
    public partial class frmCompteur : Form
    {
        public frmCompteur()
        {
            InitializeComponent();
        }

        private void compteurBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.compteurBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dS);

        }

        private void compteurBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            this.Validate();
            this.compteurBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dS);

        }

        private void frmCompteur_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dS.Compteur' table. You can move, or remove it, as needed.
            this.compteurTableAdapter.Fill(this.dS.Compteur);

        }
    }
}
