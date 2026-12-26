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
    public partial class frmTuyau : Form
    {
        public frmTuyau()
        {
            InitializeComponent();
        }
        double n; // Coefficiente de Manning
        double Qp;// Débit Pointe
        double Ir,S,R,VH,QH,Vh,h;// Pente Radier
        double f,D; // Facteur uniformité
        double epslon,rho;
        int K;
        
        private void btnCalculer_Click(object sender, EventArgs e)
        {
            try
            {
            if (cmbTypeTuyau.SelectedText == "Selectionner le tuyau...")
            {
                errorProvider.SetError(cmbTypeTuyau, "Selectionner tuyau");
                cmbTypeTuyau.Focus();
                return;
            }
            errorProvider.Clear();
            double pente,coef,fact,base1;

            Ir = Convert.ToDouble(txtPenteRaider.Text);
            coef = Convert.ToDouble(txtCoefManing.Text);
            fact = Convert.ToDouble(txtFactUniform.Text);
            Qp = Convert.ToDouble(txtDebit.Text);

            pente = Math.Sqrt(Ir);            
            
            base1 = (Qp * coef) / (fact * pente);

            D = Math.Round(Math.Pow(base1, 0.375),3);

            lblDiametre.Text = D.ToString() + " m";

            S = Math.Round((3.141592654 * D * D) / 4,3);

            lblsection.Text = S.ToString() + " m";

            R = Math.Round(D / 4,3);
            lblRayon.Text = R.ToString() + " m";

            VH = Math.Round(K * Math.Pow(R, 0.6666666667) * pente,3);
            lblVitessVH.Text = VH.ToString() + " m/s";

            QH = Math.Round(VH * S,4);
            lblDebit.Text = QH.ToString() + " m3/s";

            Vh = Math.Round(epslon * VH,2);
            lblVitess_Vh.Text = Vh.ToString() + " m/s";

            h = Math.Round( rho * D,2);
            lblHauteur.Text = h.ToString() + " cm";

            }
            catch (Exception)
            {
                
                MessageBox.Show("Impossible de effectuer le calcul.\nVérifiez les données d'entrée!",
                    "Erreur des données",MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            K = 70;
            f = Math.Round(((Math.PI) / Math.Pow(4, 1.6666666667)),2);
            n = 0.014;
            epslon = 1.125;
            rho = 0.72;
            txtCoefManing.Text = n.ToString();
            txtFactUniform.Text = f.ToString();
            label12.Visible = false;
            lblRayon.Visible = false;
        }

        private void cmbTypeTuyau_SelectedIndexChanged(object sender, EventArgs e)
        {
            Qp = 0.0026;
            if (cmbTypeTuyau.Text == "Collecteur")
                txtDebit.Text = Qp.ToString();

            if (cmbTypeTuyau.Text == "Distributeur 1 Vert-Vert")
                txtDebit.Text = Math.Round((Qp/3),4).ToString();

            if (cmbTypeTuyau.Text == "Repartiteur 1 Vert-Vert")
                txtDebit.Text = Math.Round((Qp / 6),4).ToString();

            if (cmbTypeTuyau.Text == "Distributeur 2 Vert-Vert")
                txtDebit.Text = Math.Round((Qp / 2),4).ToString();

            if (cmbTypeTuyau.Text == "Repartiteur 2 Vert-Vert")
                txtDebit.Text = Math.Round((Qp / 8),4).ToString();

            if (cmbTypeTuyau.Text == "Repartiteur 2 Vert-Horiz")
                txtDebit.Text = "Digite la valeur";

            if (cmbTypeTuyau.Text == "Distributeur 2 Vert-Horiz")
                txtDebit.Text = "Digite la valeur";
        }

        private void btnEffacer_Click(object sender, EventArgs e)
        {
            frmImpressionTuyau impression =
                new frmImpressionTuyau(cmbTypeTuyau.Text,
                    txtDebit.Text,txtCoefManing.Text,
                    txtFactUniform.Text,txtPenteRaider.Text,
                    lblDiametre.Text,lblVitessVH.Text,lblHauteur.Text,
                    lblsection.Text,lblDebit.Text,lblVitess_Vh.Text);
            impression.Show();
        }
    }
}
