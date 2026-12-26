using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using EngenhariaHidraulicaESA.ImpressionCalcul;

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
            txtHauteur.Text = "Taper ...";
            txtLargeur.Text = "Taper ...";
            txtLongueur.Text = "Taper ...";
            txtRayon.Text = "Taper ...";
            txtVolume.Text = "Taper ...";
            txtVolume.Text = "0.0 m3";

            txtRayon.Visible = true;
            txtLongueur.Visible = true;
            txtLargeur.Visible = true;
            txtHauteur.Visible = true;
            label2.Visible = true;
            label3.Visible = true;
            label4.Visible = true;
            label6.Visible = true;
        }
        private void desactiver()
        {
            txtHauteur.ReadOnly = true;
            txtLargeur.ReadOnly = true;
            txtLongueur.ReadOnly = true;
            txtRayon.ReadOnly = true;
            cmbFormeGeometrique.Enabled = false;

            btnAnnuler.Enabled = true;
            btnCalculer.Enabled = false;
            btnNouveau.Enabled = true;
            btnGuarder.Enabled = true;
            txtRayon.Font = new System.Drawing.Font(txtRayon.Font, FontStyle.Italic);
            txtLargeur.Font = new System.Drawing.Font(txtLargeur.Font, FontStyle.Italic);
            txtHauteur.Font = new System.Drawing.Font(txtHauteur.Font, FontStyle.Italic);
            cmbFormeGeometrique.Font = new System.Drawing.Font(cmbFormeGeometrique.Font, FontStyle.Regular);
            txtLongueur.Font = new System.Drawing.Font(txtLongueur.Font, FontStyle.Italic);

            txtRayon.ForeColor = Color.Gainsboro;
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
            txtRayon.ReadOnly = false;
            cmbFormeGeometrique.Enabled = true;

            btnAnnuler.Enabled = true;
            btnCalculer.Enabled = true;
            btnNouveau.Enabled = false;
            btnGuarder.Enabled = false;
        }

        private void btnCalculer_Click(object sender, EventArgs e)
        {
            if (cmbFormeGeometrique.SelectedText == "Sélectionner ...")
            {
                errorProvider.SetError(cmbFormeGeometrique, "Vous devez selectionner type");
                cmbFormeGeometrique.Focus();
                return;
            }
            errorProvider.Clear();

            if (cmbFormeGeometrique.Text == "Cubique/Parallélépipédique")
            {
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
            if (cmbFormeGeometrique.Text == "Cylindrique")
            {
                try
                {
                    R = Convert.ToDouble(txtRayon.Text);
                    h = Convert.ToDouble(txtHauteur.Text);

                    V = 3.14 * R * R * h;
                    txtVolume.Text = V.ToString() + " m3";
                }
                catch (Exception)
                {

                    MessageBox.Show("Vérifier les données d'entrée", "Erreur de données");
                }
            }
            desactiver1(); 
        }
        private void desactiver1()
        {
            txtHauteur.ReadOnly = true;
            txtLargeur.ReadOnly = true;
            txtLongueur.ReadOnly = true;
            txtRayon.ReadOnly = true;
            //cmbFormeGeometrique.Enabled = false;

            btnAnnuler.Enabled = false;
            btnCalculer.Enabled = false;
            btnNouveau.Enabled = true;
            btnGuarder.Enabled = true;
            txtRayon.Font = new System.Drawing.Font(txtRayon.Font, FontStyle.Regular);
            txtLargeur.Font = new System.Drawing.Font(txtLargeur.Font, FontStyle.Regular);
            txtHauteur.Font = new System.Drawing.Font(txtHauteur.Font, FontStyle.Regular);
            cmbFormeGeometrique.Font = new System.Drawing.Font(cmbFormeGeometrique.Font, FontStyle.Regular);
            txtLongueur.Font = new System.Drawing.Font(txtLongueur.Font, FontStyle.Regular);

            txtRayon.ForeColor = Color.Gainsboro;
            txtLargeur.ForeColor = Color.Gainsboro;
            txtLongueur.ForeColor = Color.Gainsboro;
            txtHauteur.ForeColor = Color.Gainsboro;
            cmbFormeGeometrique.ForeColor = Color.Black;
            //cmbFormeGeometrique.Text = "Sélectionner ...";

            btnNouveau.Focus();
        }

        private void cmbTypeRegard_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFormeGeometrique.Text == "Cubique/Parallélépipédique")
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
            if (cmbFormeGeometrique.Text == "Cylindrique")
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
            desactiver();
            btnNouveau.Focus();
        }

        private void frmRegardRepartition_Load(object sender, EventArgs e)
        {
            //txtRayon.Font = new System.Drawing.Font(txtRayon.Font, FontStyle.Italic);
            //txtLargeur.Font = new System.Drawing.Font(txtLargeur.Font, FontStyle.Italic);
            //txtHauteur.Font = new System.Drawing.Font(txtHauteur.Font, FontStyle.Italic);
            //cmbFormeGeometrique.Font = new System.Drawing.Font(cmbFormeGeometrique.Font, FontStyle.Italic);
            //txtLongueur.Font = new System.Drawing.Font(txtLongueur.Font, FontStyle.Italic);

            //txtRayon.ForeColor = Color.Gainsboro;
            //txtLargeur.ForeColor = Color.Gainsboro;
            //txtLongueur.ForeColor = Color.Gainsboro;
            //txtHauteur.ForeColor = Color.Gainsboro;
            //cmbFormeGeometrique.ForeColor = Color.Gainsboro; 
            
            efacer();
            desactiver();
            btnNouveau.Focus();
        }

        private void btnGuarder_Click(object sender, EventArgs e)
        {
            if (cmbFormeGeometrique.Text == "Cubique/Parallélépipédique")
            {
                try
                {
                    frmImpressionRegardRepartition1111 f = new frmImpressionRegardRepartition1111(cmbFormeGeometrique.Text, txtLongueur.Text, txtLargeur.Text, txtHauteur.Text, txtVolume.Text);
                    f.Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Impossible de télécharger le rapport \n " + ex.Message);
                }
            }
            if (cmbFormeGeometrique.Text == "Cylindrique")
            {
                try
                {
                    frmRegardRepartitionCylindre x = new frmRegardRepartitionCylindre(cmbFormeGeometrique.Text, txtHauteur.Text, txtRayon.Text, txtVolume.Text);
                    x.Show();
                }
                catch (Exception ex) 
                {

                    MessageBox.Show("Impossible de télécharger le rapport \n " + ex.Message);
                }
            }
        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            activer();
            efacer();

        }

        private void cmbFormeGeometrique_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFormeGeometrique.Text == "Cubique/Parallélépipédique")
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
            if (cmbFormeGeometrique.Text == "Cylindrique")
            {
                txtRayon.Visible = true;
                txtLongueur.Visible = false;
                txtLargeur.Visible = false;
                txtHauteur.Visible = true;
                label2.Visible = false;
                label3.Visible = false;
                label4.Visible = true;
                label6.Visible = true;
                txtHauteur.Focus();
            }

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

        private void txtRayon_Enter(object sender, EventArgs e)
        {
            if (txtRayon.Text == "Taper ...")
            {
                txtRayon.Text = "";
                txtRayon.ForeColor = Color.Black;
                txtRayon.Font = new System.Drawing.Font(txtRayon.Font, FontStyle.Regular);
            }
        }

        private void txtRayon_Leave(object sender, EventArgs e)
        {
            if (txtRayon.Text == "")
            {
                txtRayon.Text = "Taper ...";
                txtRayon.ForeColor = Color.Gray;
                txtRayon.Font = new System.Drawing.Font(txtRayon.Font, FontStyle.Italic);
            }
        }
    }
}
