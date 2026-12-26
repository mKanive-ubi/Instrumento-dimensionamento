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
    public partial class frmFVME1 : Form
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


        public frmFVME1()
        {
            InitializeComponent();
        }

        void annuler()
        {
            txtNbreEH.Text = string.Empty;
            txtConsJour.Text = string.Empty;

            txtDBO5_entree.Text = string.Empty;
            txtDCO_entree.Text = string.Empty;
            cmbHauteurDrainage.Text = string.Empty;
            cmbHauteurFiltrante.Text = string.Empty;
            cmbHauteurLibre.Text = string.Empty;
            cmbHauteurTransition.Text = string.Empty;
            cmbLameEauSurfCasier.Text = string.Empty;
            txtMES_entree.Text = string.Empty;
            txtNTK_entree.Text = string.Empty;

            desactivarCampos();

        }
        void activarCampos()
        {
            txtNbreEH.ReadOnly = false;
            txtConsJour.ReadOnly = false;

            txtDBO5_entree.Enabled = true;
            txtDCO_entree.Enabled = true;
            cmbHauteurDrainage.Enabled = true;
            cmbHauteurFiltrante.Enabled = true;
            cmbHauteurLibre.Enabled = true;
            cmbHauteurTransition.Enabled = true;
            cmbLameEauSurfCasier.Enabled = true;
            txtMES_entree.Enabled = true;
            txtNTK_entree.Enabled = true;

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

            txtDBO5_entree.Enabled = false;
            txtDCO_entree.Enabled = false;
            cmbHauteurDrainage.Enabled = false;
            cmbHauteurFiltrante.Enabled = false;
            cmbHauteurLibre.Enabled = false;
            cmbHauteurTransition.Enabled = false;
            cmbLameEauSurfCasier.Enabled = false;
            txtMES_entree.Enabled = false;
            txtNTK_entree.Enabled = false;

            btnCalculer.Enabled = false;
            btnAnnuler.Enabled = true;
            btnImprimer.Enabled = true;
            btnNew.Enabled = true;
        }

        private void frmFVME1_Load(object sender, EventArgs e)
        {

            txtNbreEH.ReadOnly = true;
            txtConsJour.ReadOnly = true;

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

            //this.btnAnteriuer1.Location = new System.Drawing.Point(49, 18);

            btnAnteriuer2.Visible = false;
            btnAnteriuer3.Visible = false;
            btnAnteriuer4.Visible = false;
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

            btnAnteriuer2.Visible = true;
            btnAnteriuer3.Visible = false;
            btnAnteriuer4.Visible = false;
        }

        private void btnCalculer_Click(object sender, EventArgs e)
        {
            try
            {

                double l, s, st, sEH;
                double DCO_MiMoy, DBO5_MiMoy, MES_MiMoy, NTK_MiMoy;
                double DCO_ChargePol, DBO5_ChargePol, MES_ChargePol, NTK_ChargePol;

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

                if (txtDCO_entree.Text == string.Empty)
                {
                    errorProvider1.SetError(txtDCO_entree, "Saisir la valeur DCO");
                    txtDCO_entree.Focus();
                    return;
                }
                errorProvider1.Clear();

                if (txtDBO5_entree.Text == string.Empty)
                {
                    errorProvider1.SetError(txtDBO5_entree, "Saisir la valeur de DBO5");
                    txtDBO5_entree.Focus();
                    return;
                }
                errorProvider1.Clear();

                if (txtMES_entree.Text == string.Empty)
                {
                    errorProvider1.SetError(txtMES_entree, "Saisir la valeur de MES");
                    txtMES_entree.Focus();
                    return;
                }
                errorProvider1.Clear();

                if (txtNTK_entree.Text == string.Empty)
                {
                    errorProvider1.SetError(txtNTK_entree, "Saisir la valeur de NTK");
                    txtNTK_entree.Focus();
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

                ConsJour = Convert.ToDouble(txtConsJour.Text);
                EH = Convert.ToDouble(txtNbreEH.Text);

                DebitJour = Math.Round((ConsJour * EH / 1000), 2);

                //lblDebitJour.Text = Convert.ToString((int)DebitJour);


                DCO = Convert.ToDouble(txtDCO_entree.Text);
                DBO5 = Convert.ToDouble(txtDBO5_entree.Text);
                MES = Convert.ToDouble(txtMES_entree.Text);
                NTK = Convert.ToDouble(txtNTK_entree.Text);

                txtDCO.Text = Convert.ToString(Math.Round((DCO * ConsJour), 2));
                txtDBO5.Text = Convert.ToString(Math.Round((DBO5 * ConsJour), 2));
                txtMES.Text = Convert.ToString(Math.Round((MES * ConsJour), 2));
                txtNTK.Text = Convert.ToString(Math.Round((NTK * ConsJour), 2));

                DCO_ChargePol = Convert.ToDouble(txtDCO.Text);
                DBO5_ChargePol = Convert.ToDouble(txtDBO5.Text);
                MES_ChargePol = Convert.ToDouble(txtMES.Text);
                NTK_ChargePol = Convert.ToDouble(txtNTK.Text);

                DCO_MiMoy = Math.Round((DCO_ChargePol / EH), 2);
                DBO5_MiMoy = Math.Round((DBO5_ChargePol / EH), 2);
                MES_MiMoy = Math.Round((MES_ChargePol / EH), 2);
                NTK_MiMoy = Math.Round((NTK_ChargePol / EH), 2);

                lblDCO_MiMoy.Text = DCO_MiMoy.ToString();
                lblDBO5_MiMoy.Text = DBO5_MiMoy.ToString();
                lblMES_MiMoy.Text = MES_MiMoy.ToString();
                lblNTK_MiMoy.Text = NTK_MiMoy.ToString();



                // 4.	SURFACE FILTRE VERTICAL ETAGE 1

                SurHLR = Convert.ToDouble(txtMiHLR.Text);
                SurfDCO = Convert.ToDouble(txtMiDCO.Text);
                SurfBDO5 = Convert.ToDouble(txtMiDBO5.Text);
                SurfMES = Convert.ToDouble(txtMiMES.Text);
                SurfNTK = Convert.ToDouble(txtMiNTK.Text);


                txtSurfHLR.Text = Convert.ToString(Math.Round((ConsJour / SurHLR), 2));
                txtSurfDCO.Text = Convert.ToString(Math.Round(((DCO * ConsJour) / SurfDCO), 2));
                txtSurfDBO5.Text = Convert.ToString(Math.Round(((DBO5 * ConsJour) / SurfBDO5), 2));
                txtSurfMES.Text = Convert.ToString(Math.Round(((MES * ConsJour) / SurfMES), 2));
                txtSurfNTK.Text = Convert.ToString((Math.Round(((NTK * ConsJour) / SurfNTK), 2)));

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
                //if (valConvert <= ((int)(valConvert) + 0.5))
                //{
                //    valConvert = ((int)valConvert) + 0.5;
                //    //MessageBox.Show("Surface Máx = " + valConvert, "Surface actuel");
                //}
                //else if (valConvert > ((int)(valConvert)) + 0.5)
                //{
                //    valConvert = ((int)valConvert) + 1;
                //    //MessageBox.Show("Surface Máx = " + valConvert, "Surface actuel");
                //}


                txtSufRetenue.Text = valConvert.ToString();

                Program.surface = valConvert;

                l = (Math.Round(Math.Sqrt(valConvert), 1));

                lblLongueur.Text = l.ToString();

                // Valeur de la Longueur améliorée

                valConvert1 = Math.Round(Math.Sqrt(valConvert), 1);

                //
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

                st = (Math.Round((Math.Pow(valConvert1, 2)), 2) * 3);
                sEH = Math.Round((st / EH), 2);


                while (sEH <= 1.2)
                {

                    valConvert1 = (valConvert1) + 0.5;
                    s = (Math.Round((Math.Pow(valConvert1, 2)), 2));
                    st = (Math.Round((Math.Pow(valConvert1, 2)), 2) * 3);
                    sEH = Math.Round((st / EH), 2);
                }
                lblLongueurAmelioree.Text = valConvert1.ToString() + " m";
                // Surface unitaire d’un casier améliorée

                lblSurfCasAmel.Text = s.ToString() + " m2";

                // Surface totale ( 3 casiers)           
                lblSurfTotal.Text = st.ToString() + " m2";

                // Surface par équivalent habitant        
                lblSurfPourEH.Text = sEH.ToString() + " m2/EH";

                // 5.	CARACTERISTIQUES D’UNE BÂCHÉE 

                lameEau = Convert.ToDouble(cmbLameEauSurfCasier.Text);
                volUnit = s * lameEau;
                lblVolBache.Text = (Math.Round(volUnit, 2)).ToString() + " m3";

                nbreBacheParJour = ConsJour / volUnit;
                lblNbreBache.Text = (Math.Round(nbreBacheParJour, 2)).ToString() + " bâchée/j";

                debitSurfMinRequis = Convert.ToDouble(txtDebitSurfMinRequise.Text);
                debitAlimCasier = s * debitSurfMinRequis;
                lblDebitAlimCasier.Text = (Math.Round(debitAlimCasier, 2)).ToString() + " m3/h";

                valConvert2 = Math.Round(debitAlimCasier, 1);

                if (valConvert2 == ((int)(valConvert2) + 0.0))
                {
                    valConvert2 = ((int)(valConvert2)) + 0.0;
                }
                else
                    if (valConvert2 <= ((int)(valConvert2) + 0.5))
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


                Program.Consjournaliere = txtConsJour.Text;

                Program.NbreEquivHabit = txtNbreEH.Text;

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
            //this.btnSuivant1.Location = new System.Drawing.Point(965, 31);
            btnSuivant2.Visible = false;
            btnSuivant3.Visible = false;
            btnSuivant4.Visible = false;

            btnAnteriuer1.Visible = false;

            //this.btnAnteriuer1.Location = new System.Drawing.Point(49, 18);

            btnAnteriuer2.Visible = false;
            btnAnteriuer3.Visible = false;
            btnAnteriuer4.Visible = false;

            frmImpressionFV1Mesure frm = new frmImpressionFV1Mesure(txtNbreEH.Text, txtConsJour.Text, textBox3.Text, textBox4.Text, textBox5.Text, textBox6.Text,
                                        txtDCO_entree.Text, txtDBO5_entree.Text, txtMES_entree.Text, txtNTK_entree.Text, txtMiHLR.Text, txtMiDCO.Text, txtMiDBO5.Text, txtMiMES.Text,
                                        txtMiNTK.Text, cmbLameEauSurfCasier.Text, txtDebitSurfMinRequise.Text, txtTauxConv.Text, cmbHauteurLibre.Text, cmbHauteurFiltrante.Text,
                                        cmbHauteurTransition.Text, cmbHauteurDrainage.Text, txtDCO.Text, txtDBO5.Text, txtMES.Text, txtNTK.Text, txtSurfHLR.Text,
                                         txtSurfDBO5.Text, txtSurfDCO.Text, txtSurfMES.Text, txtSurfNTK.Text, txtParamLimitant.Text, txtSufRetenue.Text, lblLongueurAmelioree.Text,
                                        lblLongueurAmelioree.Text, lblSurfCasAmel.Text, lblSurfTotal.Text, lblSurfPourEH.Text, lblVolBache.Text, lblNbreBache.Text,
                                        lblDebitAlimCasierRetenu.Text, lblDebitSurfReel.Text, lblFreqAlimParCasier.Text, lblDureBache.Text, lblVolCoucheFiltrante.Text,
                                        lblVolCoucheTransition.Text, lblVolCoucheDrainage.Text, lblVolumeTotal.Text, lblVolumeTotal3.Text, lblDCO_MiMoy.Text, lblDBO5_MiMoy.Text,
                                        lblMES_MiMoy.Text, lblNTK_MiMoy.Text);
            frm.Show();

            desactivarCampos();

            btnNew.Visible = true;
            btnCalculer.Visible = false;
            btnAnnuler.Visible = true;
            btnImprimer.Visible = false;
            }
            catch (Exception)
            {
                
                MessageBox.Show("Vérifier les données.","Erreur");
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            activarCampos();
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            //panel6.Visible = false;
            //panel7.Visible = false;
            //panel8.Visible = false;
            panel8.Visible = false;
            //this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;

            //btnSuivant1.Visible = true;
            //btnSuivant2.Visible = false;
            //btnSuivant3.Visible = false;
            //btnSuivant4.Visible = false;

            //btnAnteriuer1.Visible = false;
            //btnAnteriuer2.Visible = false;
            //btnAnteriuer3.Visible = false;
            //btnAnteriuer4.Visible = false;

            btnAnteriuer1_Click( sender,  e);

            btnNew.Visible = true;
            btnCalculer.Visible = false;
            btnAnnuler.Visible = true;
            btnImprimer.Visible = false;
            annuler();
        }
    }
}
