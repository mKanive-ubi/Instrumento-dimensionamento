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
    public partial class frmFiltre : Form
    {
        public frmFiltre()
        {
            InitializeComponent();
        }
        double St;  //Surface Total
        double Sth; //Surface Total Horizontal

        double Su;  //Surface Unitaire du casier
        double qhs; //Charge hydraulique
        double Vu;  // Volume Unitaire
        double Nbh; // Nbre. Bachées Journalière sur casier
        double Qf;  //Débit d'alimentation de filtre
        double nbreRoseaux; // Nombre Roseaux

        double R;   //Ratio
        double EH;  //Nbre. Equivalent d'habitants
        double Qg;  //Débit Journalier
        double hlc; //Lame d'eau surfacique
        double dens; // Densité Plantation Roseaux

        private void surfcaTotal()
        {

            R = Convert.ToDouble(txtRatio.Text);
            EH = Convert.ToDouble(txtNbreEquivHab.Text);
            St = Math.Round(R * EH, 3);
            lblSurfaceTot.Text = St.ToString() + " m2";
        }

        private void surfcaTotalHorizontal()
        {
            R = Convert.ToDouble(txtRatio.Text);
            EH = Convert.ToDouble(txtNbreEquivHab.Text);
            Sth = Math.Round(R * EH, 3);
            lblHSurfaceTot.Text = Sth.ToString() + " m2";
        }


        private void surfcaUnitaire()
        {
            if (cmbEtage.Text == "Étage 1 Vertical")
            {
                Su = Math.Round((St / 3), 3);
                lblSurfaceUnit.Text = Su.ToString() + " m2";
            }
            if (cmbEtage.Text == "Étage 2 Vertical")
            {
                Su = Math.Round((St / 2), 3);
                lblSurfaceUnit.Text = Su.ToString() + " m2";
            }
        }

        private void surfcaUnitaireHorizontal()
        {

            Su = Math.Round((Sth / 2), 3);
            lblHSurfaceUnit.Text = Su.ToString() + " m2";

        }

        private void chargeHydrau()
        {
            Qg = Convert.ToDouble(txtDebitJournalier.Text);
            qhs = Math.Round((((Qg / Su) * 100) + 1), 3);
            lblChargeHydraulique.Text = qhs.ToString() + " cm/jour";
        }

        private void volumeUnitaire()
        {
            hlc = Convert.ToDouble(txtLame.Text);
            Vu = Math.Round(Su * (hlc / 100), 3);
            lblVolumeUnit.Text = Vu.ToString() + " m3";
        }

        private void nombreBachee()
        {
            Nbh = Math.Round((qhs / hlc), 3);
            lblNbreBacheJournalier.Text = Nbh.ToString() + " Sans Unité";
        }
        private void debitAlimentation()
        {
            Qf = Math.Round((Su * (qhs / 100) / 24 / Vu), 3);
            lblDebitAlim.Text = Qf.ToString() + " m3/m2/h";
        }

        private void nombreRoseau()
        {
            dens = Convert.ToDouble(txtDensitePlantRos.Text);
            nbreRoseaux = Math.Round((dens * St), 3);
            lblNbreRosFiltre.Text = nbreRoseaux.ToString() + " roseaux";
        }

        private void nombreRoseauH()
        {
            dens = Convert.ToDouble(txtDensitePlantRos.Text);
            nbreRoseaux = Math.Round((dens * Sth), 3);
            lblHNbreRosFiltre.Text = nbreRoseaux.ToString() + " roseaux";
        }


        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbEtage.Text == "Selectionner Étage....")
                {
                    errorProvider.SetError(cmbEtage, "Selectionnez l'étage");
                    cmbEtage.Focus();
                    return;
                }
                errorProvider.Clear();

                if (cmbEtage.Text == "Étage 2 Horizontal")
                {
                    surfcaTotalHorizontal();
                    surfcaUnitaireHorizontal();
                    nombreRoseauH();
                    groupBoxHorizontal.Visible = true;
                    return;
                }
                if ((cmbEtage.Text == "Étage 1 Vertical"))
                {
                    // Calcul de la surface total|| (cmbEtage.Text == "Étage 2 Vertical")
                    surfcaTotal();
                    surfcaUnitaire();
                    chargeHydrau();
                    volumeUnitaire();
                    nombreBachee();
                    debitAlimentation();
                    nombreRoseau();
                    groupBoxVertical.Visible = true;
                    return;
                }
                if ((cmbEtage.Text == "Étage 2 Vertical"))
                {
                    // Calcul de la surface total
                    surfcaTotal();
                    surfcaUnitaire();
                    chargeHydrau();
                    volumeUnitaire();
                    nombreBachee();
                    debitAlimentation();
                    nombreRoseau();
                    groupBoxVertical.Visible = true;
                    return;
                }

            }
            catch (Exception)
            {

                MessageBox.Show("Impossible de calculer.\nVerifiez les données d'entrer",
                    "Erreur de Calcul", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmFiltre_Load(object sender, EventArgs e)
        {

        }

        private void cmbEtage_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEtage.Text == "Étage 1 Vertical")
            {
                txtRatio.Text = "Tapez une valeur";
                txtRatio.Enabled = true;
                txtRatio.Focus();
                groupBoxVertical.Visible = false;
                groupBoxHorizontal.Visible = false;
                txtLame.ReadOnly = false;
            }
            if (cmbEtage.Text == "Étage 2 Vertical")
            {
                txtRatio.Text = "Tapez une valeur";
                txtRatio.Enabled = true;
                txtRatio.Focus();
                groupBoxVertical.Visible = false;
                groupBoxHorizontal.Visible = false;
                txtLame.ReadOnly = false;
            }
            if (cmbEtage.Text == "Étage 2 Horizontal")
            {
                txtRatio.Text = "Tapez une valeur";
                txtRatio.Enabled = true;
                txtRatio.Focus();
                groupBoxHorizontal.Visible = false;
                groupBoxVertical.Visible = false;
                txtLame.ReadOnly = true;
                txtLame.Clear();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            frmImpressionFiltre impression =
                new frmImpressionFiltre(
                    cmbEtage.Text,
                    txtRatio.Text,
                    txtDensitePlantRos.Text, txtDebitJournalier.Text,
                    txtNbreEquivHab.Text,
                    txtLame.Text, lblSurfaceUnit.Text,
                    lblChargeHydraulique.Text,
                    lblNbreBacheJournalier.Text,
                    lblDebitAlim.Text, lblSurfaceTot.Text,
                    lblVolumeUnit.Text, lblNbreRosFiltre.Text);

            impression.Show();

        }
    }
}
