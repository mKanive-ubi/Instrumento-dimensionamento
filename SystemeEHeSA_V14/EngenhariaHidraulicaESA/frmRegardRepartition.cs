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
    public partial class frmRegardRepartition : Form
    {
        public frmRegardRepartition()
        {
            InitializeComponent();
        }
        double L, l, h, V,R; //Longueur,Largeur,Hauteur e Volume

        private void efacer()
        {
            txtHauteur.Text = "0";
            txtLargeur.Text = "0";
            txtLongueur.Text = "0";
            txtRayon.Text = "0";
            txtVolume.Text = "0";
            txtVolume.Text = "0.0 mètre-cube";

            txtRayon.Visible = true;
            txtLongueur.Visible = true;
            txtLargeur.Visible = true;
            txtHauteur.Visible = true;
            label2.Visible = true;
            label3.Visible = true;
            label4.Visible = true;
            label6.Visible = true;
        }

        private void btnCalculer_Click(object sender, EventArgs e)
        {
            if (cmbTypeRegard.SelectedText == "Selectionner type ...")
            {
                errorProvider.SetError(cmbTypeRegard, "Vous devez selectionner type");
                cmbTypeRegard.Focus();
                return;
            }
            errorProvider.Clear();

            L = Convert.ToDouble(txtLongueur.Text);
            l = Convert.ToDouble(txtLargeur.Text);
            h = Convert.ToDouble(txtHauteur.Text);
            R = Convert.ToDouble(txtRayon.Text);

            if (cmbTypeRegard.Text == "Cubique/Parallelipipedique")
            {
                V = Math.Round((L * l * h), 2);
                txtVolume.Text = V.ToString() + " mètre-cube";
            }
            if (cmbTypeRegard.Text == "Cylindrique")
            {
                V = 3.14 * R * R * h;
                txtVolume.Text = V.ToString() + " mètre-cube";
            }
        }

        private void cmbTypeRegard_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTypeRegard.Text == "Cubique/Parallelipipedique")
            {
                txtRayon.Visible = false;
                txtLongueur.Visible = true;
                txtLargeur.Visible = true;
                txtHauteur.Visible = true;
                label2.Visible = true;
                label3.Visible = true;
                label4.Visible = true;
                label6.Visible = false;
                txtLongueur.Focus();
            }
            if (cmbTypeRegard.Text == "Cylindrique")
            {
                txtRayon.Visible = true;
                txtLongueur.Visible = false;
                txtLargeur.Visible = false;
                txtHauteur.Visible = true;
                label2.Visible = false;
                label3.Visible = false;
                label4.Visible = true;
                label6.Visible = true;
                txtRayon.Focus();
            }

        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            efacer();
        }

        private void frmRegardRepartition_Load(object sender, EventArgs e)
        {
            efacer();
        }
    }
}
