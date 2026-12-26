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
    public partial class frmFHNME2 : Form
    {
        public frmFHNME2()
        {
            InitializeComponent();
        }
        double EH; // Nombre Equivalent Habitant
        double ConsJour; // Consommation Journalière
        double DebitJour; // Débit Journalier
        double DBO5, Rendement_reacteur_UASB, ChargeHydro, ConcentrationHydro, Surface_Filtre_Horizontal, S, L, l, SurfAmel, SurfTot, SurfEH;
        double TauxChargeHydraul, TempsSejour, TauxChargeOrganiq, Porosite;
        string casierSerie, debiAnuel, tauxpollution, chargePolSurfMax;

        double hauteurLibre, hauteurFiltrante, HauteurZoneNonSature, HauteurZoneSature, hL, hF, hT, hD;
        double largeurBaseZoneSaturee, largeurDessusZoneSaturee, largeurBaseZoneNonSaturee, LargeurDessusZoneNonSaturee, largeurBaseZoneLibre, largeurDessusZoneLibre;
        double largeurDessusCoucheDrain, largeurBaseCoucheDrain;
        double volZoneNonSaturee, volZoneSaturee, CP, volumeTotal, volumeTotal3;

        double VolSatParCasier, VolNonSAtParCasier, VolTotSatNonSatParCasier, VolTotFiltre;

        double SectTransversale, ChargePolluanteSortieReacteur, ChargePolluanteSectionTransversale;
        bool x = true;

        int kA, ConcentReacteur, ConcentrationBruit, p;

        void annuler()
        {
            txtNbreEH.Text = string.Empty;
            txtConsJour.Text = string.Empty;
            txtPorosite.Text = string.Empty;

            cmbDBO5.Text = string.Empty;
            cmbKA.Text = string.Empty;
            cmbConcentrationBruit.Text = string.Empty;
            cmbHauteurZoneNonSature.Text = string.Empty;
            cmbHauteurLibre.Text = string.Empty;
            cmbHauteurZoneSature.Text = string.Empty;

            desactivarCampos();

        }
        void activarCampos()
        {
            txtNbreEH.ReadOnly = false;
            txtConsJour.ReadOnly = false;
            txtPorosite.ReadOnly = false;
            txtConcentReacteur.ReadOnly = false;

            cmbDBO5.Enabled = true;
            cmbKA.Enabled = true;
            cmbConcentrationBruit.Enabled = true;
            cmbHauteurZoneNonSature.Enabled = true;
            cmbHauteurLibre.Enabled = true;
            cmbHauteurZoneSature.Enabled = true;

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
            txtPorosite.ReadOnly = true;
            txtConcentReacteur.ReadOnly = true;

            cmbDBO5.Enabled = false;
            cmbKA.Enabled = false;
            cmbConcentrationBruit.Enabled = false;
            cmbHauteurZoneNonSature.Enabled = false;
            cmbHauteurLibre.Enabled = false;
            cmbHauteurZoneSature.Enabled = false;

            btnCalculer.Enabled = false;
            btnAnnuler.Enabled = true;
            btnImprimer.Enabled = true;
            btnNew.Enabled = true;
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label44_Click(object sender, EventArgs e)
        {

        }

        private void frmFHE1_Load(object sender, EventArgs e)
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
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            frmFHE1_Load(sender, e);
            activarCampos();
        }

        private void btnCalculer_Click(object sender, EventArgs e)
        {
            try
            {
                double dj, n, a, b, c, d;
                p = 3;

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

                if (txtPorosite.Text == string.Empty)
                {
                    errorProvider1.SetError(txtPorosite, "Saisir la valeur de la Consom. Journ.");
                    txtPorosite.Focus();
                    return;
                }
                errorProvider1.Clear();

                if (cmbConcentrationBruit.Text == string.Empty)
                {
                    errorProvider1.SetError(cmbConcentrationBruit, "Selectionner la valeur de Concentration bruit de fond");
                    cmbConcentrationBruit.Focus();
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

                if (cmbHauteurZoneNonSature.Text == string.Empty)
                {
                    errorProvider1.SetError(cmbHauteurZoneNonSature, "Selectionner la valeur de Hauteur Zone non-saturée");
                    cmbHauteurZoneNonSature.Focus();
                    return;
                }
                errorProvider1.Clear();

                if (cmbHauteurZoneSature.Text == string.Empty)
                {
                    errorProvider1.SetError(cmbHauteurZoneSature, "Selectionner la valeur de Hauteur Zone saturée");
                    cmbHauteurZoneSature.Focus();
                    return;
                }
                errorProvider1.Clear();


                //1.	EFFLUENT ENTRANT AU REACTEUR 
                //    1.1.Charge Hydraulique

                ConsJour = Convert.ToDouble(txtConsJour.Text);
                EH = Convert.ToDouble(txtNbreEH.Text);

                DebitJour = ConsJour * EH / 1000;
                lblDebitJour.Text = Convert.ToString((int)DebitJour) + " m3/j";

                //1.2.	Calcul Charges Polluantes
                DBO5 = Convert.ToDouble(cmbDBO5.Text);
                txtDBO5.Text = Convert.ToString((int)(DBO5 * EH)) + " g/j";
                dj = DBO5 * EH;

                //1.3.	Calcul Concentration Polluant
                CP = dj / DebitJour;
                txtCiDBO5.Text = (Math.Round(CP, 2)).ToString() + " mg/L";

                //2.	CALCUL DBO5 DE L’EFFLUENT SORTANT DU REACTEUR UASB
                n = 0.666666667;

                ChargeHydro = dj * (1 - n);

                ConcentrationHydro = ChargeHydro / DebitJour;

                lblChargeHydro.Text = (Math.Round(ChargeHydro, 2)).ToString() + " g/j DBO5";
                lblConcentrationHydro.Text = (Math.Round(ConcentrationHydro, 2)).ToString() + " mg/L";

                //3.	CALCUL SURFACE DU FILTRE HORIZONTAL 2eme ETAGE
                kA = Convert.ToInt32(cmbKA.Text);
                ConcentReacteur = Convert.ToInt32(txtConcentReacteur.Text);
                ConcentrationBruit = Convert.ToInt32(cmbConcentrationBruit.Text);

                a = ((DebitJour * 365) * p) / kA;
                b = ConcentrationHydro - ConcentrationBruit;
                c = ConcentReacteur - ConcentrationBruit;
                d = Math.Pow((b / c), 0.333333333);
                Surface_Filtre_Horizontal = a * (d - 1);

                if (Surface_Filtre_Horizontal <= 0)
                {
                    MessageBox.Show("La surface du filtre horizontal = " + Math.Round(Surface_Filtre_Horizontal, 2) + " m2. \n Vérifier Debit d'entrée et le Nbre EH", "Erreur");
                    return;
                }

                int Qan;
                Qan = Convert.ToInt32(DebitJour * 365);
                casierSerie = p.ToString();
                debiAnuel = Qan.ToString();

                //3.1.	Choix et dimensions de filtre horizontal

                S = Surface_Filtre_Horizontal / 2;
                lblSurface_Filtre_Horizontal.Text = (Math.Round(S, 2)).ToString() + " m2";

                //3.2.	Forme géométrique d’un casier
                //  	Forme d’un rectangle

                //3.3.	Calcul longueur = largeur  du filtre vertical 1er étage
                int LA, la; // Longueur e largeur Ameliorée

                l = Math.Sqrt(S / 3);
                L = l * 3;
                do
                {
                    if (L < (L + 1))
                    {
                        L = (int)L;
                    }

                    if (l < (l + 1))
                    {
                        l = (int)l + 1;
                    }

                    LA = (int)L; la = (int)l;

                    SurfAmel = LA * la;
                    SurfTot = SurfAmel * 2;
                    SurfEH = SurfTot / EH;
                } while (!((SurfEH >= 3) && (SurfEH <= 10)));



                lblLargeur.Text = la.ToString() + " m"; lblLongueur.Text = LA.ToString() + " m";

                //3.4.	Surface unitaire d’un casier améliorée

                lblSurfAmeliore.Text = SurfAmel.ToString() + " m2";

                //3.5.	Surface totale ( 2 casiers)

                lblSurfTotal.Text = ((int)SurfTot).ToString() + " m2";

                //3.6.	Surface par équivalent habitant

                lblSurfEH.Text = SurfEH.ToString() + " m2";


                //4.	CHARGE HYDRAULIQUE, SURFACIQUE ET TEMPS DE SEJOUR
                //      4.1.Taux de charge hydraulique surfacique (qhs= HLRs)

                TauxChargeHydraul = DebitJour / SurfTot;
                lblTauxChargeHydraul.Text = (Math.Round(TauxChargeHydraul, 2)).ToString() + " m3/m2/j";



                // VERIFICATION POLLUTION EN DBO5 DEGRADEE AU SORTIE DU FH

                // A complter selon la valeur de taux de charge organique




                // 6.VOLUME DE LA MASSE FILTRANTE

                // Calculs des hauteurs
                hL = Convert.ToDouble(cmbHauteurLibre.Text);
                hauteurLibre = Math.Sqrt(2) * hL * 2;


                hT = Convert.ToDouble(cmbHauteurZoneNonSature.Text);
                HauteurZoneNonSature = Math.Sqrt(2) * hT * 2;

                hD = Convert.ToDouble(cmbHauteurZoneSature.Text);
                HauteurZoneSature = Math.Sqrt(2) * hD * 2;


                // Calculs des largeurs
                largeurBaseZoneSaturee = LA;
                largeurDessusZoneSaturee = largeurBaseZoneSaturee + HauteurZoneSature;

                largeurBaseZoneNonSaturee = largeurDessusZoneSaturee;
                LargeurDessusZoneNonSaturee = largeurBaseZoneNonSaturee + HauteurZoneNonSature;

                largeurBaseZoneLibre = LargeurDessusZoneNonSaturee;
                largeurDessusZoneLibre = largeurBaseZoneLibre + hauteurLibre;

                //largeurDessusCoucheDrain = largeurDessusZoneLibre;
                //largeurBaseCoucheDrain = largeurDessusCoucheDrain - HauteurZoneSature;



                //MessageBox.Show("largeurBaseZoneSaturee = " + largeurBaseZoneSaturee + "\n" + "largeurDessusZoneSaturee = " + largeurDessusZoneSaturee + "\n" + "largeurBaseZoneNonSaturee = " + largeurBaseZoneNonSaturee + "\n" +
                //                "largeurBaseZoneLibre = " + largeurBaseZoneLibre + "\n" + "largeurDessusZoneLibre = " + largeurDessusZoneLibre +
                //                "largeurDessusCoucheDrain = " + largeurDessusCoucheDrain + "largeurBaseCoucheDrain = " + largeurBaseCoucheDrain + "\n");
                // Calculs des volumes


                volZoneNonSaturee = Math.Round((0.5 * (largeurBaseZoneNonSaturee + LargeurDessusZoneNonSaturee) * hT) * largeurBaseZoneNonSaturee, 2);
                volZoneSaturee = Math.Round((0.5 * (largeurBaseZoneSaturee + largeurDessusZoneSaturee) * hD) * largeurBaseZoneSaturee, 2);
                //volCoucheDrain = Math.Round((0.5 * (largeurDessusCoucheDrain + largeurBaseCoucheDrain) * hD) * largeurBaseCoucheDrain, 2);

                // Volume Zone Saturée et non saturée casier
                volumeTotal = volZoneNonSaturee + volZoneSaturee;

                // Volume total filtre (2 casiers)
                volumeTotal3 = volumeTotal * 2;

                lblVolZoneNonSaturee.Text = volZoneNonSaturee.ToString() + " m3";
                lblVolZoneSaturee.Text = volZoneSaturee.ToString() + " m3";

                lblVolumeCasierZoneSaEtNonSat.Text = volumeTotal.ToString() + " m3";
                lblVolumeTotalFiltreHoriz2Casier.Text = volumeTotal3.ToString() + " m3";



                // 5.	VERIFICATION APPROCHE P-K-C*

                SectTransversale = la * hD;
                ChargePolluanteSortieReacteur = ChargeHydro / 2;
                ChargePolluanteSectionTransversale = ChargePolluanteSortieReacteur / SectTransversale;

                lblSectionTransversal.Text = (Math.Round(SectTransversale, 2)).ToString() + " m2";
                lblChargePolSort.Text = (Math.Round(ChargePolluanteSortieReacteur, 2)).ToString() + " g/j";
                lblChargePolSectionTrans.Text = (Math.Round(ChargePolluanteSectionTransversale, 2)).ToString() + " g/m2/j";

                //lblConclusionColmatage.Visible = true;
                //if (ChargePolluanteSectionTransversale < 250)
                //{
                //    lblConclusionColmatage.Text = "[DBO5] dans la section transversal: "+ ChargePolluanteSectionTransversale + 
                //        ", valeur inférieur à 250. (Conclusion, pas de colmatage en vue à moyen terme)";
                //}
                //else
                //{
                //    lblConclusionColmatage.Text = "[DBO5] dans la section transversal: " + ChargePolluanteSectionTransversale +
                //                        ", valeur superieur à 250. (Conclusion, colmatage en vue à moyen terme)";
                //}

                double ChargePolluanteSectionTransversale1 = ChargePolluanteSectionTransversale;

                lblConclusionColmatage.Visible = true;
                if (ChargePolluanteSectionTransversale < 250)
                {
                    SectTransversale = la * hD;
                    ChargePolluanteSortieReacteur = ChargeHydro / 2;
                    ChargePolluanteSectionTransversale = ChargePolluanteSortieReacteur / SectTransversale;

                    lblConclusionColmatage.Text = "[DBO5] dans la section transversal: " + Math.Round(ChargePolluanteSectionTransversale, 2) +
                                        " g/m2/j, valeur < à 250 g/m2/j. Conclusion, pas de colmatage en vue à moyen terme.";
                }
                else
                {
                    SectTransversale = LA * hD;
                    ChargePolluanteSortieReacteur = ChargeHydro / 2;
                    ChargePolluanteSectionTransversale = ChargePolluanteSortieReacteur / SectTransversale;

                    //lblConclusionColmatage.Text = "[DBO5] dans la section transversal: " + ChargePolluanteSectionTransversale +
                    //                    ", valeur superieur à 250. (Conclusion, colmatage en vue à moyen terme)";
                    if (ChargePolluanteSectionTransversale > 250)
                    {
                        lblConclusionColmatage.Text = "Charge polluante [DBO5] dans la section transversalle = " + Math.Round(ChargePolluanteSectionTransversale1, 2) +
                     "g/m2/j, il y a risque de colmatage en moyen terme en vue avec Largeur de la section transversalle = " + la + " m. \nConsidérant la Longueur optimisée comme Largeur de la " +
                        " section transversalle, sa charge polluante[DBO5] = " + Math.Round(ChargePolluanteSectionTransversale, 2) + "g/m2/j > à 250 g/m2/j, " +
                        "il y a colmatage en moyen terme.";
                    }
                    else
                    {
                        lblConclusionColmatage.Text = "Charge polluante [DBO5] dans la section transversalle = " + Math.Round(ChargePolluanteSectionTransversale1, 2) +
                     "g/m2/j, il y a risque de colmatage en moyen terme en vue avec Largeur de la section transversalle = " + la + " m. \nConsidérant la Longueur optimisée comme Largeur de la " +
                        " section transversalle, sa charge polluante[DBO5] = " + Math.Round(ChargePolluanteSectionTransversale, 2) + "g/m2/j < à 250 g/m2/j, " +
                        "donc pas de colmatage en moyen terme.";

                    }
                    
                }

                lblSectionTransversal.Text = (Math.Round(SectTransversale, 2)).ToString() + " m2";
                lblChargePolSort.Text = (Math.Round(ChargePolluanteSortieReacteur, 2)).ToString() + " g/j";
                lblChargePolSectionTrans.Text = (Math.Round(ChargePolluanteSectionTransversale, 2)).ToString() + " g/m2/j";

                // VOLUME DU FILTRE
                double volTotSat2Casiers;

                VolSatParCasier = LA * la * hD;
                VolNonSAtParCasier = LA * la * hT;

                volTotSat2Casiers = VolSatParCasier * 2;

                VolTotSatNonSatParCasier = VolSatParCasier + VolNonSAtParCasier;
                VolTotFiltre = VolTotSatNonSatParCasier * 2;

                lblVolTotSat2Casiers.Text = (Math.Round(volTotSat2Casiers, 2)).ToString() + " m3"; ;
                lblVolZoneNonSat.Text = (Math.Round(VolNonSAtParCasier, 2)).ToString() + " m3"; ;
                lblVolZoneSat.Text = (Math.Round(VolSatParCasier, 2)).ToString() + " m3"; ;
                lblVolTotalSatNonSat.Text = (Math.Round(VolTotSatNonSatParCasier, 2)).ToString() + " m3"; ;
                lblVolTotFilte.Text = (Math.Round(VolTotFiltre, 2)).ToString() + " m3"; ;


                //      4.2.Temps de séjour effluent dans le filtre (Ꞇ)

                Porosite = Convert.ToDouble(txtPorosite.Text);
                TempsSejour = (volTotSat2Casiers * Porosite) / DebitJour;
                TauxChargeOrganiq = ChargeHydro / SurfTot;

                double ConcentrationDBO5 = 0;

                lblTempsSejour.Text = (Math.Round(TempsSejour, 2)).ToString() + " jours";
                lblTauxChargeOrganiq.Text = (Math.Round(TauxChargeOrganiq, 2)).ToString() + " g/m2/j";

                if (TauxChargeOrganiq == 0) ConcentrationDBO5 = 3;
                if (TauxChargeOrganiq == 0.1) ConcentrationDBO5 = 4;
                if (TauxChargeOrganiq == 0.2) ConcentrationDBO5 = 4.5;
                if (TauxChargeOrganiq == 0.3) ConcentrationDBO5 = 5;
                if (TauxChargeOrganiq == 0.4) ConcentrationDBO5 = 6;
                if (TauxChargeOrganiq == 0.5) ConcentrationDBO5 = 7;
                if (TauxChargeOrganiq == 0.6) ConcentrationDBO5 = 8;
                if (TauxChargeOrganiq == 0.7) ConcentrationDBO5 = 9;
                if (TauxChargeOrganiq == 0.8) ConcentrationDBO5 = 10;
                if (TauxChargeOrganiq == 0.9) ConcentrationDBO5 = 11;
                if (TauxChargeOrganiq == 1) ConcentrationDBO5 = 12;
                if (TauxChargeOrganiq == 1.1) ConcentrationDBO5 = 12;

                if (TauxChargeOrganiq >= 1.2 && TauxChargeOrganiq <= 1.5) ConcentrationDBO5 = 13;
                if (TauxChargeOrganiq == 1.6) ConcentrationDBO5 = 14;
                if (TauxChargeOrganiq == 1.7) ConcentrationDBO5 = 15;
                if (TauxChargeOrganiq == 1.8) ConcentrationDBO5 = 16;
                if (TauxChargeOrganiq == 1.9) ConcentrationDBO5 = 17;
                if (TauxChargeOrganiq == 2) ConcentrationDBO5 = 18;
                if (TauxChargeOrganiq >= 2.1 && TauxChargeOrganiq <= 2.2) ConcentrationDBO5 = 19;
                if (TauxChargeOrganiq >= 2.3 && TauxChargeOrganiq <= 2.5) ConcentrationDBO5 = 20;
                if (TauxChargeOrganiq >= 2.6 && TauxChargeOrganiq <= 2.9) ConcentrationDBO5 = 21;
                if (TauxChargeOrganiq == 3) ConcentrationDBO5 = 22;
                if (TauxChargeOrganiq >= 3.1 && TauxChargeOrganiq <= 3.5) ConcentrationDBO5 = 23;
                if (TauxChargeOrganiq >= 3.6 && TauxChargeOrganiq <= 4) ConcentrationDBO5 = 24;
                if (TauxChargeOrganiq >= 4.1 && TauxChargeOrganiq <= 4.5) ConcentrationDBO5 = 24.5;
                if (TauxChargeOrganiq >= 4.6 && TauxChargeOrganiq <= 5) ConcentrationDBO5 = 25;
                if (TauxChargeOrganiq >= 5.1 && TauxChargeOrganiq <= 6) ConcentrationDBO5 = 26;
                if (TauxChargeOrganiq >= 6.1 && TauxChargeOrganiq <= 7) ConcentrationDBO5 = 27;
                if (TauxChargeOrganiq >= 7.1 && TauxChargeOrganiq <= 7.5) ConcentrationDBO5 = 28;
                if (TauxChargeOrganiq >= 7.6 && TauxChargeOrganiq <= 8) ConcentrationDBO5 = 29;
                if (TauxChargeOrganiq >= 8.1 && TauxChargeOrganiq <= 9) ConcentrationDBO5 = 30;

                lblConcentraSortiDBO5FH.Text = (Math.Round(ConcentrationDBO5, 2)).ToString() + " mg/L";

                tauxpollution = "9";

                desactivarCampos();

                btnNew.Visible = false;
                this.btnCalculer.Visible = false;
                btnAnnuler.Visible = true;
                btnImprimer.Visible = true;
                btnSuivant2_Click(sender, e);

            }
            catch (Exception)
            {

                MessageBox.Show("Verifier les données d'entrée", "Erreur de données");
            }
        }

        private void btnImprimer_Click(object sender, EventArgs e)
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
            chargePolSurfMax = "250 g/m2/j";

            frmImpressionFHNonMesure f = new frmImpressionFHNonMesure(txtNbreEH.Text, txtConsJour.Text, cmbDBO5.Text, textBox4.Text, "", cmbKA.Text,
                lblConcentrationHydro.Text, txtConcentReacteur.Text, cmbConcentrationBruit.Text, casierSerie, debiAnuel, txtPorosite.Text, lblDebitJour.Text, lblSurfAmeliore.Text,
                lblChargeHydro.Text, textBox4.Text +" mg/L", tauxpollution +"  mg/m2/j", lblLongueur.Text, cmbHauteurZoneSature.Text + " m",lblChargeHydro.Text , chargePolSurfMax,
                cmbHauteurLibre.Text, cmbHauteurZoneNonSature.Text, cmbHauteurZoneSature.Text, lblDebitJour.Text, txtDBO5.Text, txtCiDBO5.Text, lblChargeHydro.Text, lblConcentrationHydro.Text,
                lblSurfTotal.Text, lblSurfAmeliore.Text, lblLongueur.Text, lblLargeur.Text, lblSurfEH.Text, lblTauxChargeHydraul.Text, lblTauxChargeOrganiq.Text,
                lblTempsSejour.Text, lblConcentraSortiDBO5FH.Text, lblTauxChargeOrganiq.Text, lblSectionTransversal.Text, lblChargePolSort.Text, lblChargePolSectionTrans.Text,
                lblConclusionColmatage.Text, lblVolZoneNonSaturee.Text, lblVolZoneSaturee.Text, lblVolumeCasierZoneSaEtNonSat.Text, lblVolumeTotalFiltreHoriz2Casier.Text);
            f.Show();

            btnNew.Visible = true;
            btnCalculer.Visible = false;
            btnAnnuler.Visible = true;
            btnImprimer.Visible = false;
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            panel6.Visible = false;
            panel7.Visible = false;
            panel8.Visible = false;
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

            btnNew.Visible = true;
            btnCalculer.Visible = false;
            btnAnnuler.Visible = true;
            btnImprimer.Visible = false;

            annuler();
        }
    }
}
