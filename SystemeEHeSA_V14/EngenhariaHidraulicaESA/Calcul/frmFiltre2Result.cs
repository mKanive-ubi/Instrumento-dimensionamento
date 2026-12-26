using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using EngenhariaHidraulicaESA.ImpressionCalcul;
namespace EngenhariaHidraulicaESA.Calcul
{
    public partial class frmFiltre2Result : Form
    {
        public frmFiltre2Result()
        {
            InitializeComponent();
        }
        string surf, surf1;
        private void frmFiltre2Result_Load(object sender, EventArgs e)
        {
            this.Size = new Size(1208, 700);
        }

        private void label26_Click(object sender, EventArgs e)
        {

        }

        private void label27_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            surf = (Program.surface1).ToString();

            if (Program.printResultE2 == true)
            {
                frmFiltre2 x = new frmFiltre2();

                frmImpressionFVNonMesure2 fr = new frmImpressionFVNonMesure2(Program.NbreEquivHabit1, Program.Consjournaliere1, surf, x.textBox3.Text, x.textBox4.Text, x.textBox5.Text, x.textBox6.Text, x.txtCPDCO.Text,
                                                                              x.txtCPDBO5.Text, x.txtCPMES.Text, x.txtCPNTK.Text, x.txtMiHLR.Text, x.txtDCO_ChargeMin.Text, x.txtDBO5_ChargeMin.Text,
                                                                              x.txtMES_ChargeMin.Text, x.txtNTK_ChargeMin.Text, Program.lameEauNonMesure, x.txtDebitSurfMinRequise.Text, x.txtTauxConv.Text,
                                                                              x.txtDCO_ChargeMinReq.Text, x.txtDBO5_ChargeMinReq.Text, x.txtMES_ChargeMinReq.Text, x.txtNTK_ChargeMinReq.Text,
                                                                              lblSurfCasAmel.Text, lblDebitJour.Text, x.txtDCO_TxCharPol.Text, x.txtDBO5_TxCharPol.Text, x.txtMES_TxCharPol.Text,
                                                                              x.txtNTK_TxCharPol.Text, Program.hauteurLibreNonMesure, Program.coucheFiltranteNonMesure,
                                                                              Program.coucheTransitionNonMesure, Program.coucheDrainageNonMesure,
                                                                              lblDebitJour.Text, txtDCO.Text, txtDBO5.Text, txtMES.Text, txtNTK.Text, txtCiDCO.Text, txtCiDBO5.Text,
                                                                              txtCiMES.Text, txtCiNTK.Text, txtSurfHLR.Text, txtSurfDCO.Text, txtSurfDBO5.Text, txtSurfMES.Text,
                                                                              txtSurfNTK.Text, txtParamLimitant.Text, txtSufRetenue.Text, lblLongueurAmelioree.Text,
                                                                              lblLongueurAmelioree.Text, lblSurfCasAmel.Text, lblSurfTotal.Text, lblSurfPourEH.Text, lblVolBache.Text,
                                                                              lblNbreBache.Text, lblDebitAlimCasierRetenu.Text, lblDebitSurfReel.Text, lblFreqAlimParCasier.Text,
                                                                              lblDureBache.Text, txtDCO_chargePolEfTraite.Text, txtDBO5_chargePolEfTraite.Text, txtMES_chargePolEfTraite.Text,
                                                                              txtNTK_chargePolEfTraite.Text, txtDCO_ConcEfTraite.Text, txtDBO5_ConcEfTraite.Text, txtMES_ConcEfTraite.Text,
                                                                              txtNTK_ConcEfTraite.Text, txtHLR_MiApliquee.Text, txtDCO_MiApliquee.Text, txtDBO5_MiApliquee.Text,
                                                                              txtMES_MiApliquee.Text, txtNTK_MiApliquee.Text, lblVolCoucheFiltrante.Text, lblVolCoucheTransition.Text,
                                                                              lblVolCoucheDrainage.Text, lblVolumeTotal.Text, lblVolumeTotal3.Text);

                fr.Show();

            }

            if (Program.printResultE2 == false)
            {
                surf1 = (Program.surface).ToString();

                frmFiltreMesureFV2 x = new frmFiltreMesureFV2();

                frmImpressionFVMesure2 fr = new frmImpressionFVMesure2(Program.NbreEquivHabit, Program.Consjournaliere, surf1, x.textBox3.Text, x.textBox4.Text, x.textBox5.Text, x.textBox6.Text,
                                                                        x.txtCPDCO.Text, x.txtCPDBO5.Text, x.txtCPMES.Text, x.txtCPNTK.Text, x.txtMiHLR.Text, x.txtDCO_ChargeMin.Text,
                                                                        x.txtDBO5_ChargeMin.Text, x.txtMES_ChargeMin.Text, x.txtNTK_ChargeMin.Text, Program.lameEauMesure, x.txtDebitSurfMinRequise.Text,
                                                                        x.txtTauxConv.Text, x.txtMiHLR.Text, x.txtDCO_ChargeMin.Text, x.txtDBO5_ChargeMin.Text, x.txtMES_ChargeMin.Text,
                                                                         x.txtNTK_ChargeMin.Text, lblSurfCasAmel.Text, x.txtConsJour.Text,

                                                                          txtDCO_chargePolEfTraite.Text, txtDBO5_chargePolEfTraite.Text, txtMES_chargePolEfTraite.Text,
                                                                         txtNTK_chargePolEfTraite.Text,

                                                                         Program.hauteurLibreMesure, Program.coucheFiltranteMesure, Program.coucheTransitionMesure, Program.coucheDrainageMesure,
                                                                         
                                                                         txtDCO.Text,txtDBO5.Text, txtMES.Text, txtNTK.Text, txtCiDCO.Text, txtCiDBO5.Text,
                                                                         txtCiMES.Text, txtCiNTK.Text, txtSurfHLR.Text, txtSurfDCO.Text, txtSurfDBO5.Text, txtSurfMES.Text,
                                                                         txtSurfNTK.Text, txtParamLimitant.Text, Program.surfretenue, lblLongueurAmelioree.Text,
                                                                         lblLongueurAmelioree.Text, lblSurfCasAmel.Text, lblSurfTotal.Text, lblSurfPourEH.Text, lblVolBache.Text,
                                                                         lblNbreBache.Text, lblDebitAlimCasierRetenu.Text, lblDebitSurfReel.Text, lblFreqAlimParCasier.Text,
                                                                         lblDureBache.Text, 
                                                                         
                                                                         txtDCO_chargePolEfTraite.Text, txtDBO5_chargePolEfTraite.Text, txtMES_chargePolEfTraite.Text,
                                                                         txtNTK_chargePolEfTraite.Text, txtDCO_ConcEfTraite.Text, txtDBO5_ConcEfTraite.Text, txtMES_ConcEfTraite.Text,
                                                                         txtNTK_ConcEfTraite.Text, txtHLR_MiApliquee.Text, txtDCO_MiApliquee.Text, txtDBO5_MiApliquee.Text,
                                                                         txtMES_MiApliquee.Text, txtNTK_MiApliquee.Text, lblVolCoucheFiltrante.Text, lblVolCoucheTransition.Text,
                                                                         lblVolCoucheDrainage.Text, lblVolumeTotal.Text, lblVolumeTotal3.Text);

            fr.Show();
                
            }
        }
    }
}
