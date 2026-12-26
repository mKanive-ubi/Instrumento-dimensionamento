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
    public partial class frmSiphonAutoAmorcant : Form
    {
        public frmSiphonAutoAmorcant()
        {
            InitializeComponent();
        }
        double L, l, hls, S, V;//Longueur,Largeur,Lame d'eau, Surface e Volume

        private void efacer()
        {
            txtLame.Text = "0";
            txtLargeur.Text = "0";
            txtLongueur.Text = "0";

            txtSurface.Text = "0.0 mètre-carré";
            txtVolume.Text = "0.0 mètre-cube";
        }
        private void btnCalculer_Click(object sender, EventArgs e)
        {
            L = Convert.ToDouble(txtLongueur.Text);
            l = Convert.ToDouble(txtLargeur.Text);
           
            S= Math.Round((L * l), 2);
            txtSurface.Text = S.ToString() + " mètres-carré";

            V = Math.Round((S * hls), 2);
            txtVolume.Text = V.ToString() + " mètres-cube";

        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            efacer();
        }

        private void frmSiphonAutoAmorcant_Load(object sender, EventArgs e)
        {
            efacer();
        }
    }
}
