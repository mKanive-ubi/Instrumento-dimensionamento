using EngenhariaHidraulicaESA.ImpressionCalcul;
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
    public partial class frmFVNME1 : Form
    {
        double EH; // Nombre Equivalent Habitant
        double ConsJour; // Consommation Journalière
        double DebitJour; // Débit Journalier

        double DCO, DBO5, MES, NTK, SurHLR, SurfDCO, SurfBDO5, SurfMES, SurfNTK, a, b, c, d, f, m, n, m1, m2, valConvert, valConvert1;

        double volUnit, lameEau, nbreBacheParJour, debitAlimCasier, debitSurfMinRequis, valConvert2, debitSurfReel, taux, frequenceAlimBache, dureeBache;
        double hauteurLibre, hauteurFiltrante, hauteurTransition, hauteurDrainage, hL, hF, hT, hD;
        double largeurDessusCoucheRev, largeurBaseCoucheRev, largeurDessusCoucheFil, largeurBaseCoucheFil, largeurDessusCoucheTrans, largeurBaseCoucheTrans;
        double largeurDessusCoucheDrain, largeurBaseCoucheDrain;
        double volCoucheFiltr, volCoucheTransit, volCoucheDrain, volumeTotal, volumeTotal3;


        public frmFVNME1()
        {
            InitializeComponent();

            m = a;
            n = a;
            m1 = 0;
            m2 = 0;

        }


        void annuler()
        {
            txtNbreEH.Text = string.Empty;
            txtConsJour.Text = string.Empty;

            cmbDBO5.Text = string.Empty;
            cmbDCO.Text = string.Empty;
            cmbHauteurDrainage.Text = string.Empty;
            cmbHauteurFiltrante.Text = string.Empty;
            cmbHauteurLibre.Text = string.Empty;
            cmbHauteurTransition.Text = string.Empty;
            cmbLameEauSurfCasier.Text = string.Empty;
            cmbMES.Text = string.Empty;
            cmbNTK.Text = string.Empty;

            desactivarCampos();

        }
        void activarCampos()
        {
            txtNbreEH.ReadOnly = false;
            txtConsJour.ReadOnly = false;

            cmbDBO5.Enabled = true;
            cmbDCO.Enabled = true;
            cmbHauteurDrainage.Enabled = true;
            cmbHauteurFiltrante.Enabled = true;
            cmbHauteurLibre.Enabled = true;
            cmbHauteurTransition.Enabled = true;
            cmbLameEauSurfCasier.Enabled = true;
            cmbMES.Enabled = true;
            cmbNTK.Enabled = true;

            btnCalculer.Enabled = true;
            btnAnnuler.Enabled = true;
            btnImprimer.Enabled = true;
            btnNew.Enabled = false;

            txtNbreEH.Focus();
        }
        void desactivarCampos()
        {
            txtNbreEH.ReadOnly = true;
            txtConsJour.ReadOnly = true;

            cmbDBO5.Enabled = false;
            cmbDCO.Enabled = false;
            cmbHauteurDrainage.Enabled = false;
            cmbHauteurFiltrante.Enabled = false;
            cmbHauteurLibre.Enabled = false;
            cmbHauteurTransition.Enabled = false;
            cmbLameEauSurfCasier.Enabled = false;
            cmbMES.Enabled = false;
            cmbNTK.Enabled = false;

            btnCalculer.Enabled = false;
            btnAnnuler.Enabled = true;
            btnImprimer.Enabled = true;
            btnNew.Enabled = true;
        }


        private void verificarUltimaEntrada()
        {
            if (cmbHauteurDrainage.Text == "")
            {
                btnNew.Visible = true;
                btnCalculer.Visible = false;
                btnAnnuler.Visible = true;
                btnImprimer.Visible = false;
            }
            else
            {
                btnNew.Visible = true;
                btnCalculer.Visible = true;
                btnAnnuler.Visible = true;
                btnImprimer.Visible = true;
            }
        }
        private void frmFVE1_Load(object sender, EventArgs e)
        {
            
            panel6.Visible = false;
            panel7.Visible = false;
            panel8.Visible = false;
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;

            btnSuivant1.Visible = true;
            //this.btnSuivant1.Location = new System.Drawing.Point(965, 31);
            btnSuivant2.Visible = false;
            btnSuivant3.Visible = false;
            btnSuivant4.Visible = false;

            btnAnteriuer1.Visible = false;

            //this.btnAnteriuer1.Location = new System.Drawing.Point(49, 18);

            btnAnteriuer2.Visible = false;
            btnAnteriuer3.Visible = false;
            btnAnteriuer4.Visible = false;

            btnNew.Visible = true;
            btnCalculer.Visible = false;
            btnAnnuler.Visible = true;
            btnImprimer.Visible = false;


        }

        private void btnSuivant1_Click(object sender, EventArgs e)
        {
            //this.panel5.Location = new System.Drawing.Point(6, 64);
            //this.panel5.Size = new System.Drawing.Size(687, 688);
            ////this.ClientSize = new System.Drawing.Size(530, 690);

            btnSuivant1.Visible = false;
            //this.btnSuivant2.Location = new System.Drawing.Point(965, 31);
            btnSuivant2.Visible = true;
            btnSuivant3.Visible = false;
            btnSuivant4.Visible = false;
            panel6.Visible = true;
            this.panel6.Dock = System.Windows.Forms.DockStyle.Fill;
            panel4.Visible = false;
            panel7.Visible = false;
            panel8.Visible = false;

            btnAnteriuer1.Visible = true;

            //this.btnAnteriuer1.Location = new System.Drawing.Point(49, 18);
            btnAnteriuer2.Visible = false;
            btnAnteriuer3.Visible = false;
            btnAnteriuer4.Visible = false;

            btnNew.Visible = false;
            btnCalculer.Visible = false;
            btnAnnuler.Visible = true;
            btnImprimer.Visible = false;
        }

        private void btnSuivant2_Click(object sender, EventArgs e)
        {        

            btnSuivant1.Visible = false;
            //this.btnSuivant3.Location = new System.Drawing.Point(965, 31);
            btnSuivant2.Visible = false;
            btnSuivant3.Visible = true;
            btnSuivant4.Visible = false;

            btnAnteriuer1.Visible = false;
            panel7.Visible = true;
            panel6.Visible = false;
            panel8.Visible = false;
            this.panel7.Dock = System.Windows.Forms.DockStyle.Fill;
            panel4.Visible = false;

            //this.btnAnteriuer1.Location = new System.Drawing.Point(49, 18);
            btnAnteriuer2.Visible = true;
            btnAnteriuer3.Visible = false;
            btnAnteriuer4.Visible = false;

            btnNew.Visible = false;
            btnCalculer.Visible = true;
            btnAnnuler.Visible = true;
            btnImprimer.Visible = false;

        }
        private void btnSuivant3_Click(object sender, EventArgs e)
        {

            btnSuivant1.Visible = false;
            //this.btnSuivant3.Location = new System.Drawing.Point(965, 31);
            btnSuivant2.Visible = false;
            btnSuivant3.Visible = false;
            btnSuivant4.Visible = false;

            btnAnteriuer1.Visible = false;
            panel8.Visible = true;
            panel7.Visible = false;
            panel6.Visible = false;
            this.panel8.Dock = System.Windows.Forms.DockStyle.Fill;
            panel4.Visible = false;

            //this.btnAnteriuer1.Location = new System.Drawing.Point(49, 18);
            btnAnteriuer2.Visible = false;
            btnAnteriuer3.Visible = true;
            btnAnteriuer4.Visible = false;

            //this.btnNew.Location = new System.Drawing.Point(88, 620);
            //this.btnCalculer.Location = new System.Drawing.Point(186, 620);
            //this.btnAnnuler.Location = new System.Drawing.Point(275, 620);
            //this.btnImprimer.Location = new System.Drawing.Point(364, 620);

            btnNew.Visible = false;
            btnCalculer.Visible = false;
            btnAnnuler.Visible = true;
            btnImprimer.Visible = true;
        }

        private void btnAnteriuer1_Click(object sender, EventArgs e)
        {

            panel6.Visible = false;
            panel7.Visible = false;
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            panel4.Visible = true;

            btnSuivant1.Visible = true;
            //this.btnSuivant1.Location = new System.Drawing.Point(965, 31);
            btnSuivant2.Visible = false;
            btnSuivant3.Visible = false;
            btnSuivant4.Visible = false;

            btnAnteriuer1.Visible = false;

            //this.btnAnteriuer1.Location = new System.Drawing.Point(49, 18);

            btnAnteriuer2.Visible = false;
            btnAnteriuer3.Visible = false;
            btnAnteriuer4.Visible = false;

            //this.btnNew.Location = new System.Drawing.Point(88, 620);
            //this.btnCalculer.Location = new System.Drawing.Point(186, 620);
            //this.btnAnnuler.Location = new System.Drawing.Point(275, 620);
            //this.btnImprimer.Location = new System.Drawing.Point(364, 620);

            //btnNew.Visible = true;
            //btnCalculer.Visible = true;
            //btnAnnuler.Visible = true;
            //btnImprimer.Visible = true;

        }

        private void btnAnteriuer2_Click(object sender, EventArgs e)
        {
            btnSuivant1.Visible = false;
            //this.btnSuivant3.Location = new System.Drawing.Point(965, 31);
            btnSuivant2.Visible = true;
            btnSuivant3.Visible = false;
            btnSuivant4.Visible = false;

            btnAnteriuer1.Visible = true;
            panel7.Visible = false;
            panel6.Visible = true;
            this.panel6.Dock = System.Windows.Forms.DockStyle.Fill;
            panel4.Visible = false;

            //this.btnAnteriuer1.Location = new System.Drawing.Point(49, 18);
            btnAnteriuer2.Visible = false;
            btnAnteriuer3.Visible = false;
            btnAnteriuer4.Visible = false;

            btnNew.Visible = false;
            btnCalculer.Visible = true;
            btnAnnuler.Visible = true;
            btnImprimer.Visible = false;


        }


        private void btnAnteriuer3_Click(object sender, EventArgs e)
        {
            btnSuivant1.Visible = false;
            //this.btnSuivant3.Location = new System.Drawing.Point(965, 31);
            btnSuivant2.Visible = true;
            btnSuivant3.Visible = false;
            btnSuivant4.Visible = false;

            btnAnteriuer1.Visible = false;
            panel7.Visible = true;
            panel6.Visible = false;
            this.panel7.Dock = System.Windows.Forms.DockStyle.Fill;
            panel8.Dock = System.Windows.Forms.DockStyle.Bottom;
            panel8.Visible = false;
            panel4.Visible = false;

            //this.btnAnteriuer1.Location = new System.Drawing.Point(49, 18);
            btnAnteriuer2.Visible = true;
            btnAnteriuer3.Visible = false;
            btnAnteriuer4.Visible = false;

            //this.btnNew.Location = new System.Drawing.Point(88, 620);
            //this.btnCalculer.Location = new System.Drawing.Point(186, 620);
            //this.btnAnnuler.Location = new System.Drawing.Point(275, 620);
            //this.btnImprimer.Location = new System.Drawing.Point(364, 620);

        }

        private void btnCalculer_Click(object sender, EventArgs e)
        {
            btnNew.Visible = false;
            this.btnCalculer.Visible = false;
            btnAnnuler.Visible = true;
            btnImprimer.Visible = true;
        }

        private void btnImprimer_Click(object sender, EventArgs e)
        {
            btnNew.Visible = true;
            btnCalculer.Visible = false;
            btnAnnuler.Visible = true;
            this.btnImprimer.Visible = false;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            frmFVE1_Load( sender,  e);
            activarCampos();
        }

        private void btnCalculer_Click_1(object sender, EventArgs e)
        {
            try
            {
            double l, s, st, sEH;
            m2 = 0;

            if (txtNbreEH.Text == string.Empty)
            {
                errorProvider1.SetError(txtNbreEH, "Saisir le nombre Equivalent-Habitant");
                txtNbreEH.Focus();

                return;
            }
            errorProvider1.Clear();

            if (txtConsJour.Text == string.Empty)
            {
                errorProvider1.SetError(txtConsJour, "Saisir la valeur de la Consom. Journ.");
                txtConsJour.Focus();
                return;
            }
            errorProvider1.Clear();

            if (cmbDCO.Text == string.Empty)
            {
                errorProvider1.SetError(cmbDCO, "Selectionner la valeur DCO");
                cmbDCO.Focus();
                return;
            }
            errorProvider1.Clear();

            if (cmbDBO5.Text == string.Empty)
            {
                errorProvider1.SetError(cmbDBO5, "Selectionner la valeur de DBO5");
                cmbDBO5.Focus();
                return;
            }
            errorProvider1.Clear();

            if (cmbMES.Text == string.Empty)
            {
                errorProvider1.SetError(cmbMES, "Selectionner la valeur de MES");
                cmbMES.Focus();
                return;
            }
            errorProvider1.Clear();

            if (cmbNTK.Text == string.Empty)
            {
                errorProvider1.SetError(cmbNTK, "Selectionner la valeur de NTK");
                cmbNTK.Focus();
                return;
            }
            errorProvider1.Clear();

            if (cmbLameEauSurfCasier.Text == string.Empty)
            {
                errorProvider1.SetError(cmbLameEauSurfCasier, "Selectionner la valeur de Lame d'eau");
                cmbLameEauSurfCasier.Focus();
                return;
            }
            errorProvider1.Clear();

            if (cmbHauteurLibre.Text == string.Empty)
            {
                errorProvider1.SetError(cmbHauteurLibre, "Selectionner la valeur de Hauteur Libre");
                cmbHauteurLibre.Focus();
                return;
            }
            errorProvider1.Clear();

            if (cmbHauteurFiltrante.Text == string.Empty)
            {
                errorProvider1.SetError(cmbHauteurFiltrante, "Selectionner la valeur de Hauteur Filtrante");
                cmbHauteurFiltrante.Focus();
                return;
            }
            errorProvider1.Clear();

            if (cmbHauteurTransition.Text == string.Empty)
            {
                errorProvider1.SetError(cmbHauteurTransition, "Selectionner la valeur de Hauteur Transition");
                cmbHauteurTransition.Focus();
                return;
            }
            errorProvider1.Clear();

            if (cmbHauteurDrainage.Text == string.Empty)
            {
                errorProvider1.SetError(cmbHauteurDrainage, "Selectionner la valeur de Hauteur Drainage");
                cmbHauteurDrainage.Focus();
                return;
            }
            errorProvider1.Clear();
            //VerificarDados();

            // 1.   Cálcul de Charge Hydraulique


            ConsJour = Convert.ToDouble(txtConsJour.Text);
            EH = Convert.ToDouble(txtNbreEH.Text);

            DebitJour = ConsJour * EH / 1000;

            lblDebitJour.Text = Convert.ToString((int)DebitJour);

            //txtDebitJourn.Text = Convert.ToString((int)DebitJour);

            // 2.	CALCUL CHARGES POLLUANTES

            DCO = Convert.ToDouble(cmbDCO.Text);
            DBO5 = Convert.ToDouble(cmbDBO5.Text);
            MES = Convert.ToDouble(cmbMES.Text);
            NTK = Convert.ToDouble(cmbNTK.Text);

            txtDCO.Text = Convert.ToString(Math.Round((DCO * EH), 2));
            txtDBO5.Text = Convert.ToString(Math.Round((DBO5 * EH), 2));
            txtMES.Text = Convert.ToString(Math.Round((MES * EH), 2));
            txtNTK.Text = Convert.ToString(Math.Round((NTK * EH), 2));


            // 3.	CALCUL CONCENTRATION POLLUANTE 

            txtCiDCO.Text = Convert.ToString(Math.Round(((DCO * EH) / DebitJour), 2));
            txtCiDBO5.Text = Convert.ToString(Math.Round(((DBO5 * EH) / DebitJour), 2));
            txtCiMES.Text = Convert.ToString(Math.Round(((MES * EH) / DebitJour), 2));
            txtCiNTK.Text = Convert.ToString(Math.Round(((NTK * EH) / DebitJour), 2));

            // 4.	SURFACE FILTRE VERTICAL ETAGE 1

            SurHLR = Convert.ToDouble(txtMiHLR.Text);
            SurfDCO = Convert.ToDouble(txtMiDCO.Text);
            SurfBDO5 = Convert.ToDouble(txtMiDBO5.Text);
            SurfMES = Convert.ToDouble(txtMiMES.Text);
            SurfNTK = Convert.ToDouble(txtMiNTK.Text);


            txtSurfHLR.Text = Convert.ToString(Math.Round((DebitJour / SurHLR), 2));
            txtSurfDCO.Text = Convert.ToString(Math.Round(((DCO * EH) / SurfDCO), 2));
            txtSurfDBO5.Text = Convert.ToString(Math.Round(((DBO5 * EH) / SurfBDO5), 2));
            txtSurfMES.Text = Convert.ToString(Math.Round(((MES * EH) / SurfMES), 2));
            txtSurfNTK.Text = Convert.ToString(Math.Round(((NTK * EH) / SurfNTK), 2));

            a = Convert.ToDouble(txtSurfHLR.Text);
            b = Convert.ToDouble(txtSurfDCO.Text);
            c = Convert.ToDouble(txtSurfDBO5.Text);
            d = Convert.ToDouble(txtSurfMES.Text);
            f = Convert.ToDouble(txtSurfNTK.Text);

            double[] v = { a, b, c, d, f };
            for (int i = 0; i < v.Length; i++)
            {
                if (v[i] >= m2) m2 = v[i];
            }
            if (m2 == a)
            {
                txtParamLimitant.Text = "HLR";
            }

            if (m2 == b) { txtParamLimitant.Text = "DCO"; }

            if (m2 == c) { txtParamLimitant.Text = "DBO5"; }

            if (m2 == d) { txtParamLimitant.Text = "MES"; }

            if (m2 == f) { txtParamLimitant.Text = "NTK"; }

            valConvert = Math.Round(m2, 1);

            if (valConvert <= 0)
            {
                MessageBox.Show("La surface = " + Math.Round(valConvert, 2) + " m2. \n Vérifier Debit d'entrée et le Nbre EH", "Erreur");
                return;
            }

            //if (valConvert == ((int)(valConvert) + 0.0))
            //{
            //    valConvert = ((int)(valConvert)) + 0.0;
            //    //MessageBox.Show("Surface Máx = " + valConvert, "Surface actuel");
            //}
            //else
            //if (valConvert < ((int)(valConvert )+ 0.5))
            //{
            //    valConvert = ((int)valConvert) + 0.5;
            //    //MessageBox.Show("Surface Máx = " + valConvert, "Surface actuel");
            //}
            //else if(valConvert > ((int)(valConvert)) + 0.5)
            //{
            //    valConvert = ((int)valConvert) + 1;
            //    //MessageBox.Show("Surface Máx = " + valConvert, "Surface actuel");
            //}

            Program.surface1 = valConvert;

            txtSufRetenue.Text = valConvert.ToString();

            l = (Math.Round(Math.Sqrt(valConvert), 1));
            lblLongueur.Text = l.ToString() + " m";

            // Valeur de la Longueur améliorée

            valConvert1 = Math.Round(Math.Sqrt(valConvert), 1);

            if (valConvert1 == ((int)(valConvert1) + 0.0))
            {
                valConvert1 = ((int)(valConvert1)) + 0.0;
            }
            else
                if (valConvert1 < ((int)(valConvert1) + 0.5))
                {
                    valConvert1 = ((int)valConvert1) + 0.5;
                }
                else if (valConvert1 > ((int)(valConvert1)) + 0.5)
                {
                    valConvert1 = ((int)valConvert1) + 1;
                }
            lblLongueurAmelioree.Text = valConvert1.ToString() + " m";

            // Surface unitaire d’un casier améliorée

            s = (Math.Round((Math.Pow(valConvert1, 2)), 2));

            lblSurfCasAmel.Text = s.ToString() + " m2";

            // Surface totale ( 3 casiers)

            st = (Math.Round((Math.Pow(valConvert1, 2)), 2) * 3);
            lblSurfTotal.Text = st.ToString() + " m2";

            // Surface par équivalent habitant

            sEH = Math.Round((st / EH), 2);
            lblSurfPourEH.Text = sEH.ToString() + " m2/EH";


            // 5.	CARACTERISTIQUES D’UNE BÂCHÉE 

            lameEau = Convert.ToDouble(cmbLameEauSurfCasier.Text);
            volUnit = s * lameEau;
            lblVolBache.Text = (Math.Round(volUnit, 2)).ToString() + " m3";

            nbreBacheParJour = DebitJour / volUnit;
            lblNbreBache.Text = (Math.Round(nbreBacheParJour, 2)).ToString() + " bâch./j";

            debitSurfMinRequis = Convert.ToDouble(txtDebitSurfMinRequise.Text);
            debitAlimCasier = s * debitSurfMinRequis;
            lblDebitAlimCasier.Text = (Math.Round(debitAlimCasier, 2)).ToString() + " m3/h";

            valConvert2 = Math.Round(debitAlimCasier, 1);

            if (valConvert2 == ((int)(valConvert2) + 0.0))
            {
                valConvert2 = ((int)(valConvert2)) + 0.0;
            }
            else
                if (valConvert2 < ((int)(valConvert2) + 0.5))
                {
                    valConvert2 = ((int)valConvert2) + 1;
                }
                else if (valConvert2 > ((int)(valConvert2)) + 0.5)
                {
                    valConvert2 = ((int)valConvert2) + 1;
                }

            lblDebitAlimCasierRetenu.Text = (Math.Round(valConvert2, 2)).ToString() + " m3/h";


            debitSurfReel = valConvert2 / s;
            lblDebitSurfReel.Text = (Math.Round(debitSurfReel, 2)).ToString() + " m3/h";


            taux = Convert.ToDouble(txtTauxConv.Text);
            frequenceAlimBache = valConvert2 / taux;
            lblFreqAlimParCasier.Text = (Math.Round(frequenceAlimBache, 2)).ToString() + " m3/min";

            dureeBache = volUnit / frequenceAlimBache;
            lblDureBache.Text = (Math.Round(dureeBache, 2)).ToString() + " min";

            // 6.VOLUME DE LA MASSE FILTRANTE

            // Calculs des hauteurs
            hL = Convert.ToDouble(cmbHauteurLibre.Text);
            hauteurLibre = Math.Sqrt(2) * hL * 2;

            hF = Convert.ToDouble(cmbHauteurFiltrante.Text);
            hauteurFiltrante = Math.Sqrt(2) * hF * 2;

            hT = Convert.ToDouble(cmbHauteurTransition.Text);
            hauteurTransition = Math.Sqrt(2) * hT * 2;

            hD = Convert.ToDouble(cmbHauteurDrainage.Text);
            hauteurDrainage = Math.Sqrt(2) * hD * 2;


            // Calculs des largeurs
            largeurDessusCoucheRev = valConvert1;
            largeurBaseCoucheRev = largeurDessusCoucheRev - hauteurLibre;

            largeurDessusCoucheFil = largeurBaseCoucheRev;
            largeurBaseCoucheFil = largeurDessusCoucheFil - hauteurFiltrante;

            largeurDessusCoucheTrans = largeurBaseCoucheFil;
            largeurBaseCoucheTrans = largeurDessusCoucheTrans - hauteurTransition;

            largeurDessusCoucheDrain = largeurBaseCoucheTrans;
            largeurBaseCoucheDrain = largeurDessusCoucheDrain - hauteurDrainage;
            //MessageBox.Show("largeurDessusCoucheRev = " + largeurDessusCoucheRev + "\n" + "largeurBaseCoucheRev = " + largeurBaseCoucheRev + "\n" + "largeurDessusCoucheFil = " + largeurDessusCoucheFil + "\n" +
            //                "largeurDessusCoucheTrans = " + largeurDessusCoucheTrans + "\n" + "largeurBaseCoucheTrans = " + largeurBaseCoucheTrans +
            //                "largeurDessusCoucheDrain = " + largeurDessusCoucheDrain + "largeurBaseCoucheDrain = " + largeurBaseCoucheDrain + "\n");
            //// Calculs des volumes

            volCoucheFiltr = Math.Round((0.5 * (largeurDessusCoucheFil + largeurBaseCoucheFil) * hF) * largeurBaseCoucheFil, 2);
            volCoucheTransit = Math.Round((0.5 * (largeurDessusCoucheTrans + largeurBaseCoucheTrans) * hT) * largeurBaseCoucheTrans, 2);
            volCoucheDrain = Math.Round((0.5 * (largeurDessusCoucheDrain + largeurBaseCoucheDrain) * hD) * largeurBaseCoucheDrain, 2);

            volumeTotal = volCoucheFiltr + volCoucheTransit + volCoucheDrain;
            volumeTotal3 = volumeTotal * 3;

            lblVolCoucheFiltrante.Text = volCoucheFiltr.ToString() + " m3";
            lblVolCoucheTransition.Text = volCoucheTransit.ToString() + " m3";
            lblVolCoucheDrainage.Text = volCoucheDrain.ToString() + " m3";
            lblVolumeTotal.Text = volumeTotal.ToString() + " m3";
            lblVolumeTotal3.Text = volumeTotal3.ToString() + " m3";

            

            Program.Consjournaliere1 = txtConsJour.Text;
            Program.NbreEquivHabit1 = txtNbreEH.Text;

            desactivarCampos();

            btnNew.Visible = false;
            this.btnCalculer.Visible = false;
            btnAnnuler.Visible = true;
            btnImprimer.Visible = true;
            btnSuivant2_Click( sender,  e);
            }
            catch (Exception)
            {
                
                MessageBox.Show("Vérifier les données d'entrée.","Erreur de digitation");
            }
        }

        private void btnImprimer_Click_1(object sender, EventArgs e)
        {
            panel4.Visible = true;
            panel6.Visible = false;
            panel7.Visible = false;
            panel8.Visible = false;
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;

            btnSuivant1.Visible = true;
            //this.btnSuivant1.Location = new System.Drawing.Point(965, 31);
            btnSuivant2.Visible = false;
            btnSuivant3.Visible = false;
            btnSuivant4.Visible = false;

            btnAnteriuer1.Visible = false;

            //this.btnAnteriuer1.Location = new System.Drawing.Point(49, 18);

            btnAnteriuer2.Visible = false;
            btnAnteriuer3.Visible = false;
            btnAnteriuer4.Visible = false;

            frmImpressionFVNonMesure frm = new frmImpressionFVNonMesure(txtNbreEH.Text, txtConsJour.Text, lblDebitJour.Text, cmbDCO.Text, cmbDBO5.Text, cmbMES.Text, cmbNTK.Text,
                                                    txtDCO.Text, txtDBO5.Text, txtMES.Text, txtNTK.Text, textBox3.Text, textBox4.Text, textBox5.Text, textBox6.Text, txtCiDCO.Text,
                                                    txtCiDBO5.Text, txtCiMES.Text, txtCiNTK.Text, txtMiHLR.Text, txtMiDCO.Text, txtMiDBO5.Text, txtMiMES.Text, txtMiNTK.Text,
                                                    txtSurfHLR.Text, txtSurfDCO.Text, txtSurfDBO5.Text, txtSurfMES.Text, txtSurfNTK.Text, txtParamLimitant.Text, txtSufRetenue.Text,
                                                    lblLongueurAmelioree.Text, lblLongueurAmelioree.Text, lblSurfCasAmel.Text, lblSurfTotal.Text, lblSurfPourEH.Text, cmbLameEauSurfCasier.Text,
                                                    txtDebitSurfMinRequise.Text, txtTauxConv.Text, lblVolBache.Text, lblNbreBache.Text, lblDebitAlimCasierRetenu.Text,
                                                    lblDebitSurfReel.Text, lblFreqAlimParCasier.Text, lblDureBache.Text, cmbHauteurLibre.Text, cmbHauteurFiltrante.Text,
                                                    cmbHauteurTransition.Text, cmbHauteurDrainage.Text, lblVolCoucheFiltrante.Text, lblVolCoucheTransition.Text,
                                                    lblVolCoucheDrainage.Text, lblVolumeTotal.Text, lblVolumeTotal3.Text);
            frm.Show();

            desactivarCampos();

            btnNew.Visible = true;
            btnCalculer.Visible = false;
            btnAnnuler.Visible = true;
            btnImprimer.Visible = false;
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            //panel6.Visible = false;
            //panel7.Visible = false;
            panel8.Visible = false;
            //this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;

            //btnSuivant1.Visible = true;
            ////this.btnSuivant1.Location = new System.Drawing.Point(965, 31);
            //btnSuivant2.Visible = false;
            //btnSuivant3.Visible = false;
            //btnSuivant4.Visible = false;

            //btnAnteriuer1.Visible = false;

            ////this.btnAnteriuer1.Location = new System.Drawing.Point(49, 18);

            //btnAnteriuer2.Visible = false;
            //btnAnteriuer3.Visible = false;
            //btnAnteriuer4.Visible = false;
            btnAnteriuer1_Click(sender, e);

            btnNew.Visible = true;
            btnCalculer.Visible = false;
            btnAnnuler.Visible = true;
            btnImprimer.Visible = false;
            annuler();
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
