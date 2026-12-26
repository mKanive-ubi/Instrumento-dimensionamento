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
    public partial class frmFVME2 : Form
    {

        double EH; // Nombre Equivalent Habitant
        double ConsJour; // Consommation Journalière
        double DebitJour; // Débit Journalier

        double DCO, DBO5, MES, NTK, SurHLR, SurfDCO, SurfBDO5, SurfMES, SurfNTK, a, b, c, d, f, m, n, m1, m2, valConvert, valConvert1;
        string surf, surfRet;

        double volUnit, lameEau, nbreBacheParJour, debitAlimCasier, debitSurfMinRequis, valConvert2, debitSurfReel, taux, frequenceAlimBache, dureeBache;
        double hauteurLibre, hauteurFiltrante, hauteurTransition, hauteurDrainage, hL, hF, hT, hD;
        double largeurDessusCoucheRev, largeurBaseCoucheRev, largeurDessusCoucheFil, largeurBaseCoucheFil, largeurDessusCoucheTrans, largeurBaseCoucheTrans;
        double largeurDessusCoucheDrain, largeurBaseCoucheDrain;
        double volCoucheFiltr, volCoucheTransit, volCoucheDrain, volumeTotal, volumeTotal3;

        public frmFVME2()
        {
            InitializeComponent();
        }
        void annuler()
        {
            txtNbreEH.Text = string.Empty;
            txtConsJour.Text = string.Empty;
            txtNbreEH.ReadOnly = true;
            txtConsJour.ReadOnly = true;

            //cmbDBO5.Text = string.Empty;
            //cmbDCO.Text = string.Empty;
            cmbHauteurDrainage.Text = string.Empty;
            cmbHauteurFiltrante.Text = string.Empty;
            cmbHauteurLibre.Text = string.Empty;
            cmbHauteurTransition.Text = string.Empty;
            cmbLameEauSurfCasier.Text = string.Empty;
            //cmbMES.Text = string.Empty;
            //cmbNTK.Text = string.Empty;

            desactivarCampos();

        }
        void activarCampos()
        {
            txtNbreEH.ReadOnly = false;
            txtConsJour.ReadOnly = false;

            //cmbDBO5.Enabled = true;
            //cmbDCO.Enabled = true;
            cmbHauteurDrainage.Enabled = true;
            cmbHauteurFiltrante.Enabled = true;
            cmbHauteurLibre.Enabled = true;
            cmbHauteurTransition.Enabled = true;
            cmbLameEauSurfCasier.Enabled = true;
            //cmbMES.Enabled = true;
            //cmbNTK.Enabled = true;

            btnCalculer.Enabled = true;
            btnAnnuler.Enabled = true;
            btnImprimer.Enabled = true;
            btnNew.Enabled = false;

            txtNbreEH.Focus();
        }
        void desactivarCampos()
        {
            

            //cmbDBO5.Enabled = false;
            //cmbDCO.Enabled = false;
            cmbHauteurDrainage.Enabled = false;
            cmbHauteurFiltrante.Enabled = false;
            cmbHauteurLibre.Enabled = false;
            cmbHauteurTransition.Enabled = false;
            cmbLameEauSurfCasier.Enabled = false;
            //cmbMES.Enabled = false;
            //cmbNTK.Enabled = false;

            btnCalculer.Enabled = false;
            btnAnnuler.Enabled = true;
            btnImprimer.Enabled = true;
            btnNew.Enabled = true;
        }
        private void frmFVME2_Load(object sender, EventArgs e)
        {
            txtNbreEH.ReadOnly = true;
            txtConsJour.ReadOnly = true;
            
            panel4.Visible = true;
            panel6.Visible = false;
            panel8.Visible = false;
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;

            btnSuivant1.Visible = true;
            btnSuivant2.Visible = false;
            btnSuivant3.Visible = false;
            btnSuivant4.Visible = false;

            btnAnteriuer1.Visible = false;
            btnAnteriuer2.Visible = false;
            btnAnteriuer3.Visible = false;
            btnAnteriuer4.Visible = false;

            annuler();

            txtConsJour.Text = Program.Consjournaliere;

            txtNbreEH.Text = Program.NbreEquivHabit;

            btnNew.Visible = true;
            btnCalculer.Visible = false;
            btnAnnuler.Visible = true;
            btnImprimer.Visible = false;
        }

        private void btnSuivant1_Click(object sender, EventArgs e)
        {
            btnSuivant1.Visible = false;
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

            btnSuivant2.Visible = false;
            btnSuivant3.Visible = true;
            btnSuivant4.Visible = false;

            btnAnteriuer1.Visible = false;
            panel7.Visible = true;
            panel6.Visible = false;
            panel8.Visible = false;
            this.panel7.Dock = System.Windows.Forms.DockStyle.Fill;
            panel4.Visible = false;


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
            btnSuivant2.Visible = false;
            btnSuivant3.Visible = false;
            btnSuivant4.Visible = false;

            btnAnteriuer1.Visible = false;
            panel8.Visible = true;
            panel7.Visible = false;
            panel6.Visible = false;
            this.panel8.Dock = System.Windows.Forms.DockStyle.Fill;
            panel4.Visible = false;

            btnAnteriuer2.Visible = false;
            btnAnteriuer3.Visible = true;
            btnAnteriuer4.Visible = false;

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
            btnAnteriuer2.Visible = false;
            btnAnteriuer3.Visible = false;
            btnAnteriuer4.Visible = false;
        }

        private void btnAnteriuer2_Click(object sender, EventArgs e)
        {
            btnSuivant1.Visible = false;
            btnSuivant2.Visible = true;
            btnSuivant3.Visible = false;
            btnSuivant4.Visible = false;

            btnAnteriuer1.Visible = true;
            panel7.Visible = false;
            panel6.Visible = true;
            this.panel6.Dock = System.Windows.Forms.DockStyle.Fill;
            panel4.Visible = false;

            btnAnteriuer2.Visible = false;
            btnAnteriuer3.Visible = false;
            btnAnteriuer4.Visible = false;

            btnNew.Visible = false;
            btnCalculer.Visible = true;
            btnAnnuler.Visible = true;
            btnImprimer.Visible = false;
        }

        private void btnAnteriuer4_Click(object sender, EventArgs e)
        {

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
        }

        private void btnCalculer_Click(object sender, EventArgs e)
        {
            try
            {
                            double surface;
            double l, s, st, f, sEH;
            double DBO5Enlev, DCOEnlev, MESEnlev, NTKEnlev;
            double DBO5_ChargeReel, DCO_ChargeReel, MES_ChargeReel, NTK_ChargeReel;
            double DCO_CharMin, DBO5_CharMin, MES_CharMin, NTK_CharMin, HLR_CharMin;
            double DCO_TxCharPol, DBO5_TxCharPol, MES_TxCharPol, NTK_TxCharPol;

            m2 = 0;

            surface = Program.surface;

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

            // 1.   Cálcul de Charge Hydraulique

            ConsJour = Convert.ToDouble(txtConsJour.Text);
            EH = Convert.ToDouble(txtNbreEH.Text);

            DebitJour = ConsJour * EH / 1000;

            lblDebitJour.Text = txtConsJour.Text;
                //Convert.ToString((int)DebitJour);

            //txtDebitJourn.Text = Convert.ToString((int)DebitJour);

            // 2.	CALCUL CHARGES POLLUANTES

            DCO = Convert.ToDouble(txtCPDCO.Text);
            DBO5 = Convert.ToDouble(txtCPDBO5.Text);
            MES = Convert.ToDouble(txtCPMES.Text);
            NTK = Convert.ToDouble(txtCPNTK.Text);

            // 	    Charge enlevée effluent sur la surface d’un casier au 1er étage :
            DBO5Enlev = (DBO5 * 0.9); DCOEnlev = (DCO * 0.8); MESEnlev = (MES * 0.9);
            NTKEnlev = (Math.Pow(NTK, 0.8126)) * 1.1128;

            //   	Charge sur la surface du filtre
            DBO5_ChargeReel = DBO5 - DBO5Enlev; DCO_ChargeReel = DCO - DCOEnlev; MES_ChargeReel = MES - MESEnlev; NTK_ChargeReel = NTK - NTKEnlev;

            if (Program.surface == 0)
            {
                MessageBox.Show("Verifiez la surface retenue aux 1º étage", "Erreur Surface 1º étage");
                annuler();
                return;
            }
            surf = surface.ToString();
            txtDCO.Text = Convert.ToString(Math.Round((DCO_ChargeReel * surface), 2));
            txtDBO5.Text = Convert.ToString(Math.Round((DBO5_ChargeReel * surface), 2));
            txtMES.Text = Convert.ToString(Math.Round((MES_ChargeReel * surface), 2));
            txtNTK.Text = Convert.ToString(Math.Round((NTK_ChargeReel * surface), 2));



            // 3.	CALCUL CONCENTRATION POLLUANTE 

            txtCiDCO.Text = Convert.ToString((Math.Round(((DCO_ChargeReel * surface) / ConsJour), 2)));
            txtCiDBO5.Text = Convert.ToString((Math.Round(((DBO5_ChargeReel * surface) / ConsJour), 2)));
            txtCiMES.Text = Convert.ToString((Math.Round(((MES_ChargeReel * surface) / ConsJour), 2)));
            txtCiNTK.Text = Convert.ToString((Math.Round(((NTK_ChargeReel * surface) / ConsJour), 2)));

            // 4.	SURFACE FILTRE VERTICAL ETAGE 2

            SurHLR = Convert.ToDouble(txtMiHLR.Text);
            SurfDCO = Convert.ToDouble(txtDCO_ChargeMin.Text);
            SurfBDO5 = Convert.ToDouble(txtDBO5_ChargeMin.Text);
            SurfMES = Convert.ToDouble(txtMES_ChargeMin.Text);
            SurfNTK = Convert.ToDouble(txtNTK_ChargeMin.Text);


            txtSurfHLR.Text = Convert.ToString(Math.Round((ConsJour / SurHLR), 2));
            txtSurfDCO.Text = Convert.ToString(Math.Round(((DCO_ChargeReel * surface) / SurfDCO), 2));
            txtSurfDBO5.Text = Convert.ToString(Math.Round(((DBO5_ChargeReel * surface) / SurfBDO5), 2));
            txtSurfMES.Text = Convert.ToString(Math.Round(((MES_ChargeReel * surface) / SurfMES), 2));
            txtSurfNTK.Text = Convert.ToString(Math.Round(((NTK_ChargeReel * surface) / SurfNTK), 2));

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

            valConvert = Math.Round(m2, 2);

            if (valConvert <= 0)
            {
                MessageBox.Show("La surface = " + Math.Round(valConvert, 2) + " m2.\nVérifier Debit d'entrée et le Nbre EH", "Erreur");
                return;
            }


            surfRet = valConvert.ToString();

            Program.surfretenue = surfRet;

            if (valConvert == ((int)(valConvert) + 0.0))
            {
                valConvert = ((int)(valConvert)) + 0.0;
                //MessageBox.Show("Surface Máx = " + valConvert, "Surface actuel");
            }
            else
                if (valConvert < ((int)(valConvert) + 0.5))
                {
                    valConvert = ((int)valConvert) + 0.5;
                    //MessageBox.Show("Surface Máx = " + valConvert, "Surface actuel");
                }
                else if (valConvert > ((int)(valConvert)) + 0.5)
                {
                    valConvert = ((int)valConvert) + 1;
                    //MessageBox.Show("Surface Máx = " + valConvert, "Surface actuel");
                }


            txtSufRetenue.Text = valConvert.ToString();

            l = (Math.Round(Math.Sqrt(valConvert), 2));
            lblLongueur.Text = l.ToString() + " m";

            // Valeur de la Longueur améliorée

            valConvert1 = Math.Round(Math.Sqrt(valConvert), 2);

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
            s = (Math.Round((Math.Pow(valConvert1, 2)), 2));
            st = (Math.Round((Math.Pow(valConvert1, 2)), 2) * 2);
            sEH = Math.Round((st / EH), 2);

            while (sEH <= 0.8)
            {

                valConvert1 = (valConvert1) + 0.5;
                s = (Math.Round((Math.Pow(valConvert1, 2)), 2));
                st = (Math.Round((Math.Pow(valConvert1, 2)), 2) * 2);
                sEH = Math.Round((st / EH), 2);
            }
            lblLongueurAmelioree.Text = valConvert1.ToString() + " m";

            // Surface unitaire d’un casier améliorée
            lblSurfCasAmel.Text = s.ToString() + " m2";

            // Surface totale ( 2 casiers)
            lblSurfTotal.Text = st.ToString() + " m2";
            label60.Text = "3.4 Surface total (2 casiers):";

            // Surface par équivalent habitant
            lblSurfPourEH.Text = sEH.ToString() + " m2/EH";


            // 5.	CARACTERISTIQUES D’UNE BÂCHÉE 

            lameEau = Convert.ToDouble(cmbLameEauSurfCasier.Text);
            //          Volume unitaire d’une bâchée 
            volUnit = s * lameEau;
            lblVolBache.Text = (Math.Round(volUnit, 2)).ToString() + " m3";

            //          Nombre de bâchée /j
            nbreBacheParJour = ConsJour / volUnit;
            lblNbreBache.Text = (Math.Round(nbreBacheParJour, 2)).ToString() + " bâch./j";

            //          Débit d'alimentation en eau usée casier (m3/h)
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
            //          Débit surfacique minimale requise pour 95 m3/h devient
            lblDebitAlimCasierRetenu.Text = (Math.Round(valConvert2, 3)).ToString() + " m3/h";


            debitSurfReel = valConvert2 / s;
            lblDebitSurfReel.Text = (Math.Round(debitSurfReel, 3)).ToString() + " m3/m2/h";

            //          Fréquence alimentation bâchée sur le casier (fréq/bachée)
            taux = Convert.ToDouble(txtTauxConv.Text);
            frequenceAlimBache = valConvert2 / taux;
            lblFreqAlimParCasier.Text = (Math.Round(frequenceAlimBache, 2)).ToString() + " m3/min/bâch.";

            //          Durée bâchée (T) 
            dureeBache = volUnit / frequenceAlimBache;
            lblDureBache.Text = (Math.Round(dureeBache, 2)).ToString() + " min";


            // 4.	Caractéristiques effluent sortie filtre 2eme étage


            double DBO5_Enlev, DCO_Enlev, MES_Enlev, NTK_Enlev;
            double DBO5_ChargeReelle, DCO_ChargeReelle, MES_ChargeReelle, NTK_ChargeReelle;
            double DBO5_Mi, DCO_Mi, MES_Mi, NTK_Mi;
            double DBO5_Cons, DCO_Cons, MES_Cons, NTK_Cons;

            DCO_CharMin = Convert.ToDouble(txtDCO_ChargeMinReq.Text);
            DBO5_CharMin = Convert.ToDouble(txtDBO5_ChargeMinReq.Text);
            MES_CharMin = Convert.ToDouble(txtMES_ChargeMinReq.Text);
            NTK_CharMin = Convert.ToDouble(txtNTK_ChargeMinReq.Text);
            HLR_CharMin = Convert.ToDouble(txtHLR_ChargeMinReq.Text);

            DCO_TxCharPol = Convert.ToDouble(txtDCO_TxCharPol.Text);
            DBO5_TxCharPol = Convert.ToDouble(txtDBO5_TxCharPol.Text);
            MES_TxCharPol = Convert.ToDouble(txtMES_TxCharPol.Text);
            NTK_TxCharPol = Convert.ToDouble(txtNTK_TxCharPol.Text);

            //         Charge enlevée effluent sortie 2eme étage (g/m2.j)= 
            //Taux de charge enlevée (g/m2.j) * charge minimum enlevée au 2eme étage filtre vertical (g/m2.j)
            DBO5_Enlev = DBO5_CharMin * DBO5_TxCharPol;
            DCO_Enlev = DCO_CharMin * DCO_TxCharPol;
            MES_Enlev = MES_CharMin * MES_TxCharPol;
            NTK_Enlev = NTK_TxCharPol * Math.Pow(NTK_CharMin, 0.8622);

            //      Charge réelle sur la surface du filtre 2eme étage (g / m2.j) = 
            // charge minimum enlevée(g / m2.j) – charge enlevée effluent sortie 2eme étage(g / m2.j)

            DBO5_ChargeReelle = DBO5_CharMin - DBO5_Enlev;
            DCO_ChargeReelle = DCO_CharMin - DCO_Enlev;
            MES_ChargeReelle = MES_CharMin - MES_Enlev;
            NTK_ChargeReelle = NTK_CharMin - NTK_Enlev;

            //      Charge polluant enlevée sur la surface d’un casier au 2eme étage (g / j) = 
            // charge réelle sur la surface du filtre 2eme étage(g / m2.j) * surface unitaire d’un casier au 2eme étage(m2)

            DBO5_Mi = Math.Round((DBO5_ChargeReelle * c), 2);
            DCO_Mi = Math.Round((DCO_ChargeReelle * b), 2);
            MES_Mi = Math.Round((MES_ChargeReelle * d), 2);
            NTK_Mi = Math.Round((NTK_ChargeReelle * f), 2);

            //  	Concentration polluant enlevée sur la surface d’un casier au 2eme étage (mg/L) = 
            // charge polluant enlevé sur la surface d’un casier 2eme étage / débit journalier (m3/j)

            DBO5_Cons = Math.Round((DBO5_Mi / ConsJour), 2);
            DCO_Cons = Math.Round((DCO_Mi / ConsJour), 2);
            MES_Cons = Math.Round((MES_Mi / ConsJour), 2);
            NTK_Cons = Math.Round((NTK_Mi / ConsJour), 2);

            txtDCO_chargePolEfTraite.Text = DCO_Mi.ToString();
            txtDBO5_chargePolEfTraite.Text = DBO5_Mi.ToString();
            txtMES_chargePolEfTraite.Text = MES_Mi.ToString();
            txtNTK_chargePolEfTraite.Text = NTK_Mi.ToString();

            txtDCO_ConcEfTraite.Text = DCO_Cons.ToString();
            txtDBO5_ConcEfTraite.Text = DBO5_Cons.ToString();
            txtMES_ConcEfTraite.Text = MES_Cons.ToString();
            txtNTK_ConcEfTraite.Text = NTK_Cons.ToString();


            //5.	Charge polluant actuellement par casier au 2eme étage 
            double h, x, j, k, t, q, p, o;
            h = Convert.ToDouble(txtDCO.Text); /*x = Convert.ToDouble(lblSurfCasAmel.Text);*/
            k = Convert.ToDouble(txtDBO5.Text);
            t = Convert.ToDouble(txtMES.Text);
            p = Convert.ToDouble(txtNTK.Text);
            txtDCO_MiApliquee.Text = (Math.Round((h / s), 2)).ToString();
            txtDBO5_MiApliquee.Text = (Math.Round((k / s), 2)).ToString();
            txtMES_MiApliquee.Text = (Math.Round((t / s), 2)).ToString();
            txtNTK_MiApliquee.Text = (Math.Round((p / s), 2)).ToString();

            txtHLR_MiApliquee.Text = (Math.Round((ConsJour / s), 2)).ToString();


            //txtDCO_ChargMoy.Text = txtDCO_MiApliquee.Text;
            //txtDBO5ChargMoy.Text = txtDBO5_MiApliquee.Text;
            //txtMES_ChargMoy.Text = txtMES_MiApliquee.Text;
            //txtNTK_ChargMoy.Text = txtNTK_MiApliquee.Text;
            //txtHLR_ChargMoy.Text = txtHLR_MiApliquee.Text;

            ////txtSurfRetenueChargMoy.Text = txtSufRetenue.Text;
            //txtDebitJourChargMoy.Text = DebitJour.ToString();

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
            volumeTotal3 = volumeTotal * 2;

            lblVolCoucheFiltrante.Text = volCoucheFiltr.ToString() + " m3";
            lblVolCoucheTransition.Text = volCoucheTransit.ToString() + " m3";
            lblVolCoucheDrainage.Text = volCoucheDrain.ToString() + " m3";
            lblVolumeTotal.Text = volumeTotal.ToString() + " m3";
            lblVolumeTotal3.Text = volumeTotal3.ToString() + " m3";
            //label79.Text = "Volume totale (2) filtres étage 2:";

            Program.lameEauMesure = cmbLameEauSurfCasier.Text;
            Program.hauteurLibreMesure = cmbHauteurLibre.Text;
            Program.coucheFiltranteMesure = cmbHauteurFiltrante.Text;
            Program.coucheTransitionMesure = cmbHauteurTransition.Text;
            Program.coucheDrainageMesure = cmbHauteurDrainage.Text;


            Show();
            desactivarCampos();

            btnNew.Visible = false;
            this.btnCalculer.Visible = false;
            btnAnnuler.Visible = true;
            btnImprimer.Visible = true;
            btnSuivant2_Click(sender, e);
            }
            catch (Exception)
            {
                
                MessageBox.Show("Vérifier les données d'entrée.","Erreur de digitation");
            }
        }

        private void btnImprimer_Click(object sender, EventArgs e)
        {
            try
            {
                panel4.Visible = true;
            panel6.Visible = false;
            panel7.Visible = false;
            panel8.Visible = false;
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;

            btnSuivant1.Visible = true;
            btnSuivant2.Visible = false;
            btnSuivant3.Visible = false;
            btnSuivant4.Visible = false;

            btnAnteriuer1.Visible = false;
            btnAnteriuer2.Visible = false;
            btnAnteriuer3.Visible = false;
            btnAnteriuer4.Visible = false;

            frmImpressionFVMesure2 fr = new frmImpressionFVMesure2(txtNbreEH.Text, txtConsJour.Text, surf, textBox3.Text, textBox4.Text, textBox5.Text, textBox6.Text, txtCPDCO.Text,
                                                                         txtCPDBO5.Text, txtCPMES.Text, txtCPNTK.Text, txtMiHLR.Text, txtDCO_ChargeMin.Text, txtDBO5_ChargeMin.Text,
                                                                         txtMES_ChargeMin.Text, txtNTK_ChargeMin.Text, cmbLameEauSurfCasier.Text, txtDebitSurfMinRequise.Text, txtTauxConv.Text,
                                                                         txtMiHLR.Text, txtDCO_ChargeMin.Text, txtDBO5_ChargeMin.Text, txtMES_ChargeMin.Text,
                                                                         txtNTK_ChargeMin.Text, lblSurfCasAmel.Text, txtConsJour.Text,

                                                                          txtDCO_chargePolEfTraite.Text, txtDBO5_chargePolEfTraite.Text, txtMES_chargePolEfTraite.Text,
                                                                         txtNTK_chargePolEfTraite.Text,

                                                                         cmbHauteurLibre.Text, cmbHauteurFiltrante.Text, cmbHauteurTransition.Text,
                                                                         cmbHauteurDrainage.Text,

                                                                         txtDCO.Text, txtDBO5.Text, txtMES.Text, txtNTK.Text, txtCiDCO.Text, txtCiDBO5.Text,
                                                                         txtCiMES.Text, txtCiNTK.Text, txtSurfHLR.Text, txtSurfDBO5.Text, txtSurfDCO.Text, txtSurfMES.Text,
                                                                         txtSurfNTK.Text, txtParamLimitant.Text, surfRet +" m2", lblLongueurAmelioree.Text,
                                                                         lblLongueurAmelioree.Text, lblSurfCasAmel.Text, lblSurfTotal.Text, lblSurfPourEH.Text, lblVolBache.Text,
                                                                         lblNbreBache.Text, lblDebitAlimCasierRetenu.Text, lblDebitSurfReel.Text, lblFreqAlimParCasier.Text,
                                                                         lblDureBache.Text,

                                                                         txtDCO_chargePolEfTraite.Text, txtDBO5_chargePolEfTraite.Text, txtMES_chargePolEfTraite.Text,
                                                                         txtNTK_chargePolEfTraite.Text, txtDCO_ConcEfTraite.Text, txtDBO5_ConcEfTraite.Text, txtMES_ConcEfTraite.Text,
                                                                         txtNTK_ConcEfTraite.Text, txtHLR_MiApliquee.Text, txtDCO_MiApliquee.Text, txtDBO5_MiApliquee.Text,
                                                                         txtMES_MiApliquee.Text, txtNTK_MiApliquee.Text, lblVolCoucheFiltrante.Text, lblVolCoucheTransition.Text,
                                                                         lblVolCoucheDrainage.Text, lblVolumeTotal.Text, lblVolumeTotal3.Text);

            fr.Show();



            desactivarCampos();

            btnNew.Visible = true;
            btnCalculer.Visible = false;
            btnAnnuler.Visible = true;
            btnImprimer.Visible = false;
            }
            catch (Exception)
            {
                
                MessageBox.Show("Vérifier les données d'impression.","Erreur");
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            frmFVME2_Load(sender, e);
            activarCampos();
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            panel4.Visible = true;
            panel6.Visible = false;
            panel8.Visible = false;
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;

            btnSuivant1.Visible = true;
            btnSuivant2.Visible = false;
            btnSuivant3.Visible = false;
            btnSuivant4.Visible = false;

            btnAnteriuer1.Visible = false;
            btnAnteriuer2.Visible = false;
            btnAnteriuer3.Visible = false;
            btnAnteriuer4.Visible = false;

            //desactivarCampos();

            txtConsJour.Text = Program.Consjournaliere;

            txtNbreEH.Text = Program.NbreEquivHabit;

            btnNew.Visible = true;
            btnCalculer.Visible = false;
            btnAnnuler.Visible = true;
            btnImprimer.Visible = false;
            //annuler();
        }


    }
}
