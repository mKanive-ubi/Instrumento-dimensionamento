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
    public partial class frmImpressionFVNonMesure : Form
    {
        public frmImpressionFVNonMesure( string pENbrePopul, string pEConsJour, string pSDebitJour, string pE_MiMoyDCO, string pE_MiMoyDBO5, string pE_MiMoyMES,
                                         string pE_MiMoyNTK, string pS_MiDCO, string pS_MiDBO5, string pS_MiMES, string pS_MiNTK, string pE_CiDCO,
                                         string pE_CiDBO5, string pE_CiMES, string pE_CiNTK, string pS_CiDCO, string pS_CiDBO5, string pS_CiMES, string pS_CiNTK, string pE_HLR,
                                         string pE_MirDCO, string pE_MirDBO5, string pE_MirMES, string pE_MirNTK, string pS_SHLR, string pS_SDCO,
                                         string pS_SDBO5, string pS_SMES, string pS_SNTK, string pS_FactLimit, string pS_SurfUnitRet, string pS_Longueur, string pS_Largeur,
                                         string pS_SurfUnitAmel, string pS_SurfTotAmel, string pS_SurfEH, string pE_LameEau,
                                         string pE_ChargHydMinReq, string pE_TauxConv, string pS_VolBach, string pS_NbreBach, string pS_DebitAlim, string pS_DebitSurf,
                                         string pS_FreqBach, string pS_DurAlim, string pE_HLib, string pE_HCFilt, string pE_HCTrans,
                                         string pE_HCDrain, string pS_VCFiltr, string pS_VCTrans, string pS_VCDrain, string pS_VcasRevanche, string pS_VTotFilt)
        {
            InitializeComponent();
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.ReportEmbeddedResource =
                "EngenhariaHidraulicaESA.ImpressionCalcul.ImpressionFVNonMesure.rdlc";

            Microsoft.Reporting.WinForms.ReportParameter[] p = new
                    Microsoft.Reporting.WinForms.ReportParameter[54];

            p[0] = new Microsoft.Reporting.WinForms.ReportParameter("pENbrePopul", pENbrePopul);
            p[1] = new Microsoft.Reporting.WinForms.ReportParameter("pEConsJour", pEConsJour);
            p[2] = new Microsoft.Reporting.WinForms.ReportParameter("pSDebitJour", pSDebitJour);
            p[3] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiMoyDCO", pE_MiMoyDCO);
            p[4] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiMoyDBO5", pE_MiMoyDBO5);
            p[5] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiMoyMES", pE_MiMoyMES);
            p[6] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiMoyNTK", pE_MiMoyNTK);
            p[7] = new Microsoft.Reporting.WinForms.ReportParameter("pS_MiDCO", pS_MiDCO);
            p[8] = new Microsoft.Reporting.WinForms.ReportParameter("pS_MiDBO5", pS_MiDBO5);
            p[9] = new Microsoft.Reporting.WinForms.ReportParameter("pS_MiMES", pS_MiMES);
            p[10] = new Microsoft.Reporting.WinForms.ReportParameter("pS_MiNTK", pS_MiNTK);
            p[11] = new Microsoft.Reporting.WinForms.ReportParameter("pE_CiDCO", pE_CiDCO);
            p[12] = new Microsoft.Reporting.WinForms.ReportParameter("pE_CiDBO5", pE_CiDBO5);
            p[13] = new Microsoft.Reporting.WinForms.ReportParameter("pE_CiMES", pE_CiMES);
            p[14] = new Microsoft.Reporting.WinForms.ReportParameter("pE_CiNTK", pE_CiNTK);
            p[15] = new Microsoft.Reporting.WinForms.ReportParameter("pS_CiDCO", pS_CiDCO);
            p[16] = new Microsoft.Reporting.WinForms.ReportParameter("pS_CiDBO5", pS_CiDBO5);
            p[17] = new Microsoft.Reporting.WinForms.ReportParameter("pS_CiMES", pS_CiMES);
            p[18] = new Microsoft.Reporting.WinForms.ReportParameter("pS_CiNTK", pS_CiNTK);
            p[19] = new Microsoft.Reporting.WinForms.ReportParameter("pE_HLR", pE_HLR);
            p[20] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MirDCO", pE_MirDCO);
            p[21] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MirDBO5", pE_MirDBO5);
            p[22] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MirMES", pE_MirMES);
            p[23] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MirNTK", pE_MirNTK);
            p[24] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SHLR", pS_SHLR);
            p[25] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SDCO", pS_SDCO);
            p[26] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SDBO5", pS_SDBO5);
            p[27] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SMES", pS_SMES);
            p[28] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SNTK", pS_SNTK);
            p[29] = new Microsoft.Reporting.WinForms.ReportParameter("pS_FactLimit", pS_FactLimit);
            p[30] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SurfUnitRet", pS_SurfUnitRet);
            p[31] = new Microsoft.Reporting.WinForms.ReportParameter("pS_Longueur", pS_Longueur);
            p[32] = new Microsoft.Reporting.WinForms.ReportParameter("pS_Largeur", pS_Largeur);
            p[33] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SurfUnitAmel", pS_SurfUnitAmel);
            p[34] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SurfTotAmel", pS_SurfTotAmel);
            p[35] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SurfEH", pS_SurfEH);
            p[36] = new Microsoft.Reporting.WinForms.ReportParameter("pE_LameEau", pE_LameEau);
            p[37] = new Microsoft.Reporting.WinForms.ReportParameter("pE_ChargHydMinReq", pE_ChargHydMinReq);
            p[38] = new Microsoft.Reporting.WinForms.ReportParameter("pE_TauxConv", pE_TauxConv);
            p[39] = new Microsoft.Reporting.WinForms.ReportParameter("pS_VolBach", pS_VolBach);
            p[40] = new Microsoft.Reporting.WinForms.ReportParameter("pS_NbreBach", pS_NbreBach);
            p[41] = new Microsoft.Reporting.WinForms.ReportParameter("pS_DebitAlim", pS_DebitAlim);
            p[42] = new Microsoft.Reporting.WinForms.ReportParameter("pS_DebitSurf", pS_DebitSurf);
            p[43] = new Microsoft.Reporting.WinForms.ReportParameter("pS_FreqBach", pS_FreqBach);
            p[44] = new Microsoft.Reporting.WinForms.ReportParameter("pS_DurAlim", pS_DurAlim);
            p[45] = new Microsoft.Reporting.WinForms.ReportParameter("pE_HLib", pE_HLib);
            p[46] = new Microsoft.Reporting.WinForms.ReportParameter("pE_HCFilt", pE_HCFilt);
            p[47] = new Microsoft.Reporting.WinForms.ReportParameter("pE_HCTrans", pE_HCTrans);
            p[48] = new Microsoft.Reporting.WinForms.ReportParameter("pE_HCDrain", pE_HCDrain);
            p[49] = new Microsoft.Reporting.WinForms.ReportParameter("pS_VCFiltr", pS_VCFiltr);
            p[50] = new Microsoft.Reporting.WinForms.ReportParameter("pS_VCTrans", pS_VCTrans);
            p[51] = new Microsoft.Reporting.WinForms.ReportParameter("pS_VCDrain", pS_VCDrain);
            p[52] = new Microsoft.Reporting.WinForms.ReportParameter("pS_VcasRevanche", pS_VcasRevanche);
            p[53] = new Microsoft.Reporting.WinForms.ReportParameter("pS_VTotFilt", pS_VTotFilt);
            

            reportViewer1.LocalReport.SetParameters(p);
            reportViewer1.LocalReport.Refresh();
            reportViewer1.RefreshReport();
        }

        private void frmImpressionFVNonMesure_Load(object sender, EventArgs e)
        {
            try
            {
                this.reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {

                MessageBox.Show("Impossible de charger le rapport. Cela est dû à: -> \n"+ ex.Message,"Erreur d'affichage");
            }
            
        }
    }
}
