using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace EngenhariaHidraulicaESA.Calcul
{
    public partial class frmTuyau1 : Form
    {
        public frmTuyau1()
        {
            InitializeComponent();
        }

        double n; // Coefficiente de Manning
        double Qp;// Débit Pointe
        double Ir, S, R, VH, QH, Vh, h;// Pente Radier
        double f, D; // Facteur uniformité
        double epslon, rho, coefRigo, manning, delta;
        int K;

        private void frmTuyau1_Load(object sender, EventArgs e)
        {

        }

        private void btnCalculer_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbTypeTuyau.SelectedText == "Sélectionner ...")
                {
                    errorProvider.SetError(cmbTypeTuyau, "Sélectionner ...");
                    cmbTypeTuyau.Focus();
                    return;
                }
                errorProvider.Clear();
                double pente, coef, fact, base1;


                Ir = Convert.ToDouble(txtPenteRaider.Text);
                coef = Convert.ToDouble(txtCoefManing.Text);
                fact = Convert.ToDouble(txtFactUniform.Text);
                Qp = Convert.ToDouble(txtDebit.Text);
                Qp = Qp / Convert.ToInt32(cmbNbreTube.Text);
                
                

                pente = Math.Sqrt(Ir);

                base1 = (Qp * coef) / (fact * pente);

                D = Math.Round(Math.Pow(base1, 0.375), 3);
                if (D >= 0.0 && D < 0.020)
                {
                    D = 0.020;
                }

                if (D > 0.020 && D < 0.025)
                {
                    D = 0.025;
                }

                if (D > 0.025 && D < 0.032)
                {
                    D = 0.032;
                }

                if (D > 0.032 && D < 0.040)
                {
                    D = 0.040;
                }

                if (D > 0.040 && D < 0.050)
                {
                    D = 0.050;
                }

                if (D > 0.050 && D < 0.063)
                {
                    D = 0.063;
                }

                if (D > 0.063 && D < 0.075)
                {
                    D = 0.075;
                }

                if (D > 0.075 && D < 0.090)
                {
                    D = 0.090;
                }

                if (D > 0.090 && D < 0.110)
                {
                    D = 0.110;
                }

                if (D > 0.110 && D < 0.125)
                {
                    D = 0.125;
                }

                if (D > 0.125 && D < 0.140)
                {
                    D = 0.140;
                }

                if (D > 0.140 && D < 0.160)
                {
                    D = 0.160;
                }

                if (D > 0.160 && D < 0.180)
                {
                    D = 0.180;
                }

                if (D > 0.180 && D < 0.200)
                {
                    D = 0.200;
                }

                

                S = (3.141592654 * D * D) / 4;

                

                R = D / 4;
                

                VH = K * Math.Pow(R, 0.6666666667) * pente;
                

                QH = VH * S;
               

                delta = Qp / QH;

                if (delta >= 0.5000 && delta < 0.51)
                {
                    epslon = 1.000; rho = 0.500;
                }

                if (delta >= 0.51 && delta < 0.52)
                {
                    epslon = 1.000; rho = 0.540;
                }

                if (delta >= 0.52 && delta < 0.53)
                {
                    epslon = 1.000; rho = 0.540;
                }

                if (delta >= 0.53 && delta < 0.54)
                {
                    epslon = 1.020; rho = 0.540;
                }

                if (delta >= 0.54 && delta < 0.55)
                {
                    epslon = 1.020; rho = 0.540;
                }

                if (delta >= 0.55 && delta < 0.56)
                {
                    epslon = 1.020; rho = 0.540;
                }

                if (delta >= 0.56 && delta < 0.57)
                {
                    epslon = 1.021; rho = 0.547;
                }

                if (delta >= 0.57 && delta < 0.58)
                {
                    epslon = 1.022; rho = 0.547;
                }

                if (delta >= 0.58 && delta < 0.59)
                {
                    epslon = 1.038; rho = 0.548;
                }

                if (delta >= 0.59 && delta < 0.60)
                {
                    epslon = 1.038; rho = 0.550;
                }

                if (delta >= 0.60 && delta < 0.61)
                {
                    epslon = 1.040; rho =0.580 ;
                }

                if (delta >= 0.61 && delta < 0.62)
                {
                    epslon =1.043 ; rho = 0.592 ;
                }

                if (delta >= 0.62 && delta < 0.63)
                {
                    epslon = 1.045; rho = 0.594;
                }

                if (delta >= 0.63 && delta < 0.64)
                {
                    epslon = 1.045; rho = 0.595;
                }

                if (delta >= 0.64 && delta < 0.65)
                {
                    epslon = 1.050; rho =0.596 ;
                }

                if (delta >= 0.65 && delta < 0.66)
                {
                    epslon = 1.050; rho = 0.598;
                }

                if (delta >= 0.66 && delta < 0.67)
                {
                    epslon = 1.060 ; rho = 0.600;
                }

                if (delta >= 0.67 && delta < 0.68)
                {
                    epslon = 1.071; rho = 0.600;
                }

                if (delta >= 0.68 && delta < 0.96)
                {
                    epslon = 1.072; rho = 0.610;
                }

                if (delta >= 0.69 && delta < 0.70)
                {
                    epslon = 1.074; rho = 0.620;
                }

                if (delta >= 0.70 && delta < 0.71)
                {
                    epslon = 1.076; rho = 0.625;
                }

                if (delta >= 0.71 && delta < 0.72)
                {
                    epslon = 1.076; rho = 0.625;
                }

                if (delta >= 0.72 && delta < 0.73)
                {
                    epslon = 1.077; rho = 0.630;
                }

                if (delta >= 0.73 && delta < 0.74)
                {
                    epslon = 1.077; rho = 0.635;
                }

                if (delta >= 0.74 && delta < 0.75)
                {
                    epslon = 1.078; rho = 0.640;
                }

                if (delta >= 0.75 && delta < 0.76)
                {
                    epslon = 1.080; rho = 0.645;
                }

                if (delta >= 0.76 && delta < 0.77)
                {
                    epslon = 1.099; rho = 0.650;
                }

                if (delta >= 0.77 && delta < 0.78)
                {
                    epslon = 1.099; rho = 0.650;
                }

                if (delta >= 0.78 && delta < 0.79)
                {
                    epslon = 1.099; rho = 0.660;
                }

                if (delta >= 0.79 && delta < 0.80)
                {
                    epslon = 1.099; rho = 0.680;
                }

                if (delta >= 0.80 && delta < 0.81)
                {
                    epslon = 1.100; rho = 0.680;
                }

                if (delta >= 0.81 && delta < 0.82)
                {
                    epslon = 1.100; rho = 0.690;
                }

                if (delta >= 0.82 && delta < 0.83)
                {
                    epslon = 1.100; rho = 0.700;
                }

                if (delta >= 0.83 && delta < 0.84)
                {
                    epslon = 1.110; rho = 0.700;
                }

                if (delta >= 0.84 && delta < 0.85)
                {
                    epslon = 1.121; rho = 0.700;
                }

                if (delta >= 0.85 && delta < 0.86)
                {
                    epslon = 1.121; rho = 0.710;
                }

                if (delta >= 0.86 && delta < 0.87)
                {
                    epslon = 1.121; rho = 0.710;
                }

                if (delta >= 0.87 && delta < 0.88)
                {
                    epslon = 1.122; rho = 0.720;
                }

                if (delta >= 0.88 && delta < 0.89)
                {
                    epslon = 1.122; rho = 0.730;
                }

                if (delta >= 0.89 && delta < 0.90)
                {
                    epslon = 1.125; rho = 0.740;
                }

                if (delta >= 0.90 && delta < 0.91)
                {
                    epslon = 1.130; rho = 0.745;
                }

                if (delta >= 0.91 && delta < 0.92)
                {
                    epslon = 1.131; rho = 0.750;
                }

                if (delta >= 0.92 && delta < 0.93)
                {
                    epslon = 1.132; rho = 0.755;
                }

                if (delta >= 0.93 && delta < 0.94)
                {
                    epslon = 1.133; rho = 1.760;
                }

                if (delta >= 0.94 && delta < 0.95)
                {
                    epslon = 1.134; rho = 0.770;
                }

                if (delta >= 0.95 && delta < 0.96)
                {
                    epslon = 1.135; rho = 0.780;
                }

                if (delta >= 0.96 && delta < 0.97)
                {
                    epslon = 1.136; rho = 0.785;
                }

                if (delta >= 0.97 && delta < 0.98)
                {
                    epslon = 1.138; rho = 0.788;
                }

                if (delta >= 0.98 && delta < 0.99)
                {
                    epslon = 1.139 ;rho = 0.800;
                }

                if (delta >= 0.99 && delta < 1.000)
                {
                    epslon = 1.139; rho = 0.810;
                }

                if (delta >= 1.0000 && delta < 1.0042)
                {
                    epslon = 1.000; rho = 1.000;
                }

                if (delta >= 1.0042 && delta < 1.0305)
                {
                    epslon = 1.139; rho = 0.825;
                }

                if (delta >= 1.0305 && delta < 1.0491)
                {
                    epslon = 1.139; rho = 0.850;
                }

                if (delta >= 1.0491 && delta < 1.0654)
                {
                    epslon = 1.131; rho = 0.875;
                }

                if (delta >= 1.0654 && delta < 1.0728)
                {
                    epslon = 1.124; rho = 0.900;
                }

                if (delta >= 1.0728 && delta < 1.0734)
                {
                    epslon = 1.111; rho = 0.925;
                }

                if (delta >= 1.0734 && delta < 1.0606)
                {
                    epslon = 1.093; rho = 0.950;
                }

                if (delta >= 1.0606 && delta <1.06061)
                {
                    epslon = 1.068; rho = 0.975;
                }


                lblDiametre.Text = (Math.Round(D,3)).ToString() + " m";

                lblRayon.Text = (Math.Round(R,5)).ToString() + " m";

                lblVitessVH.Text = (Math.Round(VH,3)).ToString() + " m/s";

                lblDebit.Text = (Math.Round(QH,4)).ToString() + " m3/s";

                h = Math.Round(rho * D, 3);
                lblHauteur.Text = h.ToString() + " m";

                txtRho.Text = (Math.Round(rho,3)).ToString();

                txtRapportDebit.Text = (Math.Round(delta,4)).ToString();

                txtEpslon.Text = (Math.Round(epslon, 3)).ToString();

                lblsection.Text = (Math.Round(S,4)).ToString() + " m2";

                Vh = Math.Round(epslon * VH, 3);
                lblVitess_Vh.Text = Vh.ToString() + " m/s";

            }
            catch (Exception)
            {

                MessageBox.Show("Impossible de effectuer le calcul.\nVérifiez les données d'entrée!",
                    "Erreur des données", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            //this.Size = new System.Drawing.Size(845, 608);
            desactiver();
        }

        private void cmbTypeTuyau_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Qp = 0.0026;
            if (cmbTypeTuyau.Text == "Collecteur")
            {
                txtDebit.Text = "Taper ...";
                txtDebit.Focus();
                txtPenteRaider.Text = "Taper ...";
                cmbCoefRigosite.Text = "Sélectionner ...";
                txtCoefManing.Text = "0";
                txtRho.Text = "Taper ...";
                txtEpslon.Text = "Taper ...";


                cmbNbreTube.Text = "Sélectionner ...";
                cmbTypeTuyau.Font = new System.Drawing.Font(cmbTypeTuyau.Font, FontStyle.Regular);
                cmbTypeTuyau.ForeColor = Color.Black;
                //this.Size = new System.Drawing.Size(845, 417);
            }
            if (cmbTypeTuyau.Text == "Distributeur 1 Vertical")
            {
                txtDebit.Text = "Taper ...";
                txtDebit.Focus();
                txtPenteRaider.Text = "Taper ...";
                txtRho.Text = "Taper ...";
                cmbCoefRigosite.Text = "Sélectionner ...";
                txtCoefManing.Text = "0";
                txtEpslon.Text = "Taper ...";
                cmbNbreTube.Text = "Sélectionner ...";
                cmbTypeTuyau.Font = new System.Drawing.Font(cmbTypeTuyau.Font, FontStyle.Regular);
                cmbTypeTuyau.ForeColor = Color.Black;               
                //this.Size = new System.Drawing.Size(845, 417);
            } //Math.Round((Qp/3),4).ToString()

            if (cmbTypeTuyau.Text == "Repartiteur 1 Vertical")
            {
                txtDebit.Text = "Taper ...";
                txtDebit.Focus();
                txtPenteRaider.Text = "Taper ...";
                cmbCoefRigosite.Text = "Sélectionner ...";
                txtCoefManing.Text = "0";
                txtRho.Text = "Taper ...";
                txtEpslon.Text = "Taper ...";
                cmbNbreTube.Text = "Sélectionner ...";
                cmbTypeTuyau.Font = new System.Drawing.Font(cmbTypeTuyau.Font, FontStyle.Regular);
                cmbTypeTuyau.ForeColor = Color.Black;
                //this.Size = new System.Drawing.Size(845, 417);
            }// Math.Round((Qp / 6), 4).ToString();

            if (cmbTypeTuyau.Text == "Distributeur 2 Vertical")
            {
                txtDebit.Text = "Taper ...";
                txtDebit.Focus();
                txtPenteRaider.Text = "Taper ...";
                cmbCoefRigosite.Text = "Sélectionner ...";
                txtCoefManing.Text = "0";
                txtRho.Text = "Taper ...";
                txtEpslon.Text = "Taper";
                cmbNbreTube.Text = "Sélectionner ...";
                cmbTypeTuyau.Font = new System.Drawing.Font(cmbTypeTuyau.Font, FontStyle.Regular);
                cmbTypeTuyau.ForeColor = Color.Black;
                //this.Size = new System.Drawing.Size(845, 417);
            }// Math.Round((Qp / 2), 4).ToString();

            if (cmbTypeTuyau.Text == "Repartiteur 2 Vertical")
            {
                txtDebit.Text = "Taper ...";
                txtDebit.Focus();
                txtPenteRaider.Text = "Taper ...";
                cmbCoefRigosite.Text = "Sélectionner ...";
                txtCoefManing.Text = "0";
                txtRho.Text = "Taper ...";
                cmbNbreTube.Text = "Sélectionner ...";
                txtEpslon.Text = "Taper";
                cmbTypeTuyau.Font = new System.Drawing.Font(cmbTypeTuyau.Font, FontStyle.Regular);
                cmbTypeTuyau.ForeColor = Color.Black;
                //this.Size = new System.Drawing.Size(845, 417);
            }// Math.Round((Qp / 8), 4).ToString();

            if (cmbTypeTuyau.Text == "Repartiteur 2 Horizontal")
            {
                txtDebit.Text = "Taper ...";
                txtDebit.Focus();
                txtPenteRaider.Text = "Taper ...";
                cmbCoefRigosite.Text = "Sélectionner ...";
                txtCoefManing.Text = "0";
                txtRho.Text = "Taper ...";
                txtEpslon.Text = "Taper ...";
                cmbNbreTube.Text = "Sélectionner ...";
                cmbTypeTuyau.Font = new System.Drawing.Font(cmbTypeTuyau.Font, FontStyle.Regular);
                cmbTypeTuyau.ForeColor = Color.Black;
                //this.Size = new System.Drawing.Size(845, 417);
            }

            if (cmbTypeTuyau.Text == "Distributeur 2 Horizontal")
            {
                txtDebit.Text = "Taper ...";
                txtDebit.Focus();
                txtPenteRaider.Text = "Taper ...";
                cmbCoefRigosite.Text = "Sélectionner ...";
                txtCoefManing.Text = "0";
                txtRho.Text = "Taper ...";
                txtEpslon.Text = "Taper ...";
                cmbNbreTube.Text = "Sélectionner ...";
                cmbTypeTuyau.Font = new System.Drawing.Font(cmbTypeTuyau.Font, FontStyle.Regular);
                cmbTypeTuyau.ForeColor = Color.Black;
                //this.Size = new System.Drawing.Size(845, 417);
            }
        }

        private void btnEffacer_Click(object sender, EventArgs e)
        {
            frmImpressionTuyau impression =
                new frmImpressionTuyau(cmbTypeTuyau.Text,
                    txtDebit.Text, txtCoefManing.Text,
                    txtFactUniform.Text, txtPenteRaider.Text,
                    lblDiametre.Text, lblVitessVH.Text, lblHauteur.Text,
                    lblsection.Text, lblDebit.Text, lblVitess_Vh.Text,txtRapportDebit.Text,txtEpslon.Text, txtRho.Text);
            impression.ShowDialog();
            effacer();
            desactiver();
        }

        private void btnAnuler_Click(object sender, EventArgs e)
        {
            

            effacer();
            desactiver();
            //this.Size = new System.Drawing.Size(845, 417);
        }
        private void activer()
        {
            cmbTypeTuyau.Enabled = true;
            cmbNbreTube.Enabled = true;
            cmbCoefRigosite.Enabled = true;
            //txtEpslon.ReadOnly = false;
            txtDebit.ReadOnly = false;
            //txtRho.ReadOnly = false;
            txtCoefManing.ReadOnly = true;
            txtFactUniform.ReadOnly = true;
            txtPenteRaider.ReadOnly = false;

            btnAnuler.Enabled = true;
            btnCalculer.Enabled = true;
            btnNouveau.Enabled = false;
            btnEffacer.Enabled = true;
            //cmbTypeTuyau.Focus();


        }
        private void desactiver()
        {
            cmbTypeTuyau.Enabled = false;
            cmbNbreTube.Enabled = false;
            cmbCoefRigosite.Enabled = false;
            //txtEpslon.ReadOnly = true;
            //txtRho.ReadOnly = true;
            txtDebit.ReadOnly = true;
            txtCoefManing.ReadOnly = true;
            txtFactUniform.ReadOnly = true;
            txtPenteRaider.ReadOnly = true;

            btnAnuler.Enabled = true;
            btnCalculer.Enabled = false;
            btnNouveau.Enabled = true;
            btnEffacer.Enabled = true;
           
            

            //txtDebit.ForeColor = Color.Gainsboro;
            //cmbTypeTuyau.ForeColor = Color.Gainsboro;
            //txtPenteRaider.ForeColor = Color.Gainsboro;
            //cmbCoefRigosite.ForeColor = Color.Gainsboro;
            //cmbNbreTube.ForeColor = Color.Gainsboro;
            ////txtRho.ForeColor = Color.Gainsboro;
            ////txtEpslon.ForeColor = Color.Gainsboro;

            //txtPenteRaider.Font = new System.Drawing.Font(txtPenteRaider.Font, FontStyle.Italic);
            //cmbTypeTuyau.Font = new System.Drawing.Font(cmbTypeTuyau.Font, FontStyle.Italic);
            //txtDebit.Font = new System.Drawing.Font(txtDebit.Font, FontStyle.Italic);
            //cmbNbreTube.Font = new System.Drawing.Font(cmbNbreTube.Font, FontStyle.Italic);
            //cmbCoefRigosite.Font = new System.Drawing.Font(cmbCoefRigosite.Font, FontStyle.Italic);
            ////txtRho.Font = new System.Drawing.Font(txtRho.Font, FontStyle.Italic);
            ////txtEpslon.Font = new System.Drawing.Font(txtEpslon.Font, FontStyle.Italic);
            btnNouveau.Focus();

        }

        private void effacer()
        {
            txtCoefManing.Text = "";
            txtDebit.Text = "Taper ...";
            txtFactUniform.Text = "";
            txtPenteRaider.Text = "Taper ...";
            cmbTypeTuyau.Text = "Sélectionner ...";
            lblDebit.Text = "";
            lblDiametre.Text = "";
            lblHauteur.Text = "";
            lblRayon.Text = "";
            lblsection.Text = "";
            txtRapportDebit.Text = "";
            lblVitess_Vh.Text = "";
            lblVitessVH.Text = "";
            txtRho.Text = "Valeur sortie...";
            txtEpslon.Text = "Valeur sortie...";
            txtRapportDebit.Text = "Valeur sortie...";
            cmbCoefRigosite.Text = "Sélectionner ...";
            cmbNbreTube.Text = "Sélectionner ...";
            txtCoefManing.Text = "0";
            //cmbTypeTuyau.Focus();
            btnNouveau.Focus();

        }

        private void cmbCoefRigosite_SelectedIndexChanged(object sender, EventArgs e)
        {
            coefRigo = Convert.ToInt32(cmbCoefRigosite.Text);

            manning = Math.Round(1 / coefRigo, 3);
            txtCoefManing.Text = manning.ToString();
        }

        private void txtDebit_Leave(object sender, EventArgs e)
        {
            if (txtDebit.Text == "")
            {
                txtDebit.Text = "Taper ...";
                txtDebit.ForeColor = Color.Gray;
                txtDebit.Font = new System.Drawing.Font(txtDebit.Font, FontStyle.Italic);
            }

        }

        private void txtDebit_Enter(object sender, EventArgs e)
        {
            if (txtDebit.Text == "Taper ...")
            {
                txtDebit.Text = "";
                txtDebit.ForeColor = Color.Black;
                txtDebit.Font = new System.Drawing.Font(txtDebit.Font, FontStyle.Regular);
            }

        }

        private void cmbTypeTuyau_Enter(object sender, EventArgs e)
        {
            if (cmbTypeTuyau.Text == "Sélectionner ...")
            {
                cmbTypeTuyau.Text = "";
                cmbTypeTuyau.ForeColor = Color.Black;
                cmbTypeTuyau.Font = new System.Drawing.Font(cmbTypeTuyau.Font, FontStyle.Regular);
            }
        }

        private void cmbTypeTuyau_Leave(object sender, EventArgs e)
        {
            if (cmbTypeTuyau.Text == "")
            {
                cmbTypeTuyau.Text = "Sélectionner ...";
                cmbTypeTuyau.ForeColor = Color.Gray;
                cmbTypeTuyau.Font = new System.Drawing.Font(cmbTypeTuyau.Font, FontStyle.Italic);
            }
        }

        private void cmbNbreTube_Enter(object sender, EventArgs e)
        {
            if (cmbNbreTube.Text == "Sélectionner ...")
            {
                cmbNbreTube.Text = "";
                cmbNbreTube.ForeColor = Color.Black;
                cmbNbreTube.Font = new System.Drawing.Font(cmbNbreTube.Font, FontStyle.Regular);
            }

        }

        private void cmbNbreTube_Leave(object sender, EventArgs e)
        {
            if (cmbNbreTube.Text == "")
            {
                cmbNbreTube.Text = "Sélectionner ...";
                cmbNbreTube.ForeColor = Color.Gray;
                cmbNbreTube.Font = new System.Drawing.Font(cmbNbreTube.Font, FontStyle.Italic);
            }

        }

        private void txtEpslon_Enter(object sender, EventArgs e)
        {
            //if (txtEpslon.Text == "Taper ...")
            //{
            //    txtEpslon.Text = "";
            //    txtEpslon.ForeColor = Color.Black;
            //    txtEpslon.Font = new System.Drawing.Font(txtEpslon.Font, FontStyle.Regular);
            //}
        }

        private void txtEpslon_Leave(object sender, EventArgs e)
        {
            //if (txtEpslon.Text == "")
            //{
            //    txtEpslon.Text = "Taper ...";
            //    txtEpslon.ForeColor = Color.Gray;
            //    txtEpslon.Font = new System.Drawing.Font(txtEpslon.Font, FontStyle.Italic);
            //}
        }

        private void txtPenteRaider_Enter(object sender, EventArgs e)
        {
            if (txtPenteRaider.Text == "Taper ...")
            {
                txtPenteRaider.Text = "";
                txtPenteRaider.ForeColor = Color.Black;
                txtPenteRaider.Font = new System.Drawing.Font(txtPenteRaider.Font, FontStyle.Regular);
            }
        }

        private void txtPenteRaider_Leave(object sender, EventArgs e)
        {
            if (txtPenteRaider.Text == "")
            {
                txtPenteRaider.Text = "Taper ...";
                txtPenteRaider.ForeColor = Color.Gray;
                txtPenteRaider.Font = new System.Drawing.Font(txtPenteRaider.Font, FontStyle.Italic);
            }

        }

        private void txtRho_Enter(object sender, EventArgs e)
        {
            //if (txtRho.Text == "Taper ...")
            //{
            //    txtRho.Text = "";
            //    txtRho.ForeColor = Color.Black;
            //    txtRho.Font = new System.Drawing.Font(txtRho.Font, FontStyle.Regular);
            //}
        }

        private void txtRho_Leave(object sender, EventArgs e)
        {
            //if (txtRho.Text == "")
            //{
            //    txtRho.Text = "Taper ...";
            //    txtRho.ForeColor = Color.Gray;
            //    txtRho.Font = new System.Drawing.Font(txtRho.Font, FontStyle.Italic);
            //}
        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            
            K = 70;
            f = Math.Round(((Math.PI) / Math.Pow(4, 1.6666666667)), 4);
            n = 0.014;
            epslon = 1.125;
            rho = 0.72;
            //txtCoefManing.Text = n.ToString();
            txtFactUniform.Text = f.ToString();
            label12.Visible = false;
            lblRayon.Visible = false;

            cmbTypeTuyau.Text = " Sélectionner ...";
            txtDebit.Text = "Taper ...";
            txtPenteRaider.Text = "Taper ...";
            //txtRho.Text = "Taper ...";
            cmbNbreTube.Text = "Sélectionner ...";
            txtRho.Text = "Valeur sortie...";
            txtRapportDebit.Text = "Valeur sortie...";
            txtEpslon.Text = "Valeur sortie...";

            lblDebit.Text = ".";
            lblDiametre.Text = ".";
            lblHauteur.Text = ".";
            lblRayon.Text = ".";
            lblsection.Text = ".";
            lblVitess_Vh.Text = ".";
            lblVitessVH.Text = ".";
            activer();
        }

        private void frmTuyau1_Load_1(object sender, EventArgs e)
        {
            cmbTypeTuyau.Focus();
            txtDebit.ForeColor = Color.Gainsboro;
            cmbTypeTuyau.ForeColor = Color.Gainsboro;
            txtPenteRaider.ForeColor = Color.Gainsboro;
            cmbCoefRigosite.ForeColor = Color.Gainsboro;
            cmbNbreTube.ForeColor = Color.Gainsboro;
            //txtRho.ForeColor = Color.Gainsboro;
            //txtEpslon.ForeColor = Color.Gainsboro;

            txtPenteRaider.Font = new System.Drawing.Font(txtPenteRaider.Font, FontStyle.Italic);
            cmbTypeTuyau.Font = new System.Drawing.Font(cmbTypeTuyau.Font, FontStyle.Italic);
            txtDebit.Font = new System.Drawing.Font(txtDebit.Font, FontStyle.Italic);
            cmbNbreTube.Font = new System.Drawing.Font(cmbNbreTube.Font, FontStyle.Italic);
            cmbCoefRigosite.Font = new System.Drawing.Font(cmbCoefRigosite.Font, FontStyle.Italic);
            //txtRho.Font = new System.Drawing.Font(txtRho.Font, FontStyle.Italic);
            //txtEpslon.Font = new System.Drawing.Font(txtEpslon.Font, FontStyle.Italic);

            K = 70;
            f = Math.Round(((Math.PI) / Math.Pow(4, 1.6666666667)), 4);
            n = 0.014;
            epslon = 1.125;
            rho = 0.72;
            //txtCoefManing.Text = n.ToString();
            //txtFactUniform.Text = f.ToString();
            label12.Visible = false;
            lblRayon.Visible = false;
            
            desactiver();
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void cmbCoefRigosite_Enter(object sender, EventArgs e)
        {
            if (cmbCoefRigosite.Text == "Sélectionner ...")
            {
                cmbCoefRigosite.Text = "";
                cmbCoefRigosite.ForeColor = Color.Black;
                cmbCoefRigosite.Font = new System.Drawing.Font(cmbCoefRigosite.Font, FontStyle.Regular);
            }
        }

        private void cmbCoefRigosite_Leave(object sender, EventArgs e)
        {
            if (cmbCoefRigosite.Text == "")
            {
                cmbCoefRigosite.Text = "Sélectionner ...";
                cmbCoefRigosite.ForeColor = Color.Gray;
                cmbCoefRigosite.Font = new System.Drawing.Font(cmbCoefRigosite.Font, FontStyle.Italic);
            }

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }
    }
}
