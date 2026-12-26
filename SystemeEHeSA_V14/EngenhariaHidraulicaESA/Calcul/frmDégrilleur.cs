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
    public partial class frmDegrilleur : Form
    {
        public frmDegrilleur()
        {
            InitializeComponent();
        }
        string[] valores = new string[]{"0.4","0.45","0.5"};
        string[] valores1 = new string[]{ "0.1", "0.2", "0.3"};
        

        double Lo; //Longueur
        double l; //Largeur
        double S; // Surface de la grille
        double Ah; // Perte de Charge
        double Hg; // Hauteur Maximale

        double angle, ang; // L'angle d'inclinaison de la grille
        double t; // Tirant d'eau
        double e; // Espace Libre entre les barreaux
        double d; // Épaisseur des barreaux
        double O; // Rapport entre espace libre et épaisseur des barreaux
        double V; // Vitesse de l'effluent
        double C; // Coefficient de colmatage
        double Qp; // Débit de pointe
        double B; //Coefficient de forme des barreaux
        double epaisseur_espace, numerateur,denominateur,K,altura;

        private void calcularLongueur()
        {
            angle = Convert.ToDouble(cmbAngle.Text);

            t = Convert.ToDouble(cmbTirant.Text);
            
            ang = angle * Math.PI/180;

            Lo= Math.Round(t/(Math.Sin(ang)),3);
            lblLongueur.Text = Lo.ToString() +" m";
        }
        private void activer()
        {
            cmbAngle.Enabled = true;
            cmbCoefColmatage.Enabled = true;
            cmbCoefForme.Enabled = true;
            cmbEpaisseur.Enabled = true;
            cmbEspacelibre.Enabled = true;
            cmbForme.Enabled = true;
            cmbTirant.Enabled = true;
            cmbTypeGrille.Enabled = true;
            cmbVitesse.Enabled = true;
            txtDebitPointe.ReadOnly = false;

            btnAnnuler.Enabled = true;
            btnCalculer.Enabled = true;
            btnNouveaux.Enabled = false;
            btnImprimer.Enabled = true;

        }
        private void desactiver()
        {
            cmbAngle.Enabled = false;
            cmbCoefColmatage.Enabled = false;
            cmbCoefForme.Enabled = false;
            cmbEpaisseur.Enabled = false;
            cmbEspacelibre.Enabled = false;
            cmbForme.Enabled = false;
            cmbTirant.Enabled = false;
            cmbTypeGrille.Enabled = false;
            cmbVitesse.Enabled = false;
            txtDebitPointe.ReadOnly = true;

            btnAnnuler.Enabled = true;
            btnCalculer.Enabled = false;
            btnNouveaux.Enabled = true;
            btnImprimer.Enabled = true;

        }
        private void efacer()
        {
            txtAngle.Text = "";
            cmbCoefColmatage.Text = "Sélectionner ...";
            txtDebitPointe.Text = "Taper ...";
            cmbEpaisseur.Text = "Sélectionner ...";
            cmbEspacelibre.Text = "Sélectionner ...";
            cmbTirant.Text = "Sélectionner ...";
            //txtVitesse.Text = "";
            cmbVitesse.Text = "Sélectionner ...";
            txtForme.Text = "";
            cmbForme.Text = "Sélectionner ...";
            cmbTypeGrille.Text = "Sélectionner ...";
            lblTirant.Text = ".";
            lblLongueur.Text = "";
            lblLargeur.Text = "";
            lblPerteCharde.Text = "";
            lblHauteurMax.Text = "";
            
        }
        private void calcularSurfaceGrille()
        {
            C = Convert.ToDouble(cmbCoefColmatage.Text);
            e = Convert.ToDouble(cmbEspacelibre.Text);
            d = Convert.ToDouble(cmbEpaisseur.Text);
            V = Convert.ToDouble(cmbVitesse.Text);
            Qp = Convert.ToDouble(txtDebitPointe.Text);

            O = Math.Round(e / (e + d), 3);
            lblRapport.Text = O.ToString()+" Sans Unité";
            
            S =  Math.Round(Qp / (V * O * C),3);
            lblSurface.Text = S.ToString() + " m2";
        }

        private void calculeLargeur()
        {
            l = Math.Round((S / Lo), 3);
            lblLargeur.Text = l.ToString() + " m";
        }

        private void calculerPerteCharge()
        {
            B = Convert.ToDouble(cmbCoefForme.Text);
            epaisseur_espace = (d / e);
            K = B * (Math.Pow(epaisseur_espace, 1.33)) * Math.Sin(ang);
            altura = ((V * V) / (2 * 9.81));
            Ah = Math.Round(K * altura, 3);
            //numerateur = B * (Math.Pow(epaisseur_espace, 1.33));
            //denominateur = ((V * V) /( 2 * 9.81)) * Math.Sin(ang);
            //Ah = Math.Round((numerateur * denominateur), 3);
            lblPerteCharde.Text = Ah.ToString() + " m";
        }

        private void calculerHauteurMax()
        {
            Hg = Math.Round(((2 * t) + Ah + 0.5),3);
            lblHauteurMax.Text = Hg.ToString() + " m";
        }

        private void btnCalculer_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbForme.Text == "Sélectionner ...")
                {
                    errorProvider.SetError(cmbForme, "Selectionnez la forme geométrique");
                    cmbForme.Focus();
                    return;
                }
                errorProvider.Clear();
                if (cmbTypeGrille.Text == "Sélectionner ...")
                {
                    errorProvider.SetError(cmbTypeGrille, "Selectionnez la forme geométrique");
                    cmbTypeGrille.Focus();
                    return;
                }
                errorProvider.Clear();

                if (cmbForme.Text == "Sélectionner ...")
                {
                    errorProvider.SetError(cmbForme, "Selectionnez la forme geométrique");
                    cmbForme.Focus();
                    return;
                }
                errorProvider.Clear();

                calcularLongueur();
                calcularSurfaceGrille();
                calculeLargeur();
                calculerPerteCharge();
                calculerHauteurMax();
            }
            catch (Exception ex)
            {

                MessageBox.Show("Verifie les données d'entrée - \n"+ex,"Erreur",
                    MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            desactiver();

        }

        private void cmbTypeGrille_TextChanged(object sender, EventArgs e)
        {
            if (cmbTypeGrille.Text == "Automatique")
            {
                cmbCoefColmatage.Items.Clear();
                cmbCoefColmatage.Items.AddRange(valores);   
            }

            if (cmbTypeGrille.Text == "Manuelle")
            {
                cmbCoefColmatage.Items.Clear();               
                cmbCoefColmatage.Items.AddRange(valores1);
            }
        }

        private void cmbForme_TextChanged(object sender, EventArgs e)
        {
            if (cmbForme.Text == "Rectângulaire")
            {
                cmbCoefForme.Text = "2.42";
            }
            else
            {
                cmbCoefForme.Text = "Sélectionner ...";
                cmbCoefForme.Focus();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            frmImpressionDegilleur impression =
                new frmImpressionDegilleur(
                    cmbTypeGrille.Text,
                    cmbEpaisseur.Text,
                    cmbEspacelibre.Text,
                    cmbVitesse.Text, txtDebitPointe.Text,
                    cmbCoefColmatage.Text,
                    cmbForme.Text, cmbCoefForme.Text, cmbAngle.Text,
                    cmbTirant.Text, lblLongueur.Text,
                    lblLargeur.Text,lblHauteurMax.Text,
                    lblSurface.Text, lblRapport.Text, lblPerteCharde.Text);

            impression.Show();
            desactiver();
            efacer();
        }

        private void frmDegrilleur_Load(object sender, EventArgs e)
        {
            txtDebitPointe.ForeColor = Color.Gainsboro;
            cmbTypeGrille.ForeColor = Color.Gainsboro;
            cmbVitesse.ForeColor = Color.Gainsboro;
            cmbEspacelibre.ForeColor = Color.Gainsboro;
            cmbEpaisseur.ForeColor = Color.Gainsboro;
            cmbCoefColmatage.ForeColor = Color.Gainsboro;
            cmbForme.ForeColor = Color.Gainsboro;
            cmbCoefForme.ForeColor = Color.Gainsboro;
            cmbTirant.ForeColor = Color.Gainsboro;
            cmbAngle.ForeColor = Color.Gainsboro;


            txtDebitPointe.Font = new System.Drawing.Font(txtDebitPointe.Font, FontStyle.Italic);
            cmbTypeGrille.Font = new System.Drawing.Font(cmbTypeGrille.Font, FontStyle.Italic);
            cmbVitesse.Font = new System.Drawing.Font(cmbTypeGrille.Font, FontStyle.Italic);
            cmbEspacelibre.Font = new System.Drawing.Font(cmbTypeGrille.Font, FontStyle.Italic);
            cmbEpaisseur.Font = new System.Drawing.Font(cmbEpaisseur.Font, FontStyle.Italic);
            cmbCoefColmatage.Font = new System.Drawing.Font(cmbCoefColmatage.Font, FontStyle.Italic);
            cmbForme.Font = new System.Drawing.Font(cmbForme.Font, FontStyle.Italic);
            cmbCoefForme.Font = new System.Drawing.Font(cmbCoefForme.Font, FontStyle.Italic);
            cmbTirant.Font = new System.Drawing.Font(cmbTirant.Font, FontStyle.Italic);
            cmbAngle.Font = new System.Drawing.Font(cmbAngle.Font, FontStyle.Italic);            

            desactiver();
            lblLongueur.Text = "";
            lblLargeur.Text = "";
            lblPerteCharde.Text = "";
            lblHauteurMax.Text = "";

        }

        private void cmbTirant_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbTirant_TextChanged(sender, e);
        }

        private void cmbTirant_TextChanged(object sender, EventArgs e)
        {

            if (cmbTirant.Text == "0.10")
            {
                lblTirant.Text = "t ≤ 1 000 EH";
            }
            if (cmbTirant.Text == "0.15")
            {
                lblTirant.Text = "t ≤ 5 000 EH";
            }
            if (cmbTirant.Text == "0.20")
            {
                lblTirant.Text = "t ≤ 20 000 EH";
            }
            if (cmbTirant.Text == "0.30")
            {
                lblTirant.Text = "t ≤ 50 000 EH";
            }
            if (cmbTirant.Text == "0.40")
            {
                lblTirant.Text = "t ≤ 100 000 EH";
            }
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            efacer();
            desactiver();
        }

        private void btnNouveaux_Click(object sender, EventArgs e)
        {
            activer();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtDebitPointe_Enter(object sender, EventArgs e)
        {
            if (txtDebitPointe.Text == "Taper ...")
            {
                txtDebitPointe.Text = "";
                txtDebitPointe.ForeColor = Color.Black;
                txtDebitPointe.Font = new System.Drawing.Font(txtDebitPointe.Font, FontStyle.Regular);
            }
        }

        private void txtDebitPointe_Leave(object sender, EventArgs e)
        {
            if (txtDebitPointe.Text == "")
            {
                txtDebitPointe.Text = "Taper ...";
                txtDebitPointe.ForeColor = Color.Gray;
                txtDebitPointe.Font = new System.Drawing.Font(txtDebitPointe.Font, FontStyle.Italic);
            }

        }

        private void cmbTypeGrille_Enter(object sender, EventArgs e)
        {
            if (cmbTypeGrille.Text == "Sélectionner ...")
            {
                cmbTypeGrille.Text = "";
                cmbTypeGrille.ForeColor = Color.Black;
                cmbTypeGrille.Font = new System.Drawing.Font(cmbTypeGrille.Font, FontStyle.Regular);
            }
        }

        private void cmbTypeGrille_Leave(object sender, EventArgs e)
        {
            if (cmbTypeGrille.Text == "")
            {
                cmbTypeGrille.Text = "Sélectionner ...";
                cmbTypeGrille.ForeColor = Color.Gray;
                cmbTypeGrille.Font = new System.Drawing.Font(cmbTypeGrille.Font, FontStyle.Italic);
            }

        }

        private void cmbVitesse_Enter(object sender, EventArgs e)
        {
            if (cmbVitesse.Text == "Sélectionner ...")
            {
                cmbVitesse.Text = "";
                cmbVitesse.ForeColor = Color.Black;
                cmbVitesse.Font = new System.Drawing.Font(cmbVitesse.Font, FontStyle.Regular);
            }

        }

        private void cmbVitesse_Leave(object sender, EventArgs e)
        {
            if (cmbVitesse.Text == "")
            {
                cmbVitesse.Text = "Sélectionner ...";
                cmbVitesse.ForeColor = Color.Gray;
                cmbVitesse.Font = new System.Drawing.Font(cmbVitesse.Font, FontStyle.Italic);
            }
        }

        private void cmbEspacelibre_Enter(object sender, EventArgs e)
        {
            if (cmbEspacelibre.Text == "Sélectionner ...")
            {
                cmbEspacelibre.Text = "";
                cmbEspacelibre.ForeColor = Color.Black;
                cmbEspacelibre.Font = new System.Drawing.Font(cmbEspacelibre.Font, FontStyle.Regular);
            }
        }

        private void cmbEspacelibre_Leave(object sender, EventArgs e)
        {
            if (cmbEspacelibre.Text == "")
            {
                cmbEspacelibre.Text = "Sélectionner ...";
                cmbEspacelibre.ForeColor = Color.Gray;
                cmbEspacelibre.Font = new System.Drawing.Font(cmbEspacelibre.Font, FontStyle.Italic);
            }
        }

        private void cmbEpaisseur_Enter(object sender, EventArgs e)
        {
            if (cmbEpaisseur.Text == "Sélectionner ...")
            {
                cmbEpaisseur.Text = "";
                cmbEpaisseur.ForeColor = Color.Black;
                cmbEpaisseur.Font = new System.Drawing.Font(cmbEpaisseur.Font, FontStyle.Regular);
            }
        }

        private void cmbEpaisseur_Leave(object sender, EventArgs e)
        {
            if (cmbEpaisseur.Text == "")
            {
                cmbEpaisseur.Text = "Sélectionner ...";
                cmbEpaisseur.ForeColor = Color.Gray;
                cmbEpaisseur.Font = new System.Drawing.Font(cmbEpaisseur.Font, FontStyle.Italic);
            }
        }

        private void cmbCoefColmatage_Enter(object sender, EventArgs e)
        {
            if (cmbCoefColmatage.Text == "Sélectionner ...")
            {
                cmbCoefColmatage.Text = "";
                cmbCoefColmatage.ForeColor = Color.Black;
                cmbCoefColmatage.Font = new System.Drawing.Font(cmbCoefColmatage.Font, FontStyle.Regular);
            }
        }

        private void cmbCoefColmatage_Leave(object sender, EventArgs e)
        {
            if (cmbCoefColmatage.Text == "")
            {
                cmbCoefColmatage.Text = "Sélectionner ...";
                cmbCoefColmatage.ForeColor = Color.Gray;
                cmbCoefColmatage.Font = new System.Drawing.Font(cmbCoefColmatage.Font, FontStyle.Italic);
            }
        }

        private void cmbForme_Enter(object sender, EventArgs e)
        {
            if (cmbForme.Text == "Sélectionner ...")
            {
                cmbForme.Text = "";
                cmbForme.ForeColor = Color.Black;
                cmbForme.Font = new System.Drawing.Font(cmbForme.Font, FontStyle.Regular);
            }
        }

        private void cmbForme_Leave(object sender, EventArgs e)
        {
            if (cmbForme.Text == "")
            {
                cmbForme.Text = "Sélectionner ...";
                cmbForme.ForeColor = Color.Gray;
                cmbForme.Font = new System.Drawing.Font(cmbForme.Font, FontStyle.Italic);
            }
        }

        private void cmbCoefForme_Enter(object sender, EventArgs e)
        {
            if (cmbCoefForme.Text == "Sélectionner ...")
            {
                cmbCoefForme.Text = "";
                cmbCoefForme.ForeColor = Color.Black;
                cmbCoefForme.Font = new System.Drawing.Font(cmbCoefForme.Font, FontStyle.Regular);
            }
 
        }

        private void cmbCoefForme_Leave(object sender, EventArgs e)
        {
            if (cmbCoefForme.Text == "")
            {
                cmbCoefForme.Text = "Sélectionner ...";
                cmbCoefForme.ForeColor = Color.Gray;
                cmbCoefForme.Font = new System.Drawing.Font(cmbCoefForme.Font, FontStyle.Italic);
            }
        }

        private void cmbTirant_Enter(object sender, EventArgs e)
        {
            if (cmbTirant.Text == "Sélectionner ...")
            {
                cmbTirant.Text = "";
                cmbTirant.ForeColor = Color.Black;
                cmbTirant.Font = new System.Drawing.Font(cmbTirant.Font, FontStyle.Regular);
            }
        }

        private void cmbTirant_Leave(object sender, EventArgs e)
        {
            if (cmbTirant.Text == "")
            {
                cmbTirant.Text = "Sélectionner ...";
                cmbTirant.ForeColor = Color.Gray;
                cmbTirant.Font = new System.Drawing.Font(cmbTirant.Font, FontStyle.Italic);
            }
        }

        private void cmbAngle_Enter(object sender, EventArgs e)
        {
            if (cmbAngle.Text == "Sélectionner ...")
            {
                cmbAngle.Text = "";
                cmbAngle.ForeColor = Color.Black;
                cmbAngle.Font = new System.Drawing.Font(cmbAngle.Font, FontStyle.Regular);
            }
        }

        private void cmbAngle_Leave(object sender, EventArgs e)
        {
            if (cmbAngle.Text == "")
            {
                cmbAngle.Text = "Sélectionner ...";
                cmbAngle.ForeColor = Color.Gray;
                cmbAngle.Font = new System.Drawing.Font(cmbAngle.Font, FontStyle.Italic);
            }
        }
    }
}
