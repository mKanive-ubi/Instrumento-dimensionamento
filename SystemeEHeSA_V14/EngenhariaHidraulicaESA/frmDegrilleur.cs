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
            angle = Convert.ToDouble(txtAngle.Text);

            t = Convert.ToDouble(cmbTirant.Text);
            
            ang = angle * Math.PI/180;

            Lo= Math.Round(t/(Math.Sin(ang)),3);
            lblLongueur.Text = Lo.ToString() +" m";
        }

        private void efacer()
        {
            txtAngle.Text = "";
            cmbCoefColmatage.Text = "";
            txtDebitPointe.Text = "";
            txtEpaisseur.Text = "";
            txtEspacelibre.Text = "";
            cmbTirant.Text = "Choisir...";
            txtVitesse.Text = "";
            txtForme.Text = "";
            cmbForme.Text = "Selectionner la forme";
        }
        private void calcularSurfaceGrille()
        {
            C = Convert.ToDouble(cmbCoefColmatage.Text);
            e = Convert.ToDouble(txtEspacelibre.Text);
            d = Convert.ToDouble(txtEpaisseur.Text);
            V = Convert.ToDouble(txtVitesse.Text);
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
            B = Convert.ToDouble(txtForme.Text);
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
                if (cmbForme.Text == "Selectionner la forme")
                {
                    errorProvider.SetError(cmbForme, "Selectionnez la forme geométrique");
                    cmbForme.Focus();
                    return;
                }
                errorProvider.Clear();
                if (cmbTypeGrille.Text == "Choisir...")
                {
                    errorProvider.SetError(cmbTypeGrille, "Selectionnez la forme geométrique");
                    cmbTypeGrille.Focus();
                    return;
                }
                errorProvider.Clear();

                if (cmbForme.Text == "Selectionner la forme")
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
                txtForme.Text = "2.42";
            }
            else
            {
                txtForme.Text = "Digite Valeur";
                txtForme.Focus();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            frmImpressionDegilleur impression =
                new frmImpressionDegilleur(
                    cmbTypeGrille.Text,
                    txtEpaisseur.Text,
                    txtEspacelibre.Text,
                    txtVitesse.Text, txtDebitPointe.Text,
                    cmbCoefColmatage.Text,
                    cmbForme.Text, txtForme.Text, txtAngle.Text,
                    cmbTirant.Text, lblLongueur.Text,
                    lblLargeur.Text,lblHauteurMax.Text,
                    lblSurface.Text, lblRapport.Text, lblPerteCharde.Text);

            impression.Show();
        }
    }
}
