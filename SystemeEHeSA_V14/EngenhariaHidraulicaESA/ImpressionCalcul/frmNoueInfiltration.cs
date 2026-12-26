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
    public partial class frmNoueInfiltration : Form
    {
        public frmNoueInfiltration()
        {
            InitializeComponent();
        }
        double L, l, h, V;//Longueur,Largeur,Hauteur e Volume

        private void efacer()
        {
            txtHauteur.Text = "Taper ...";
            txtLargeur.Text = "Taper ...";
            txtLongueur.Text = "Taper ...";
            txtVolume.Text = "0.0 m3";
        }
        private void desactiver()
        {
            txtHauteur.ReadOnly = true;
            txtLargeur.ReadOnly = true;
            txtLongueur.ReadOnly = true;
            cmbFormeGeometrique.Enabled = false;

            btnAnnuler.Enabled = true;
            btnCalculer.Enabled = false;
            btnNouveau.Enabled = true;
            btnGuarder.Enabled = true;

            mudarFonte();
            btnNouveau.Focus();
        }

        private void mudarFonte()
        {
            txtLargeur.Font = new System.Drawing.Font(txtLargeur.Font, FontStyle.Italic);
            txtHauteur.Font = new System.Drawing.Font(txtHauteur.Font, FontStyle.Italic);
            cmbFormeGeometrique.Font = new System.Drawing.Font(cmbFormeGeometrique.Font, FontStyle.Regular);
            txtLongueur.Font = new System.Drawing.Font(txtLongueur.Font, FontStyle.Italic);


            txtLargeur.ForeColor = Color.Gainsboro;
            txtLongueur.ForeColor = Color.Gainsboro;
            txtHauteur.ForeColor = Color.Gainsboro;
            cmbFormeGeometrique.ForeColor = Color.Black;
        }

        private void activer()
        {
            txtHauteur.ReadOnly = false;
            txtLargeur.ReadOnly = false;
            txtLongueur.ReadOnly = false;
            cmbFormeGeometrique.Enabled = true;

            btnAnnuler.Enabled = true;
            btnCalculer.Enabled = true;
            btnNouveau.Enabled = false;
            btnGuarder.Enabled = false;
        }
        
        private void btnCalculer_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbFormeGeometrique.SelectedText == "Sélectionner ...")
                {
                    errorProvider.SetError(cmbFormeGeometrique, "Vous devez selectionner la forme");
                    cmbFormeGeometrique.Focus();
                    return;
                }
                errorProvider.Clear();
                try
                {
                    L = Convert.ToDouble(txtLongueur.Text);
                    l = Convert.ToDouble(txtLargeur.Text);
                    h = Convert.ToDouble(txtHauteur.Text);

                    V = Math.Round((L * l * h), 2);
                    txtVolume.Text = V.ToString() + " m3";
                }
                catch (Exception)
                {

                    MessageBox.Show("Vérifier les données d'entrée", "Erreur de données");
                }


            }
            catch (Exception)
            {
                
                MessageBox.Show("Impossible de Calculer.\nVerifiez les données d'entrée");
            }
            desactiver1();
        }

        private void desactiver1()
        {

            txtHauteur.ReadOnly = true;
            txtLargeur.ReadOnly = true;
            txtLongueur.ReadOnly = true;
            //txtRayon.ReadOnly = true;
            //cmbFormeGeometrique.Enabled = false;

            btnAnnuler.Enabled = false;
            btnCalculer.Enabled = false;
            btnNouveau.Enabled = true;
            btnGuarder.Enabled = true;


            txtLargeur.Font = new System.Drawing.Font(txtLargeur.Font, FontStyle.Regular);
            txtHauteur.Font = new System.Drawing.Font(txtHauteur.Font, FontStyle.Regular);
            cmbFormeGeometrique.Font = new System.Drawing.Font(cmbFormeGeometrique.Font, FontStyle.Regular);
            txtLongueur.Font = new System.Drawing.Font(txtLongueur.Font, FontStyle.Regular);


            txtLargeur.ForeColor = Color.Black;
            txtLongueur.ForeColor = Color.Black;
            txtHauteur.ForeColor = Color.Black;
            cmbFormeGeometrique.ForeColor = Color.Black;
            cmbFormeGeometrique.Text = "Parallélépipédique";


            btnNouveau.Focus();
        }


        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            efacer();
            desactiver();
            btnNouveau.Focus();
        }

        private void frmNoueInfiltration_Load(object sender, EventArgs e)
        {
            efacer();
            desactiver();
        }

        private void btnGuarder_Click(object sender, EventArgs e)
        {
            ImpressionNoueInfiltration impression = 
                new ImpressionNoueInfiltration(
                    cmbFormeGeometrique.Text,
                    txtLongueur.Text,
                    txtLargeur.Text,
                    txtHauteur.Text,
                    txtVolume.Text);
            
            impression.Show();
        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            activer();
            efacer();
        }

        private void cmbFormeGeometrique_Enter(object sender, EventArgs e)
        {
            if (cmbFormeGeometrique.Text == "Sélectionner ...")
            {
                cmbFormeGeometrique.Text = "";
                cmbFormeGeometrique.ForeColor = Color.Black;
                cmbFormeGeometrique.Font = new System.Drawing.Font(cmbFormeGeometrique.Font, FontStyle.Regular);
            }
        }

        private void cmbFormeGeometrique_Leave(object sender, EventArgs e)
        {
            if (cmbFormeGeometrique.Text == "")
            {
                cmbFormeGeometrique.Text = "Sélectionner ...";
                cmbFormeGeometrique.ForeColor = Color.Gray;
                cmbFormeGeometrique.Font = new System.Drawing.Font(cmbFormeGeometrique.Font, FontStyle.Italic);
            }
        }

        private void txtLongueur_Enter(object sender, EventArgs e)
        {
            if (txtLongueur.Text == "Taper ...")
            {
                txtLongueur.Text = "";
                txtLongueur.ForeColor = Color.Black;
                txtLongueur.Font = new System.Drawing.Font(txtLongueur.Font, FontStyle.Regular);
            }
        }

        private void txtLongueur_Leave(object sender, EventArgs e)
        {
            if (txtLongueur.Text == "")
            {
                txtLongueur.Text = "Taper ...";
                txtLongueur.ForeColor = Color.Gray;
                txtLongueur.Font = new System.Drawing.Font(txtLongueur.Font, FontStyle.Italic);
            }
        }

        private void txtHauteur_Enter(object sender, EventArgs e)
        {
            if (txtHauteur.Text == "Taper ...")
            {
                txtHauteur.Text = "";
                txtHauteur.ForeColor = Color.Black;
                txtHauteur.Font = new System.Drawing.Font(txtHauteur.Font, FontStyle.Regular);
            }
        }

        private void txtHauteur_Leave(object sender, EventArgs e)
        {
            if (txtHauteur.Text == "")
            {
                txtHauteur.Text = "Taper ...";
                txtHauteur.ForeColor = Color.Gray;
                txtHauteur.Font = new System.Drawing.Font(txtHauteur.Font, FontStyle.Italic);
            }
        }

        private void txtLargeur_Enter(object sender, EventArgs e)
        {
            if (txtLargeur.Text == "Taper ...")
            {
                txtLargeur.Text = "";
                txtLargeur.ForeColor = Color.Black;
                txtLargeur.Font = new System.Drawing.Font(txtLargeur.Font, FontStyle.Regular);
            }
        }

        private void txtLargeur_Leave(object sender, EventArgs e)
        {
            if (txtLargeur.Text == "")
            {
                txtLargeur.Text = "Taper ...";
                txtLargeur.ForeColor = Color.Gray;
                txtLargeur.Font = new System.Drawing.Font(txtLargeur.Font, FontStyle.Italic);
            }
        }
    }
}
