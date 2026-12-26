using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace EngenhariaHidraulicaESA
{
    public partial class frmDevis1 : Form
    {
        List<clsDetailleActivite> misDetalles = new List<clsDetailleActivite>();
        clsActivite ultimeActivite = null;
        private decimal totalBrut = 0;
        private decimal totalNet = 0;

        //private string txt;

        //public string Txt
        //{
        //    get { return txt; }
        //    set { txt = value; }
        //}

        NumberFormatInfo dollar = new CultureInfo("en-US", false).NumberFormat;
        public frmDevis1()
        {
            InitializeComponent();
        }

        private void frmDevis1_Load(object sender, EventArgs e)
        {
            lblActivite.Text = "";
            dateTimePicker1.Value = DateTime.Now;
            txtActivite.Focus();
            checkBox1.Checked = false;
        }

        private void btnTrouverActivite_Click(object sender, EventArgs e)
        {
            RechercheActiviteDevis d = new RechercheActiviteDevis();
            d.ShowDialog();

            if (d.IdActivite == 0) return;

            txtActivite.Text = d.IdActivite.ToString();
            txtActivite_Validating(sender, new CancelEventArgs());
        }

        private void txtActivite_Validating(object sender, CancelEventArgs e)
        {
            if (txtActivite.Text == string.Empty)
            {
                errorProvider1.SetError(txtActivite, "Inser ID Activité");
                //e.Cancel = true;
                txtActivite.Focus();
                return;
            }
            errorProvider1.Clear();

            long activite;
            if (!long.TryParse(txtActivite.Text, out activite))
            {
                errorProvider1.SetError(txtActivite, "Inserer une valeur numérique entier");
                txtActivite.Focus();
                return;
            }
            errorProvider1.Clear();

            if (activite <= 0)
            {
                errorProvider1.SetError(txtActivite, "Deve digitar um valor númerico maior que zero (0)");
                txtActivite.Focus();
                return;
            }
            errorProvider1.Clear();

            clsActivite myActivite = clsActivite.GetActiviteByIDActivite((int)activite);


            if (myActivite == null)
            {
                errorProvider1.SetError(txtActivite, "Activite inexistante!!");
                txtActivite.Focus();
                lblActivite.Text = string.Empty;
                ultimeActivite = null;
                return;
            }
            else
            {
                lblActivite.Text = myActivite.Designation;
                ultimeActivite = myActivite;

            }
            txtPrix.Text = string.Format("{0:C2}", myActivite.Prix);
            //myActivite.Prix.ToString("N",new CultureInfo("is-IS"));
            //Convert.ToString(myActivite.Prix);
            //string.Format("{0:N2}", myActivite.Prix); 
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ultimeActivite == null)
            {
                errorProvider1.SetError(txtActivite, "Inserer une activité");
                txtActivite.Focus();
                return;
            }
            errorProvider1.Clear();
            if (txtQuantite.Text == string.Empty)
            {
                errorProvider1.SetError(txtQuantite, "Inserer la quantité");
                //e.Cancel = true;
                txtQuantite.Focus();
                return;
            }
            errorProvider1.Clear();

            float quantite;
            if (!float.TryParse(txtQuantite.Text, out quantite))
            {
                errorProvider1.SetError(txtQuantite, "La valeur doit être numérique");
                txtQuantite.Focus();
                return;
            }
            errorProvider1.Clear();

            if (quantite <= 0)
            {
                errorProvider1.SetError(txtQuantite, "La quantité doit être superieur que zero (0)");
                txtQuantite.Focus();
                return;
            }
            errorProvider1.Clear();


            clsDetailleActivite myDetaille = new clsDetailleActivite();

            myDetaille.Quantite = (decimal)quantite;
            myDetaille.Prix = ultimeActivite.Prix;
            myDetaille.Descrition = ultimeActivite.Designation;
            myDetaille.IDActiviteDevis = ultimeActivite.IdA;
            //myDetaille.IDDevis = ultimeActivite.d; ;

            misDetalles.Add(myDetaille);
            refreshGrid();
        }

        private void refreshGrid()
        {
            dgvDonnees.DataSource = null;
            dgvDonnees.DataSource = misDetalles;

            totalBrut = 0;
            totalNet = 0;

            foreach (clsDetailleActivite myDetaille in misDetalles)
            {
                totalBrut += myDetaille.ValeurBrut;
                totalNet += myDetaille.ValeurNet;
            }

            txtTotal.Text = String.Format("{0:C2}", totalBrut) + " " ;
            //totalBrut.ToString("N", new CultureInfo("is-IS"));
            //TotalNetoTextBox.Text = tring.Format("{0:N2}", totalNeto);+ lblMonnaieLocal.Text
            PersonaliseGrid();
        }

        private void PersonaliseGrid()
        {
            dgvDonnees.Columns["IDActiviteDevis"].HeaderText = "ID Activité";
            dgvDonnees.Columns["IDActiviteDevis"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvDonnees.Columns["IDActiviteDevis"].Width = 80;

            dgvDonnees.Columns["Descrition"].HeaderText = "Description";
            dgvDonnees.Columns["Descrition"].Width = 300;

            dgvDonnees.Columns["Prix"].HeaderText = "Prix";
            dgvDonnees.Columns["Prix"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvDonnees.Columns["Prix"].DefaultCellStyle.Format = "C2";
            dgvDonnees.Columns["Prix"].Width = 80;

            dgvDonnees.Columns["Quantite"].HeaderText = "Quantité";
            dgvDonnees.Columns["Quantite"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvDonnees.Columns["Quantite"].DefaultCellStyle.Format = "N2";

            dgvDonnees.Columns["ValeurBrut"].HeaderText = "Sous-Total";
            dgvDonnees.Columns["ValeurBrut"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvDonnees.Columns["ValeurBrut"].DefaultCellStyle.Format = "C2";

            dgvDonnees.Columns["ValeurNet"].HeaderText = "Sous-Total";
            dgvDonnees.Columns["ValeurNet"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvDonnees.Columns["ValeurNet"].DefaultCellStyle.Format = "C2";
            dgvDonnees.Columns["ValeurNet"].Visible = false;
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnsupprimerLigne_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            if (misDetalles.Count == 0) return;
            if (dgvDonnees.SelectedRows.Count == 0)
            {
                misDetalles.RemoveAt(misDetalles.Count - 1);
                refreshGrid();
            }
            else
            {
                int IDActivite = (int)dgvDonnees.SelectedRows[0].Cells[0].Value;
                for (int i = 0; i < misDetalles.Count; i++)
                {
                    if (misDetalles[i].IDActiviteDevis == IDActivite)
                    {
                        misDetalles.RemoveAt(i);
                        break;
                    }
                }
            }
            refreshGrid();
        }

        private void btnSupprimerToutesLignes_Click(object sender, EventArgs e)
        {
            if (misDetalles.Count == 0) return;
            DialogResult rep = MessageBox.Show("Voudriz-vous eliminer toutes les ligne du grille",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (rep == DialogResult.No)
            {
                return;
            }
            misDetalles.Clear();
            refreshGrid();
        }
        private void mandar()
        {
            //new frmFacruraDevis(txtTotalEuro.Text).ShowDialog();
        }
        private void btnGarder_Click(object sender, EventArgs e)
        {
            if (misDetalles.Count == 0)
            {
                errorProvider1.SetError(txtActivite, "Inserer une activité aumoins");
                txtActivite.Focus();
                return;
            }
            errorProvider1.Clear();

            DialogResult rep = MessageBox.Show("Voudriez-vous vraiment ce dévis?",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (rep == DialogResult.No)
            {
                return;
            }

            DateTime date = dateTimePicker1.Value;
            int IDDevis = BLLDevis.InsertDevis(date, totalBrut);

            foreach (clsDetailleActivite myDetaille in misDetalles)
            {
                BLLDevisDetaille.InsertDevisDetaille(IDDevis, myDetaille.IDActiviteDevis, myDetaille.Descrition,
                    myDetaille.Prix, (float)myDetaille.Quantite);
            }

            MessageBox.Show(String.Format("Dévis - {0} enregistré avac succès", IDDevis),
                "Confirmation", MessageBoxButtons.OK, MessageBoxIcon.Information);

            frmFacruraDevis f = new frmFacruraDevis(txtTotalEuro.Text);

            //cryRapportFactureDevis cr = new cryRapportFactureDevis();
            //TextObject txt = (TextObject)cr.ReportDefinition.Sections["Section4"].ReportObjects["kwanza1"];
            //txt.Text = txtTotalEuro.Text;
            //f.crystalReportViewer1.ReportSource = txt;

            f.IDDevis = IDDevis;
            mandar();
            f.Show();

            totalBrut = 0;
            //txtTotalEuro.Text = "0"; 
            label3.Visible = false;
            txtTaux.Visible = false;
            checkBox1.Visible = false;
            misDetalles.Clear();
            refreshGrid();
        }

        //Sum ({RapportFactureDevis.TOTAL})* 390 &" AOA"

        private void txtActivite_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                txtQuantite.Focus();
                txtQuantite.Clear();
            }
        }

        private void txtQuantite_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                btnAdd_Click(sender, e);
                txtActivite.Clear();
                //txtActivite.Focus();
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

            if (checkBox1.Checked == true)
            {
                txtTaux.ReadOnly = false;
                txtTaux.Text = "0";

                txtTaux.Focus();
            }

            if (checkBox1.Checked == false)
            {
                txtTaux.ReadOnly = true;
                txtTaux.Text = "Lancez taux d'échange... Tapez la touche ENTER";

            }
        }

        private void txtTaux_KeyPress(object sender, KeyPressEventArgs e)
        {
            double taux = 0;
            double total = 0;
            double T;

            if (e.KeyChar == 13)
            {
                if (txtTaux.Text == "") return;

                if (txtTotal.Text == "") return;

                taux = Convert.ToDouble(txtTaux.Text);
                total = Convert.ToDouble(totalBrut);
                T = (total / taux);
                if (cmbMonnaieInter.Text == "Dollar Américain")
                {
                    txtTotalEuro.Text = T.ToString("C2", CultureInfo.CreateSpecificCulture("en-US"));
                    string.Format("{0:C2}", T);
                    //T.ToString("#,#", CultureInfo.InvariantCulture) + " USD";


                }
                else if (cmbMonnaieInter.Text == "Euro Europe")
                {
                    txtTotalEuro.Text = T.ToString("C2", CultureInfo.CreateSpecificCulture("fr-FR"));
                    //string.Format("{0:C}", T); 
                    //T.ToString("#,#", CultureInfo.InvariantCulture)+" EUR";

                }

            }
        }

        private void cmbMonnaieLocal_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMonnaieLocal.Text == "Afghanistan - Afghani")
            {
                lblMonnaieLocal.Text = "AFN";
            }
            if (cmbMonnaieLocal.Text == "Albanie - Lek albanais")
            {
                lblMonnaieLocal.Text = "ZAR";
            }
            if (cmbMonnaieLocal.Text == "Algérie - Dinar algérien")
            {
                lblMonnaieLocal.Text = "DZD";
            }
            if (cmbMonnaieLocal.Text == "Allemagne - Euro")
            {
                lblMonnaieLocal.Text = "EUR";
            }
            if (cmbMonnaieLocal.Text == "Andorre - Euro")
            {
                lblMonnaieLocal.Text = "EUR";
            }

            if (cmbMonnaieLocal.Text == "Angola - Kwanza angolais")
            {
                lblMonnaieLocal.Text = "AOA";
            }

            if (cmbMonnaieLocal.Text == "Antigua-et-Barbuda - Dollar des Caraïbes orientales")
            {
                lblMonnaieLocal.Text = "XCD";
            }

            if (cmbMonnaieLocal.Text == "Arabie Saoudite - Riyal saoudien")
            {
                lblMonnaieLocal.Text = "SAR";
            }

            if (cmbMonnaieLocal.Text == "Argentine - Peso argentin")
            {
                lblMonnaieLocal.Text = "ARS";
            }

            if (cmbMonnaieLocal.Text == "Arménie - Dram")
            {
                lblMonnaieLocal.Text = "AMD";
            }

            if (cmbMonnaieLocal.Text == "Australie - Dollar australien")
            {
                lblMonnaieLocal.Text = "AUD";
            }

            if (cmbMonnaieLocal.Text == "Autriche - Euro")
            {
                lblMonnaieLocal.Text = "EUR";
            }

            if (cmbMonnaieLocal.Text == "AAzerbaïdjan - Manat azerbaïdjanais")
            {
                lblMonnaieLocal.Text = "AZN";
            }

            if (cmbMonnaieLocal.Text == "Bahamas	- Dollar bahaméen")
            {
                lblMonnaieLocal.Text = "BSD";
            }

            if (cmbMonnaieLocal.Text == "Bahreïn - Dinar bahreïni")
            {
                lblMonnaieLocal.Text = "BHD";
            }

            if (cmbMonnaieLocal.Text == "Bangladesh - Taka")
            {
                lblMonnaieLocal.Text = "BDT";
            }

            if (cmbMonnaieLocal.Text == "Barbade - Dollar barbadien")
            {
                lblMonnaieLocal.Text = "BBD";
            }

            if (cmbMonnaieLocal.Text == "Belgique - Euro")
            {
                lblMonnaieLocal.Text = "EUR";
            }

            if (cmbMonnaieLocal.Text == "Belize - Dollar bélizien")
            {
                lblMonnaieLocal.Text = "BZD";
            }

            if (cmbMonnaieLocal.Text == "Bénin - Franc CFA")
            {
                lblMonnaieLocal.Text = "XOF";
            }

            if (cmbMonnaieLocal.Text == "Biélorussie - Rouble biélorusse")
            {
                lblMonnaieLocal.Text = "BYN";
            }

            if (cmbMonnaieLocal.Text == "Bhoutan - Ngultrum")
            {
                lblMonnaieLocal.Text = "BTN";
            }

            if (cmbMonnaieLocal.Text == "Birmanie - Kyat")
            {
                lblMonnaieLocal.Text = "MMK";
            }

            if (cmbMonnaieLocal.Text == "Bolivie - Boliviano bolivien")
            {
                lblMonnaieLocal.Text = "BOB";
            }

            if (cmbMonnaieLocal.Text == "Bosnie-Herzégovine - Mark convertible")
            {
                lblMonnaieLocal.Text = "BAM";
            }

            if (cmbMonnaieLocal.Text == "Botswana - Pula botswanais")
            {
                lblMonnaieLocal.Text = "BWP";
            }

            if (cmbMonnaieLocal.Text == "Brésil - Réal brésilien")
            {
                lblMonnaieLocal.Text = "BRL";
            }

            if (cmbMonnaieLocal.Text == "Brunei - Dollar de Brunei")
            {
                lblMonnaieLocal.Text = "BND";
            }

            if (cmbMonnaieLocal.Text == "Bulgarie - Lev bulgare")
            {
                lblMonnaieLocal.Text = "BGN";
            }

            if (cmbMonnaieLocal.Text == "Burkina Faso - Franc CFA")
            {
                lblMonnaieLocal.Text = "XOF";
            }

            if (cmbMonnaieLocal.Text == "Burundi - Franc burundais")
            {
                lblMonnaieLocal.Text = "BIF";
            }

            if (cmbMonnaieLocal.Text == "Cambodge - Riel")
            {
                lblMonnaieLocal.Text = "KHR";
            }

            if (cmbMonnaieLocal.Text == "Cameroun - Franc CFA")
            {
                lblMonnaieLocal.Text = "XAF";
            }

            if (cmbMonnaieLocal.Text == "Canada - Dollar canadien")
            {
                lblMonnaieLocal.Text = "CAD";
            }

            if (cmbMonnaieLocal.Text == "Cap-Vert - Escudo cap-verdien")
            {
                lblMonnaieLocal.Text = "CVE";
            }

            if (cmbMonnaieLocal.Text == "Chili - Peso chilien")
            {
                lblMonnaieLocal.Text = "CLP";
            }

            if (cmbMonnaieLocal.Text == "Chine - Yuan")
            {
                lblMonnaieLocal.Text = "CNY";
            }

            if (cmbMonnaieLocal.Text == "Chypre - Euro")
            {
                lblMonnaieLocal.Text = "EUR";
            }

            if (cmbMonnaieLocal.Text == "AColombie - Peso colombien")
            {
                lblMonnaieLocal.Text = "COP";
            }

            if (cmbMonnaieLocal.Text == "Comores - Franc comorien")
            {
                lblMonnaieLocal.Text = "KMF";
            }

            if (cmbMonnaieLocal.Text == "Congo - Franc CFA")
            {
                lblMonnaieLocal.Text = "XAF";
            }

            if (cmbMonnaieLocal.Text == "Corée du Nord - Won nord-coréen")
            {
                lblMonnaieLocal.Text = "KPW";
            }

            if (cmbMonnaieLocal.Text == "Corée du Sud - Won sud-coréen")
            {
                lblMonnaieLocal.Text = "KRW";
            }

            if (cmbMonnaieLocal.Text == "Costa Rica - Colon costaricien")
            {
                lblMonnaieLocal.Text = "CRC";
            }

            if (cmbMonnaieLocal.Text == "Côte d'Ivoire - Franc CFA")
            {
                lblMonnaieLocal.Text = "XOF";
            }

            if (cmbMonnaieLocal.Text == "Croatie - Kuna")
            {
                lblMonnaieLocal.Text = "HRK";
            }

            if (cmbMonnaieLocal.Text == "Cuba - Peso cubain")
            {
                lblMonnaieLocal.Text = "CUP";
            }

            if (cmbMonnaieLocal.Text == "Danemark - Couronne danoise")
            {
                lblMonnaieLocal.Text = "DKK";
            }

            if (cmbMonnaieLocal.Text == "Djibouti - Franc de Djibouti")
            {
                lblMonnaieLocal.Text = "DJF";
            }

            if (cmbMonnaieLocal.Text == "Dominique - Dollar des Caraïbes orientales")
            {
                lblMonnaieLocal.Text = "XCD";
            }

            if (cmbMonnaieLocal.Text == "Egypte - Livre égyptienne")
            {
                lblMonnaieLocal.Text = "EGP";
            }

            if (cmbMonnaieLocal.Text == "Emirats Arabes Unis - Dirham des émirats arabes unis")
            {
                lblMonnaieLocal.Text = "AED";
            }

            if (cmbMonnaieLocal.Text == "Equateur - Dollar américain")
            {
                lblMonnaieLocal.Text = "USD";
            }

            if (cmbMonnaieLocal.Text == "Erythrée - Nakfa érythréen")
            {
                lblMonnaieLocal.Text = "ERN";
            }

            if (cmbMonnaieLocal.Text == "Espagne - Euro")
            {
                lblMonnaieLocal.Text = "EUR";
            }

            if (cmbMonnaieLocal.Text == "Estonie - Euro")
            {
                lblMonnaieLocal.Text = "EUR";
            }

            if (cmbMonnaieLocal.Text == "Etats-Unis - Dollar américain")
            {
                lblMonnaieLocal.Text = "USD";
            }

            if (cmbMonnaieLocal.Text == "Ethiopie - Birr éthiopien")
            {
                lblMonnaieLocal.Text = "ETB";
            }

            if (cmbMonnaieLocal.Text == "Fidji - Dollar de Fidji")
            {
                lblMonnaieLocal.Text = "FJD";
            }

            if (cmbMonnaieLocal.Text == "Finlande - Euro")
            {
                lblMonnaieLocal.Text = "EUR";
            }

            if (cmbMonnaieLocal.Text == "France - Euro")
            {
                lblMonnaieLocal.Text = "EUR";
            }

            if (cmbMonnaieLocal.Text == "Gabon - Franc CFA")
            {
                lblMonnaieLocal.Text = "XAF";
            }

            if (cmbMonnaieLocal.Text == "Gambie - Dalasi gambien")
            {
                lblMonnaieLocal.Text = "GMD";
            }

            if (cmbMonnaieLocal.Text == "Géorgie - Lari")
            {
                lblMonnaieLocal.Text = "GEL";
            }

            if (cmbMonnaieLocal.Text == "Ghana - Cedi")
            {
                lblMonnaieLocal.Text = "GHS";
            }

            if (cmbMonnaieLocal.Text == "Grèce - Euro")
            {
                lblMonnaieLocal.Text = "EUR";
            }

            if (cmbMonnaieLocal.Text == "Grenade - Dollar des Caraïbes orientales")
            {
                lblMonnaieLocal.Text = "XCD";
            }

            if (cmbMonnaieLocal.Text == "Guatemala - Quetzal guatémaltèque")
            {
                lblMonnaieLocal.Text = "GTQ";
            }

            if (cmbMonnaieLocal.Text == "Guinée - Franc guinéen")
            {
                lblMonnaieLocal.Text = "GNF";
            }

            if (cmbMonnaieLocal.Text == "Guinée équatoriale - Franc CFA")
            {
                lblMonnaieLocal.Text = "XAF";
            }

            if (cmbMonnaieLocal.Text == "Guinée-Bissau - Franc CFA")
            {
                lblMonnaieLocal.Text = "XOF";
            }

            if (cmbMonnaieLocal.Text == "Guyana - Dollar guyanien")
            {
                lblMonnaieLocal.Text = "GYD";
            }

            if (cmbMonnaieLocal.Text == "Haïti - Gourde haïtienne")
            {
                lblMonnaieLocal.Text = "HTG";
            }

            if (cmbMonnaieLocal.Text == "Honduras - Lempira hondurien")
            {
                lblMonnaieLocal.Text = "HNL";
            }

            if (cmbMonnaieLocal.Text == "Hongrie - Forint hongrois")
            {
                lblMonnaieLocal.Text = "HUF";
            }

            if (cmbMonnaieLocal.Text == "Île Maurice - Roupie mauricienne")
            {
                lblMonnaieLocal.Text = "MUR";
            }

            if (cmbMonnaieLocal.Text == "Inde - Roupie indienne")
            {
                lblMonnaieLocal.Text = "INR";
            }

            if (cmbMonnaieLocal.Text == "Indonésie - Roupie indonésienne")
            {
                lblMonnaieLocal.Text = "IDR";
            }

            if (cmbMonnaieLocal.Text == "Irak - Dinar irakien")
            {
                lblMonnaieLocal.Text = "IQD";
            }

            if (cmbMonnaieLocal.Text == "Iran - Rial iranien")
            {
                lblMonnaieLocal.Text = "IRR";
            }

            if (cmbMonnaieLocal.Text == "Irlande - Euro")
            {
                lblMonnaieLocal.Text = "EUR";
            }

            if (cmbMonnaieLocal.Text == "Islande - Couronne islandaise")
            {
                lblMonnaieLocal.Text = "ISK";
            }

            if (cmbMonnaieLocal.Text == "Israël - Shekel")
            {
                lblMonnaieLocal.Text = "ILS";
            }

            if (cmbMonnaieLocal.Text == "Italie - Euro")
            {
                lblMonnaieLocal.Text = "EUR";
            }

            if (cmbMonnaieLocal.Text == "Jamaïque - Dollar jamaïcain")
            {
                lblMonnaieLocal.Text = "JMD";
            }

            if (cmbMonnaieLocal.Text == "Japon - Yen")
            {
                lblMonnaieLocal.Text = "JPY";
            }

            if (cmbMonnaieLocal.Text == "Jordanie - Dinar jordanien")
            {
                lblMonnaieLocal.Text = "JOD";
            }

            if (cmbMonnaieLocal.Text == "Kazakhstan - Tenge")
            {
                lblMonnaieLocal.Text = "KZT";
            }

            if (cmbMonnaieLocal.Text == "Kenya - Shilling kényan")
            {
                lblMonnaieLocal.Text = "KES";
            }

            if (cmbMonnaieLocal.Text == "Kirghizistan - Som")
            {
                lblMonnaieLocal.Text = "KGS";
            }

            if (cmbMonnaieLocal.Text == "Kiribati - Dollar australien")
            {
                lblMonnaieLocal.Text = "AUD";
            }

            if (cmbMonnaieLocal.Text == "Kosovo - Euro (de facto)")
            {
                lblMonnaieLocal.Text = "EUR";
            }

            if (cmbMonnaieLocal.Text == "Koweït - Dinar koweïtien")
            {
                lblMonnaieLocal.Text = "KWD";
            }

            if (cmbMonnaieLocal.Text == "Laos - Kip")
            {
                lblMonnaieLocal.Text = "LAK";
            }

            if (cmbMonnaieLocal.Text == "Lesotho - Loti lesothan")
            {
                lblMonnaieLocal.Text = "LSL";
            }

            if (cmbMonnaieLocal.Text == "Lettonie - Euro")
            {
                lblMonnaieLocal.Text = "EUR";
            }

            if (cmbMonnaieLocal.Text == "Liban - Livre libanaise")
            {
                lblMonnaieLocal.Text = "LBP";
            }

            if (cmbMonnaieLocal.Text == "Liberia - Dollar libérien")
            {
                lblMonnaieLocal.Text = "LRD";
            }

            if (cmbMonnaieLocal.Text == "Libye - Dinar libyen")
            {
                lblMonnaieLocal.Text = "LYD";
            }

            if (cmbMonnaieLocal.Text == "Liechtenstein - Franc suisse")
            {
                lblMonnaieLocal.Text = "CHF";
            }

            if (cmbMonnaieLocal.Text == "Lituanie - Euro")
            {
                lblMonnaieLocal.Text = "EUR";
            }

            if (cmbMonnaieLocal.Text == "Luxembourg - Euro")
            {
                lblMonnaieLocal.Text = "EUR";
            }

            if (cmbMonnaieLocal.Text == "Macédoine - Denar")
            {
                lblMonnaieLocal.Text = "MKD";
            }

            if (cmbMonnaieLocal.Text == "Madagascar - Ariary malgache")
            {
                lblMonnaieLocal.Text = "MGA";
            }

            if (cmbMonnaieLocal.Text == "Malaisie - Ringgit")
            {
                lblMonnaieLocal.Text = "MYR";
            }

            if (cmbMonnaieLocal.Text == "Malawi - Kwacha malawien")
            {
                lblMonnaieLocal.Text = "MWK";
            }

            if (cmbMonnaieLocal.Text == "Maldives - Rufiyaa")
            {
                lblMonnaieLocal.Text = "MVR";
            }

            if (cmbMonnaieLocal.Text == "Andorre - Euro")
            {
                lblMonnaieLocal.Text = "EUR";
            }

            if (cmbMonnaieLocal.Text == "Mali - Franc CFA")
            {
                lblMonnaieLocal.Text = "XOF";
            }

            if (cmbMonnaieLocal.Text == "Malte - Euro")
            {
                lblMonnaieLocal.Text = "EUR";
            }

            if (cmbMonnaieLocal.Text == "Maroc - Dirham marocain")
            {
                lblMonnaieLocal.Text = "MAD";
            }

            if (cmbMonnaieLocal.Text == "Marshall - Dollar américain")
            {
                lblMonnaieLocal.Text = "USD";
            }

            if (cmbMonnaieLocal.Text == "Mauritanie - Ouguiya mauritanien")
            {
                lblMonnaieLocal.Text = "MRO";
            }

            if (cmbMonnaieLocal.Text == "Mexique - Peso mexicain")
            {
                lblMonnaieLocal.Text = "MXN";
            }

            if (cmbMonnaieLocal.Text == "Micronésie - Dollar américain")
            {
                lblMonnaieLocal.Text = "USD";
            }

            if (cmbMonnaieLocal.Text == "Moldavie - Leu moldave")
            {
                lblMonnaieLocal.Text = "MDL";
            }

            if (cmbMonnaieLocal.Text == "Monaco - Euro")
            {
                lblMonnaieLocal.Text = "EUR";
            }

            if (cmbMonnaieLocal.Text == "Mongolie - Tugrik")
            {
                lblMonnaieLocal.Text = "MNT";
            }

            if (cmbMonnaieLocal.Text == "Monténégro - Euro (de facto)")
            {
                lblMonnaieLocal.Text = "EUR";
            }

            if (cmbMonnaieLocal.Text == "Mozambique - Metical mozambicain")
            {
                lblMonnaieLocal.Text = "MZN";
            }

            if (cmbMonnaieLocal.Text == "Namibie - Dollar namibien")
            {
                lblMonnaieLocal.Text = "NAD";
            }

            if (cmbMonnaieLocal.Text == "Népal - Roupie népalaise")
            {
                lblMonnaieLocal.Text = "NPR";
            }

            if (cmbMonnaieLocal.Text == "Nicaragua - Córdoba nicaraguayen")
            {
                lblMonnaieLocal.Text = "NIO";
            }

            if (cmbMonnaieLocal.Text == "Niger - Franc CFA")
            {
                lblMonnaieLocal.Text = "XOF";
            }

            if (cmbMonnaieLocal.Text == "Nigeria - Naira nigérian")
            {
                lblMonnaieLocal.Text = "NGN";
            }

            if (cmbMonnaieLocal.Text == "Norvège - Couronne norvégienne")
            {
                lblMonnaieLocal.Text = "NOK";
            }

            if (cmbMonnaieLocal.Text == "Nouvelle-Zélande - Dollar néo-zélandais")
            {
                lblMonnaieLocal.Text = "NZD";
            }

            if (cmbMonnaieLocal.Text == "Ouganda - Shilling ougandais")
            {
                lblMonnaieLocal.Text = "UGX";
            }

            if (cmbMonnaieLocal.Text == "Pakistan - Roupie pakistanaise")
            {
                lblMonnaieLocal.Text = "PKR";
            }

            if (cmbMonnaieLocal.Text == "Palestine - Shekel israélien")
            {
                lblMonnaieLocal.Text = "ILS";
            }

            if (cmbMonnaieLocal.Text == "Panama - Balboa panaméen")
            {
                lblMonnaieLocal.Text = "PAB";
            }

            if (cmbMonnaieLocal.Text == "Papouasie-Nouvelle-Guinée - Kina")
            {
                lblMonnaieLocal.Text = "PGK";
            }

            if (cmbMonnaieLocal.Text == "Paraguay - Guaraní paraguayen")
            {
                lblMonnaieLocal.Text = "PYG";
            }

            if (cmbMonnaieLocal.Text == "Pays-Bas - Euro")
            {
                lblMonnaieLocal.Text = "EUR";
            }

            if (cmbMonnaieLocal.Text == "Pérou - Nuevo sol péruvien")
            {
                lblMonnaieLocal.Text = "PEN";
            }

            if (cmbMonnaieLocal.Text == "Philippines - Peso philippin")
            {
                lblMonnaieLocal.Text = "PHP";
            }

            if (cmbMonnaieLocal.Text == "Pologne - Zloty polonais")
            {
                lblMonnaieLocal.Text = "PLN";
            }

            if (cmbMonnaieLocal.Text == "Portugal - Euro")
            {
                lblMonnaieLocal.Text = "EUR";
            }

            if (cmbMonnaieLocal.Text == "Qatar - Riyal qatari")
            {
                lblMonnaieLocal.Text = "QAR";
            }

            if (cmbMonnaieLocal.Text == "République Centrafricaine - Franc CFA")
            {
                lblMonnaieLocal.Text = "XAF";
            }

            if (cmbMonnaieLocal.Text == "République Démocratique du Congo - Franc congolais")
            {
                lblMonnaieLocal.Text = "CDF";
            }

            if (cmbMonnaieLocal.Text == "République Dominicaine - Peso dominicain")
            {
                lblMonnaieLocal.Text = "DOP";
            }

            if (cmbMonnaieLocal.Text == "République Tchèque - Couronne tchèque")
            {
                lblMonnaieLocal.Text = "CZK";
            }

            if (cmbMonnaieLocal.Text == "Roumanie - Leu roumain")
            {
                lblMonnaieLocal.Text = "RON";
            }

            if (cmbMonnaieLocal.Text == "Royaume-Uni - Livre sterling")
            {
                lblMonnaieLocal.Text = "GBP";
            }

            if (cmbMonnaieLocal.Text == "Russie - Rouble russe")
            {
                lblMonnaieLocal.Text = "RUB";
            }

            if (cmbMonnaieLocal.Text == "Rwanda - Franc rwandais")
            {
                lblMonnaieLocal.Text = "RWF";
            }

            if (cmbMonnaieLocal.Text == "Saint-Marin - Euro")
            {
                lblMonnaieLocal.Text = "EUR";
            }

            if (cmbMonnaieLocal.Text == "Saint-Vincent-et-les-Grenadines - Dollar des Caraïbes orientales")
            {
                lblMonnaieLocal.Text = "XCD";
            }

            if (cmbMonnaieLocal.Text == "Salomon - Dollar des îles Salomon")
            {
                lblMonnaieLocal.Text = "SBD";
            }

            if (cmbMonnaieLocal.Text == "Salvador - Dollar américain")
            {
                lblMonnaieLocal.Text = "USD";
            }

            if (cmbMonnaieLocal.Text == "São Tomé et Príncipe - Dobra santoméen")
            {
                lblMonnaieLocal.Text = "STD";
            }

            if (cmbMonnaieLocal.Text == "Sénégal - Franc CFA")
            {
                lblMonnaieLocal.Text = "XOF";
            }

            if (cmbMonnaieLocal.Text == "Serbie - Dinar serbe")
            {
                lblMonnaieLocal.Text = "RSD";
            }

            if (cmbMonnaieLocal.Text == "Seychelles - Roupie seychelloise")
            {
                lblMonnaieLocal.Text = "SCR";
            }

            if (cmbMonnaieLocal.Text == "Andorre - Euro")
            {
                lblMonnaieLocal.Text = "EUR";
            }

            if (cmbMonnaieLocal.Text == "Sierra Leone - Leone sierra-léonais")
            {
                lblMonnaieLocal.Text = "SLL";
            }

            if (cmbMonnaieLocal.Text == "Singapour - Dollar de Singapour")
            {
                lblMonnaieLocal.Text = "SGD";
            }

            if (cmbMonnaieLocal.Text == "Slovaquie - Euro")
            {
                lblMonnaieLocal.Text = "EUR";
            }

            if (cmbMonnaieLocal.Text == "Slovénie - Euro")
            {
                lblMonnaieLocal.Text = "EUR";
            }

            if (cmbMonnaieLocal.Text == "Somalie - Shilling somalien")
            {
                lblMonnaieLocal.Text = "SOS";
            }

            if (cmbMonnaieLocal.Text == "Soudan - Livre soudanaise")
            {
                lblMonnaieLocal.Text = "SDG";
            }

            if (cmbMonnaieLocal.Text == "Soudan du Sud - Livre sud-soudanaise")
            {
                lblMonnaieLocal.Text = "SSP";
            }

            if (cmbMonnaieLocal.Text == "Sri Lanka - Roupie srilankaise")
            {
                lblMonnaieLocal.Text = "LKR";
            }

            if (cmbMonnaieLocal.Text == "Suède - Couronne suédoise")
            {
                lblMonnaieLocal.Text = "SEK";
            }

            if (cmbMonnaieLocal.Text == "Suisse - Franc suisse")
            {
                lblMonnaieLocal.Text = "CHF";
            }

            if (cmbMonnaieLocal.Text == "Swaziland - Lilangeni swazilandais")
            {
                lblMonnaieLocal.Text = "SZL";
            }

            if (cmbMonnaieLocal.Text == "Syrie - Livre syrienne")
            {
                lblMonnaieLocal.Text = "SYP";
            }

            if (cmbMonnaieLocal.Text == "Taïwan - Nouveau dollar de Taïwan")
            {
                lblMonnaieLocal.Text = "TWD";
            }

            if (cmbMonnaieLocal.Text == "Tanzanie - Shilling tanzanien")
            {
                lblMonnaieLocal.Text = "TZS";
            }

            if (cmbMonnaieLocal.Text == "Tchad - Franc CFA")
            {
                lblMonnaieLocal.Text = "XAF";
            }

            if (cmbMonnaieLocal.Text == "Thaïlande - Baht ")
            {
                lblMonnaieLocal.Text = "THB";
            }

            if (cmbMonnaieLocal.Text == "Timor-Oriental - Dollar américain")
            {
                lblMonnaieLocal.Text = "USD";
            }

            if (cmbMonnaieLocal.Text == "Togo - Franc CFA")
            {
                lblMonnaieLocal.Text = "XOF";
            }

            if (cmbMonnaieLocal.Text == "Tonga - Pa'anga")
            {
                lblMonnaieLocal.Text = "TOP";
            }

            if (cmbMonnaieLocal.Text == "Trinité-et-Tobago - Dollar trinidadien")
            {
                lblMonnaieLocal.Text = "TTD";
            }

            if (cmbMonnaieLocal.Text == "Tunisie - Dinar tunisien")
            {
                lblMonnaieLocal.Text = "TND";
            }

            if (cmbMonnaieLocal.Text == "Turkménistan - Manat turkmène")
            {
                lblMonnaieLocal.Text = "TMT";
            }

            if (cmbMonnaieLocal.Text == "Turquie - Livre turque")
            {
                lblMonnaieLocal.Text = "TRY";
            }

            if (cmbMonnaieLocal.Text == "Ukraine - Hryvnia")
            {
                lblMonnaieLocal.Text = "UAH";
            }

            if (cmbMonnaieLocal.Text == "Uruguay - Peso uruguayen")
            {
                lblMonnaieLocal.Text = "UYU";
            }

            if (cmbMonnaieLocal.Text == "Vanuatu - Vatu")
            {
                lblMonnaieLocal.Text = "VUV";
            }

            if (cmbMonnaieLocal.Text == "Vatican - Euro")
            {
                lblMonnaieLocal.Text = "EUR";
            }

            if (cmbMonnaieLocal.Text == "Venezuela - Bolívar vénézuélien")
            {
                lblMonnaieLocal.Text = "VEF";
            }

            if (cmbMonnaieLocal.Text == "Viêt Nam - Dong")
            {
                lblMonnaieLocal.Text = "VDN";
            }

            if (cmbMonnaieLocal.Text == "Yémen - Rial yéménite")
            {
                lblMonnaieLocal.Text = "YER";
            }

            if (cmbMonnaieLocal.Text == "Zambie - Kwacha zambien")
            {
                lblMonnaieLocal.Text = "ZMW";
            }

            if (cmbMonnaieLocal.Text == "Zimbabwe - Dollar américain")
            {
                lblMonnaieLocal.Text = "USD";
            }



            if (cmbMonnaieLocal.Text == "Autre")
            {
                lblMonnaieLocal.Text = "";
            }
        }

        private void cmbMonnaieInter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMonnaieInter.Text == "Dollar Américain")
            {
                lblMonnaieInter.Text = "$ - USD";
                txtTaux.Visible = true;
                txtTaux.Text = "0";
                checkBox1.Visible = true;
                label3.Visible = true;
            }

            else if (cmbMonnaieInter.Text == "Euro Europe")
            {
                lblMonnaieInter.Text = "€ - Euro";
                txtTaux.Visible = true;
                txtTaux.Text = "0";
                checkBox1.Visible = true;
                label3.Visible = true;
            }
            else
            {
                txtTaux.Visible = false;
                txtTaux.Text = "";
                checkBox1.Visible = false;
                label3.Visible = false;
            }
        }
    }
}