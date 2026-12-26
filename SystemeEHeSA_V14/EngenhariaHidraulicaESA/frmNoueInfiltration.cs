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
            txtHauteur.Text = "0";
            txtLargeur.Text = "0";
            txtLongueur.Text = "0";
            txtVolume.Text = "0.0 mètre-cube";
        }
        
        private void btnCalculer_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbFormeGeometrique.SelectedText == "Selectionner la forme ...")
                {
                    errorProvider.SetError(cmbFormeGeometrique, "Vous devez selectionner la forme");
                    cmbFormeGeometrique.Focus();
                    return;
                }
                errorProvider.Clear();

                L = Convert.ToDouble(txtLongueur.Text);
                l = Convert.ToDouble(txtLargeur.Text);
                h = Convert.ToDouble(txtHauteur.Text);

                V = Math.Round((L * l * h), 2);
                txtVolume.Text = V.ToString() + " mètres-cube";

            }
            catch (Exception)
            {
                
                MessageBox.Show("Impossible de Calculer.\nVerifiez les données d'entrée");
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            efacer();
        }

        private void frmNoueInfiltration_Load(object sender, EventArgs e)
        {
            efacer();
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
    }
}
