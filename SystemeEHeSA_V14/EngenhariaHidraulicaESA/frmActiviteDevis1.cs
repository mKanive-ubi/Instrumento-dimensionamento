using EngenhariaHidraulicaESA.EHeSA_BD1DataSetTableAdapters;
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
    public partial class frmActiviteDevis1 : Form
    {
        public frmActiviteDevis1()
        {
            InitializeComponent();
        }

        static long activite;

        //clsActivite myActivite = new clsActivite();

        clsActivite myActivite = clsActivite.GetActiviteByIDActivite((int)activite);

        private void activiteDevisBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            try
            {

                this.Validate();
                this.activiteDevisBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.eHeSA_BD1DataSet);
                MessageBox.Show("Garder avac succès", "Information",
                                       MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception)
            {

                MessageBox.Show("Verifiez les données d'entrée", "Erreur",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void frmActiviteDevis1_Load(object sender, EventArgs e)
        {
            
                // TODO: This line of code loads data into the 'eHeSA_BD1DataSet.TypeActivite' table. You can move, or remove it, as needed.
                this.typeActiviteTableAdapter.Fill(this.eHeSA_BD1DataSet.TypeActivite);
                // TODO: This line of code loads data into the 'eHeSA_BD1DataSet.ActiviteDevis' table. You can move, or remove it, as needed.
                this.activiteDevisTableAdapter.Fill(this.eHeSA_BD1DataSet.ActiviteDevis);
                deshabiliterChamps();

                //prixTextBox.Text = string.Format("{0:C2}", myActivite.Prix);
          

        }

        private void bindingNavigatorAddNewItem_Click(object sender, EventArgs e)
        {
            habilitarChamps();
            //activiteDevisBindingSource.AddNew();
            descritionTextBox.Focus();
        }

        private void habilitarChamps()
        {
            iDActiviteDevisTextBox.ReadOnly = false;
            descritionTextBox.ReadOnly = false;
            iDTypeActiviteComboBox.Enabled = true;
            prixTextBox.ReadOnly = false;
            notesTextBox.ReadOnly = false;
            uniteTextBox.ReadOnly = false;
            btnNouveau.Enabled = false;
            btnEditer.Enabled = false;
            btnGarder.Enabled = true;
            button4.Enabled = true;
            btnEffacer.Enabled = false;

            bindingNavigatorAddNewItem.Enabled = false;
            bindingNavigatorCountItem.Enabled = false;
            bindingNavigatorDeleteItem.Enabled = false;
            bindingNavigatorCancelar.Enabled = true;
            bindingNavigatorEditar.Enabled = false;
            bindingNavigatorMoveFirstItem.Enabled = false;
            bindingNavigatorMoveLastItem.Enabled = false;
            bindingNavigatorMoveNextItem.Enabled = false;
            bindingNavigatorMovePreviousItem.Enabled = false;
            activiteDevisBindingNavigatorSaveItem.Enabled = true;
            bindingNavigatorPositionItem.Enabled = true;
        }


        private void deshabiliterChamps()
        {
            iDActiviteDevisTextBox.ReadOnly = true;
            descritionTextBox.ReadOnly = true;
            iDTypeActiviteComboBox.Enabled = false;
            prixTextBox.ReadOnly = true;
            notesTextBox.ReadOnly = true;
            uniteTextBox.ReadOnly = true;
            btnNouveau.Enabled = true;
            btnEditer.Enabled = true;
            btnGarder.Enabled = false;
            button4.Enabled = false;
            btnEffacer.Enabled = true;

            bindingNavigatorAddNewItem.Enabled = true;
            bindingNavigatorCountItem.Enabled = true;
            bindingNavigatorDeleteItem.Enabled = true;
            bindingNavigatorCancelar.Enabled = false;
            bindingNavigatorEditar.Enabled = true;
            bindingNavigatorMoveFirstItem.Enabled = true;
            bindingNavigatorMoveLastItem.Enabled = true;
            bindingNavigatorMoveNextItem.Enabled = true;
            bindingNavigatorMovePreviousItem.Enabled = true;
            activiteDevisBindingNavigatorSaveItem.Enabled = false;
            bindingNavigatorPositionItem.Enabled = false;
        }

        private void bindingNavigatorCancelar_Click(object sender, EventArgs e)
        {
            this.activiteDevisBindingSource.CancelEdit();

            deshabiliterChamps();
        }

        private void bindingNavigatorEditar_Click(object sender, EventArgs e)
        {
            habilitarChamps();
        }

        private void bindingNavigatorDeleteItem_Click(object sender, EventArgs e)
        {
            DialogResult rspta = MessageBox.Show("Voulez-vous vraiment eliminer cet registre?", "Eliminer - Registre",
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (rspta == DialogResult.No) return;
            //else
            //{
            //    MessageBox.Show("Impossible d'elimoner ce registre. Il y'a une liaison en mouvemnet.", "Erro",
            //                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return;
            //}
                
             MessageBox.Show("Eliminer avec succès.", "Succès",
                                MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            activiteDevisBindingSource.RemoveAt(activiteDevisBindingSource.Position);
            this.tableAdapterManager.UpdateAll(this.eHeSA_BD1DataSet);
            deshabiliterChamps();
        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            habilitarChamps();
            activiteDevisBindingSource.AddNew();
            descritionTextBox.Focus();
            
        }

        private void btnGarder_Click(object sender, EventArgs e)
        {
            activiteDevisBindingNavigatorSaveItem_Click(sender, e);
            deshabiliterChamps();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            bindingNavigatorCancelar_Click(sender, e);
        }

        private void btnEffacer_Click(object sender, EventArgs e)
        {
            bindingNavigatorDeleteItem_Click(sender, e);
        }

        private void btnEditer_Click(object sender, EventArgs e)
        {
            habilitarChamps();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmRapportTypeActivite f = new frmRapportTypeActivite();
            f.ShowDialog();
        }
    }
}
