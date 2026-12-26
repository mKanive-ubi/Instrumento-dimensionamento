using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace EngenhariaHidraulicaESA.ImpressionCalcul
{
    public partial class frmImpressionFVMesure2 : Form
    {
        public frmImpressionFVMesure2(string pE_NbrePop, string pE_DebitJour, string pE_SurfCasE1, string pE_MiMoyDCO, string pE_MiMoyDBO5, string pE_MiMoyMES, 
            string pE_MiMoyNTK, string pE_MiFV1DCO, string pE_MiFV1DBO5, string pE_MiFV1MES, string pE_MiFV1NTK, string pE_MirFV2HLR, string pE_MirFV2DBO5, string pE_MirFV2DCO, 
            string pE_MirFV2MES,string pE_MirFV2NTK, string pE_CarBacLeau, string pE_CarBacChHydrauMinReq, string pE_CarBacTxConv, string pE_MirFVHLR, string pE_MirFVDCO, 
            string pE_MirFVDBO5,string pE_MirFVMES,string pE_MirFVNTK, string pE_SurfRee, string pE_DebitJour_, string pE_MiFVDCO, string pE_MiFVDBO5, string pE_MiFVMES, 
            string pE_MiFVNTK, string pE_HautLibr,string pE_HautCouchFil,string pE_HautCouchTr, string pE_HautCouchDr, string pS_MiDCO, string pS_MiDBO5, string pS_MiMES, 
            string pS_MiNTK, string pS_CiDCO, string pS_CiDBO5, string pS_CiMES,string pS_CiNTK, string pS_SHLR, string pS_SDBO5, string pS_SDCO, string pS_SMES, string pS_SNTK, 
            string pS_FactLim, string pS_SurfUnitRet, string pS_Longeur,string pS_Largeur,string pS_SurfUnitAmel, string pS_SurfTotAmel, string pS_SurfEqHab, string pS_VolBach, 
            string pS_NbreBachJour, string pS_DebitAlCas, string pS_DebitSurfRee,string pS_FreqBach,string pS_DureeAlim, string pS_MiFVDCO, string pS_MiFVDBO5, 
            string pS_MiFVMES, string pS_MiFVNTK, string pS_CiFV2DCO, string pS_CiFV2DBO5, string pS_CiFV2MES,string pS_CiFV2NTK, string pS_HLR, string pS_MirDCO, 
            string pS_MirDBO5, string pS_MirMES, string pS_MirNTK, string pS_VolCouchFil,string pS_VolCouchTr, string pS_VolCouchDr, string pS_VolCasSansRev, 
            string pS_VolTotFilEtag
            )
        {
            InitializeComponent();
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.ReportEmbeddedResource =
                "EngenhariaHidraulicaESA.ImpressionCalcul.ImpressionFVMesure2_actuel.rdlc";

            Microsoft.Reporting.WinForms.ReportParameter[] p = new
                    Microsoft.Reporting.WinForms.ReportParameter[78];

            p[0] = new Microsoft.Reporting.WinForms.ReportParameter("pE_NbrePop", pE_NbrePop);
            p[1] = new Microsoft.Reporting.WinForms.ReportParameter("pE_DebitJour", pE_DebitJour);
            p[2] = new Microsoft.Reporting.WinForms.ReportParameter("pE_SurfCasE1", pE_SurfCasE1);
            p[3] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiMoyDCO", pE_MiMoyDCO);
            p[4] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiMoyDBO5", pE_MiMoyDBO5);
            p[5] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiMoyMES", pE_MiMoyMES);
            p[6] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiMoyNTK", pE_MiMoyNTK);
            p[7] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiFV1DCO", pE_MiFV1DCO);
            p[8] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiFV1DBO5", pE_MiFV1DBO5);
            p[9] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiFV1MES", pE_MiFV1MES);
            p[10] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiFV1NTK", pE_MiFV1NTK);
            p[11] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MirFV2HLR", pE_MirFV2HLR);
            p[12] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MirFV2DBO5", pE_MirFV2DBO5);
            p[13] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MirFV2DCO", pE_MirFV2DCO);
            p[14] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MirFV2MES", pE_MirFV2MES);
            p[15] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MirFV2NTK", pE_MirFV2NTK);
            p[16] = new Microsoft.Reporting.WinForms.ReportParameter("pE_CarBacLeau", pE_CarBacLeau);
            p[17] = new Microsoft.Reporting.WinForms.ReportParameter("pE_CarBacChHydrauMinReq", pE_CarBacChHydrauMinReq);
            p[18] = new Microsoft.Reporting.WinForms.ReportParameter("pE_CarBacTxConv", pE_CarBacTxConv);
            p[19] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MirFVHLR", pE_MirFVHLR);
            p[20] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MirFVDCO", pE_MirFVDCO);
            p[21] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MirFVDBO5", pE_MirFVDBO5);
            p[22] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MirFVMES", pE_MirFVMES);
            p[23] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MirFVNTK", pE_MirFVNTK);
            p[24] = new Microsoft.Reporting.WinForms.ReportParameter("pE_SurfRee", pE_SurfRee);
            p[25] = new Microsoft.Reporting.WinForms.ReportParameter("pE_DebitJour_", pE_DebitJour_);
            p[26] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiFVDCO", pE_MiFVDCO);
            p[27] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiFVDBO5", pE_MiFVDBO5);
            p[28] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiFVMES", pE_MiFVMES);
            p[29] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiFVNTK", pE_MiFVNTK);
            p[30] = new Microsoft.Reporting.WinForms.ReportParameter("pE_HautLibr", pE_HautLibr);
            p[31] = new Microsoft.Reporting.WinForms.ReportParameter("pE_HautCouchFil", pE_HautCouchFil);
            p[32] = new Microsoft.Reporting.WinForms.ReportParameter("pE_HautCouchTr", pE_HautCouchTr);
            p[33] = new Microsoft.Reporting.WinForms.ReportParameter("pE_HautCouchDr", pE_HautCouchDr);
            p[34] = new Microsoft.Reporting.WinForms.ReportParameter("pS_MiDCO", pS_MiDCO);
            p[35] = new Microsoft.Reporting.WinForms.ReportParameter("pS_MiDBO5", pS_MiDBO5);
            p[36] = new Microsoft.Reporting.WinForms.ReportParameter("pS_MiMES", pS_MiMES);
            p[37] = new Microsoft.Reporting.WinForms.ReportParameter("pS_MiNTK", pS_MiNTK);
            p[38] = new Microsoft.Reporting.WinForms.ReportParameter("pS_CiDCO", pS_CiDCO);
            p[39] = new Microsoft.Reporting.WinForms.ReportParameter("pS_CiDBO5", pS_CiDBO5);
            p[40] = new Microsoft.Reporting.WinForms.ReportParameter("pS_CiMES", pS_CiMES);
            p[41] = new Microsoft.Reporting.WinForms.ReportParameter("pS_CiNTK", pS_CiNTK);
            p[42] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SHLR", pS_SHLR);
            p[43] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SDBO5", pS_SDBO5);
            p[44] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SDCO", pS_SDCO);
            p[45] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SMES", pS_SMES);
            p[46] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SNTK", pS_SNTK);
            p[47] = new Microsoft.Reporting.WinForms.ReportParameter("pS_FactLim", pS_FactLim);
            p[48] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SurfUnitRet", pS_SurfUnitRet);
            p[49] = new Microsoft.Reporting.WinForms.ReportParameter("pS_Longeur", pS_Longeur);
            p[50] = new Microsoft.Reporting.WinForms.ReportParameter("pS_Largeur", pS_Largeur);
            p[51] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SurfUnitAmel", pS_SurfUnitAmel);
            p[52] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SurfTotAmel", pS_SurfTotAmel);
            p[53] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SurfEqHab", pS_SurfEqHab);
            p[54] = new Microsoft.Reporting.WinForms.ReportParameter("pS_VolBach", pS_VolBach);
            p[55] = new Microsoft.Reporting.WinForms.ReportParameter("pS_NbreBachJour", pS_NbreBachJour);
            p[56] = new Microsoft.Reporting.WinForms.ReportParameter("pS_DebitAlCas", pS_DebitAlCas);
            p[57] = new Microsoft.Reporting.WinForms.ReportParameter("pS_DebitSurfRee", pS_DebitSurfRee);
            p[58] = new Microsoft.Reporting.WinForms.ReportParameter("pS_FreqBach", pS_FreqBach);
            p[59] = new Microsoft.Reporting.WinForms.ReportParameter("pS_DureeAlim", pS_DureeAlim);
            p[60] = new Microsoft.Reporting.WinForms.ReportParameter("pS_MiFVDCO", pS_MiFVDCO);
            p[61] = new Microsoft.Reporting.WinForms.ReportParameter("pS_MiFVDBO5", pS_MiFVDBO5);
            p[62] = new Microsoft.Reporting.WinForms.ReportParameter("pS_MiFVMES", pS_MiFVMES);
            p[63] = new Microsoft.Reporting.WinForms.ReportParameter("pS_MiFVNTK", pS_MiFVNTK);
            p[64] = new Microsoft.Reporting.WinForms.ReportParameter("pS_CiFV2DCO", pS_CiFV2DCO);
            p[65] = new Microsoft.Reporting.WinForms.ReportParameter("pS_CiFV2DBO5", pS_CiFV2DBO5);
            p[66] = new Microsoft.Reporting.WinForms.ReportParameter("pS_CiFV2MES", pS_CiFV2MES);
            p[67] = new Microsoft.Reporting.WinForms.ReportParameter("pS_CiFV2NTK", pS_CiFV2NTK);
            p[68] = new Microsoft.Reporting.WinForms.ReportParameter("pS_HLR", pS_HLR);
            p[69] = new Microsoft.Reporting.WinForms.ReportParameter("pS_MirDCO", pS_MirDCO);
            p[70] = new Microsoft.Reporting.WinForms.ReportParameter("pS_MirDBO5", pS_MirDBO5);
            p[71] = new Microsoft.Reporting.WinForms.ReportParameter("pS_MirMES", pS_MirMES);
            p[72] = new Microsoft.Reporting.WinForms.ReportParameter("pS_MirNTK", pS_MirNTK);
            p[73] = new Microsoft.Reporting.WinForms.ReportParameter("pS_VolCouchFil", pS_VolCouchFil);
            p[74] = new Microsoft.Reporting.WinForms.ReportParameter("pS_VolCouchTr", pS_VolCouchTr);
            p[75] = new Microsoft.Reporting.WinForms.ReportParameter("pS_VolCouchDr", pS_VolCouchDr);
            p[76] = new Microsoft.Reporting.WinForms.ReportParameter("pS_VolCasSansRev", pS_VolCasSansRev);
            p[77] = new Microsoft.Reporting.WinForms.ReportParameter("pS_VolTotFilEtag", pS_VolTotFilEtag);



            reportViewer1.LocalReport.SetParameters(p);
            reportViewer1.LocalReport.Refresh();
            reportViewer1.RefreshReport();

        }

        private void frmImpressionFVMesure2_Load(object sender, EventArgs e)
        {

            try
            {
                this.reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {

                MessageBox.Show("Erreur de chargement de rapport\n\n" + ex.Message,
                    "Erreur");
            }
        }
    }
}
