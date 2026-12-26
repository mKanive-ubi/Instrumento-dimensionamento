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
    public partial class frmImpressionFVNonMesure2 : Form
    {
        public frmImpressionFVNonMesure2( string pE_NbrePop, string pE_ConsJour, string pE_SurfCasE1, string pE_CiDCO, string pE_CiDBO5, string CiMES, string pE_CiNTK,
                                          string pE_MiDCO, string pE_MiDBO5, string pE_MiMES, string pE_MiNTK, string HLR, string pE_MirDCO, string pE_MirDBO5,
                                          string pE_MirMES, string pE_MirNTK, string pE_LameEau, string pE_ChargeHydrau, string pE_TauxConv, string pE_MirFV2DCO,
                                          string pE_MirFV2DBO5, string pE_MirFV2MES, string pE_MirFV2NTK, string pE_SurfReel, string pE_DebitJour,
                                          string pE_MiFV2DCO, string pE_MiFV2DBO5, string pE_MiFV2MES, string pE_MiFV2NTK, string pE_HautLibre, string pE_HautCoucheFilt,
                                          string pE_HautCoucheTrans, string pE_HautCoucheDrain, string pS_DebitJour,
                                          string pS_MiDCO, string pS_MiDBO5, string pS_MiMES, string pS_MiNTK, string pS_CiDCO, string pS_CiDBO5, string pS_CiMES,
                                          string pS_CiNTK, string pS_SHLR, string pS_SDCO, string pS_SDBO5, string pS_SMES, string pS_SNTK, string pS_FactLimit,
                                          string pS_SurfUnitRet, string pS_Longueur, string pS_Largeur, string pS_SurfUnitAmel, string pS_SurfTotAmel, string pS_SurfEH,
                                          string pS_VolBache, string pS_NbreBacheeJour, string pS_deitAlimCas,
                                          string pS_DebitSurfReel, string pS_FreqBache, string pS_DureeAlim, string pS_FV2DCO, string pS_FV2DBO5, string pS_FV2MES,
                                          string pS_FV2NTK, string pS_FV2CiDCO, string pS_FV2CiDBO5, string pS_FV2CiMES, string pS_FV2CiNTK,
                                          string pS_FV2HLR, string pS_FV2MirDCO, string pS_FV2MirDBO5, string pS_FV2MirMES, string pS_FV2MirNTK, string pS_VolCoucheFiltr,
                                          string pS_VolCoucheTrans, string pS_VolCoucheDrain, string pS_VolCasierSaRev, string pS_VolTotFiltreE2
                                        )
        {
            InitializeComponent();
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.ReportEmbeddedResource =
                "EngenhariaHidraulicaESA.ImpressionCalcul.ImpressionFVNonMesure2.rdlc";

            Microsoft.Reporting.WinForms.ReportParameter[] p = new
                    Microsoft.Reporting.WinForms.ReportParameter[78];

            p[0] = new Microsoft.Reporting.WinForms.ReportParameter("pE_NbrePop", pE_NbrePop);
            p[1] = new Microsoft.Reporting.WinForms.ReportParameter("pE_ConsJour", pE_ConsJour);
            p[2] = new Microsoft.Reporting.WinForms.ReportParameter("pE_SurfCasE1", pE_SurfCasE1);
            p[3] = new Microsoft.Reporting.WinForms.ReportParameter("pE_CiDCO", pE_CiDCO);
            p[4] = new Microsoft.Reporting.WinForms.ReportParameter("pE_CiDBO5", pE_CiDBO5);
            p[5] = new Microsoft.Reporting.WinForms.ReportParameter("CiMES", CiMES);
            p[6] = new Microsoft.Reporting.WinForms.ReportParameter("pE_CiNTK", pE_CiNTK);
            p[7] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiDCO", pE_MiDCO);
            p[8] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiDBO5", pE_MiDBO5);
            p[9] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiMES", pE_MiMES);
            p[10] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiNTK", pE_MiNTK);
            p[11] = new Microsoft.Reporting.WinForms.ReportParameter("HLR", HLR);
            p[12] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MirDCO", pE_MirDCO);
            p[13] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MirDBO5", pE_MirDBO5);
            p[14] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MirMES", pE_MirMES);
            p[15] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MirNTK", pE_MirNTK);
            p[16] = new Microsoft.Reporting.WinForms.ReportParameter("pE_LameEau", pE_LameEau);
            p[17] = new Microsoft.Reporting.WinForms.ReportParameter("pE_ChargeHydrau", pE_ChargeHydrau);
            p[18] = new Microsoft.Reporting.WinForms.ReportParameter("pE_TauxConv", pE_TauxConv);
            p[19] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MirFV2DCO", pE_MirFV2DCO);
            p[20] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MirFV2DBO5", pE_MirFV2DBO5);
            p[21] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MirFV2MES", pE_MirFV2MES);
            p[22] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MirFV2NTK", pE_MirFV2NTK);
            p[23] = new Microsoft.Reporting.WinForms.ReportParameter("pE_SurfReel", pE_SurfReel);
            p[24] = new Microsoft.Reporting.WinForms.ReportParameter("pE_DebitJour", pE_DebitJour);
            p[25] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiFV2DCO", pE_MiFV2DCO);
            p[26] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiFV2DBO5", pE_MiFV2DBO5);
            p[27] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiFV2MES", pE_MiFV2MES);
            p[28] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiFV2NTK", pE_MiFV2NTK);
            p[29] = new Microsoft.Reporting.WinForms.ReportParameter("pE_HautLibre", pE_HautLibre);
            p[30] = new Microsoft.Reporting.WinForms.ReportParameter("pE_HautCoucheFilt", pE_HautCoucheFilt);
            p[31] = new Microsoft.Reporting.WinForms.ReportParameter("pE_HautCoucheTrans", pE_HautCoucheTrans);
            p[32] = new Microsoft.Reporting.WinForms.ReportParameter("pE_HautCoucheDrain", pE_HautCoucheDrain);
            p[33] = new Microsoft.Reporting.WinForms.ReportParameter("pS_DebitJour", pS_DebitJour);
            p[34] = new Microsoft.Reporting.WinForms.ReportParameter("pS_MiDCO", pS_MiDCO);
            p[35] = new Microsoft.Reporting.WinForms.ReportParameter("pS_MiDBO5", pS_MiDBO5);
            p[36] = new Microsoft.Reporting.WinForms.ReportParameter("pS_MiMES", pS_MiMES);
            p[37] = new Microsoft.Reporting.WinForms.ReportParameter("pS_MiNTK", pS_MiNTK);
            p[38] = new Microsoft.Reporting.WinForms.ReportParameter("pS_CiDCO", pS_CiDCO);
            p[39] = new Microsoft.Reporting.WinForms.ReportParameter("pS_CiDBO5", pS_CiDBO5);
            p[40] = new Microsoft.Reporting.WinForms.ReportParameter("pS_CiMES", pS_CiMES);
            p[41] = new Microsoft.Reporting.WinForms.ReportParameter("pS_CiNTK", pS_CiNTK);
            p[42] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SHLR", pS_SHLR);
            p[43] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SDCO", pS_SDCO);
            p[44] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SDBO5", pS_SDBO5);
            p[45] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SMES", pS_SMES);
            p[46] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SNTK", pS_SNTK);
            p[47] = new Microsoft.Reporting.WinForms.ReportParameter("pS_FactLimit", pS_FactLimit);
            p[48] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SurfUnitRet", pS_SurfUnitRet);
            p[49] = new Microsoft.Reporting.WinForms.ReportParameter("pS_Longueur", pS_Longueur);
            p[50] = new Microsoft.Reporting.WinForms.ReportParameter("pS_Largeur", pS_Largeur);
            p[51] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SurfUnitAmel", pS_SurfUnitAmel);
            p[52] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SurfTotAmel", pS_SurfTotAmel);
            p[53] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SurfEH", pS_SurfEH);
            p[54] = new Microsoft.Reporting.WinForms.ReportParameter("pS_VolBache", pS_VolBache);
            p[55] = new Microsoft.Reporting.WinForms.ReportParameter("pS_NbreBacheeJour", pS_NbreBacheeJour);
            p[56] = new Microsoft.Reporting.WinForms.ReportParameter("pS_deitAlimCas", pS_deitAlimCas);
            p[57] = new Microsoft.Reporting.WinForms.ReportParameter("pS_DebitSurfReel", pS_DebitSurfReel);
            p[58] = new Microsoft.Reporting.WinForms.ReportParameter("pS_FreqBache", pS_FreqBache);
            p[59] = new Microsoft.Reporting.WinForms.ReportParameter("pS_DureeAlim", pS_DureeAlim);
            p[60] = new Microsoft.Reporting.WinForms.ReportParameter("pS_FV2DCO", pS_FV2DCO);
            p[61] = new Microsoft.Reporting.WinForms.ReportParameter("pS_FV2DBO5", pS_FV2DBO5);
            p[62] = new Microsoft.Reporting.WinForms.ReportParameter("pS_FV2MES", pS_FV2MES);
            p[63] = new Microsoft.Reporting.WinForms.ReportParameter("pS_FV2NTK", pS_FV2NTK);
            p[64] = new Microsoft.Reporting.WinForms.ReportParameter("pS_FV2CiDCO", pS_FV2CiDCO);
            p[65] = new Microsoft.Reporting.WinForms.ReportParameter("pS_FV2CiDBO5", pS_FV2CiDBO5);
            p[66] = new Microsoft.Reporting.WinForms.ReportParameter("pS_FV2CiMES", pS_FV2CiMES);
            p[67] = new Microsoft.Reporting.WinForms.ReportParameter("pS_FV2CiNTK", pS_FV2CiNTK);
            p[68] = new Microsoft.Reporting.WinForms.ReportParameter("pS_FV2HLR", pS_FV2HLR);
            p[69] = new Microsoft.Reporting.WinForms.ReportParameter("pS_FV2MirDCO", pS_FV2MirDCO);
            p[70] = new Microsoft.Reporting.WinForms.ReportParameter("pS_FV2MirDBO5", pS_FV2MirDBO5);
            p[71] = new Microsoft.Reporting.WinForms.ReportParameter("pS_FV2MirMES", pS_FV2MirMES);
            p[72] = new Microsoft.Reporting.WinForms.ReportParameter("pS_FV2MirNTK", pS_FV2MirNTK);
            p[73] = new Microsoft.Reporting.WinForms.ReportParameter("pS_VolCoucheFiltr", pS_VolCoucheFiltr);
            p[74] = new Microsoft.Reporting.WinForms.ReportParameter("pS_VolCoucheTrans", pS_VolCoucheTrans);
            p[75] = new Microsoft.Reporting.WinForms.ReportParameter("pS_VolCoucheDrain", pS_VolCoucheDrain);
            p[76] = new Microsoft.Reporting.WinForms.ReportParameter("pS_VolCasierSaRev", pS_VolCasierSaRev);
            p[77] = new Microsoft.Reporting.WinForms.ReportParameter("pS_VolTotFiltreE2", pS_VolTotFiltreE2);


            reportViewer1.LocalReport.SetParameters(p);
            reportViewer1.LocalReport.Refresh();
            reportViewer1.RefreshReport();
        }

        private void frmImpressionFVNonMesure2_Load(object sender, EventArgs e)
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
