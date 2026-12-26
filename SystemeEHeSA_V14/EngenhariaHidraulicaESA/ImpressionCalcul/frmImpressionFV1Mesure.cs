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
    public partial class frmImpressionFV1Mesure : Form
    {
        public frmImpressionFV1Mesure(string pE_NbrePop, string pE_DebitMoyJour, string pE_MiDCO, string pE_MiDBO5, string pE_MiMES, string pE_MiNTK, string pE_CiDCO,
                                         string pE_CiDBO5, string pE_CiMES, string pE_CiNTK, string pE_HLR, string pE_MirDBO5,
                                         string pE_MirDCO, string pE_MirMES, string pE_MirNTK, string pE_LameLeau, string pE_ChHydrauMinReq, string pE_TxConv, string pE_HautLibr,
                                         string pE_HautCouchFiltr, string pE_HautCouchTr, string pE_HautCouchDr,
                                         string pS_MiDCO, string pS_MiDBO5, string pS_MiMES, string pS_MiNTK, string pS_SHLR, string pS_SDBO5, string pS_SDCO, string pS_SMES,
                                         string pS_SNTK, string pS_FactLim, string pS_SurfUnitRet, string pS_Longeur, string pS_Largeur, string pS_SurfUnitAmel,
                                         string pS_SurfTotAmel, string pS_SurfEqHab, string pS_VolBach, string pS_NbreBachJour, string pS_DebitAlimCas, string pS_DebitSurfRee,
                                         string pS_FreqBach, string pS_DureeAlim, string pS_VolCouchFiltr, string pS_VolCouchTr,
                                         string pS_VolCouchDr, string pS_VolCasSansRev, string pS_VolTotFiltrEtag1, string pS_ChPolMoyDCO, string pS_ChPolMoyDBO5, string pS_ChPolMoyMES,
                                         string pS_ChPolMoyNTK
                                    )
        {
            InitializeComponent();
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.ReportEmbeddedResource =
                "EngenhariaHidraulicaESA.ImpressionCalcul.ImpressionFVMesure.rdlc";

            Microsoft.Reporting.WinForms.ReportParameter[] p = new
                    Microsoft.Reporting.WinForms.ReportParameter[53];

            p[0] = new Microsoft.Reporting.WinForms.ReportParameter("pE_NbrePop", pE_NbrePop); 
            p[1] = new Microsoft.Reporting.WinForms.ReportParameter("pE_DebitMoyJour", pE_DebitMoyJour);
            p[2] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiDCO", pE_MiDCO); 
            p[3] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiDBO5", pE_MiDBO5);
            p[4] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiMES", pE_MiMES);
            p[5] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MiNTK", pE_MiNTK);
            p[6] = new Microsoft.Reporting.WinForms.ReportParameter("pE_CiDCO", pE_CiDCO);
            p[7] = new Microsoft.Reporting.WinForms.ReportParameter("pE_CiDBO5", pE_CiDBO5);
            p[8] = new Microsoft.Reporting.WinForms.ReportParameter("pE_CiMES", pE_CiMES); 
            p[9] = new Microsoft.Reporting.WinForms.ReportParameter("pE_CiNTK", pE_CiNTK);
            p[10] = new Microsoft.Reporting.WinForms.ReportParameter("pE_HLR", pE_HLR);
            p[11] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MirDBO5", pE_MirDBO5);
            p[12] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MirDCO", pE_MirDCO); 
            p[13] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MirMES", pE_MirMES);
            p[14] = new Microsoft.Reporting.WinForms.ReportParameter("pE_MirNTK", pE_MirNTK); 
            p[15] = new Microsoft.Reporting.WinForms.ReportParameter("pE_LameLeau", pE_LameLeau);
            p[16] = new Microsoft.Reporting.WinForms.ReportParameter("pE_ChHydrauMinReq", pE_ChHydrauMinReq); 
            p[17] = new Microsoft.Reporting.WinForms.ReportParameter("pE_TxConv", pE_TxConv);
            p[18] = new Microsoft.Reporting.WinForms.ReportParameter("pE_HautLibr", pE_HautLibr); 
            p[19] = new Microsoft.Reporting.WinForms.ReportParameter("pE_HautCouchFiltr", pE_HautCouchFiltr);
            p[20] = new Microsoft.Reporting.WinForms.ReportParameter("pE_HautCouchTr", pE_HautCouchTr); 
            p[21] = new Microsoft.Reporting.WinForms.ReportParameter("pE_HautCouchDr", pE_HautCouchDr);
            p[22] = new Microsoft.Reporting.WinForms.ReportParameter("pS_MiDCO", pS_MiDCO);
            p[23] = new Microsoft.Reporting.WinForms.ReportParameter("pS_MiDBO5", pS_MiDBO5);
            p[24] = new Microsoft.Reporting.WinForms.ReportParameter("pS_MiMES", pS_MiMES);
            p[25] = new Microsoft.Reporting.WinForms.ReportParameter("pS_MiNTK", pS_MiNTK);
            p[26] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SHLR", pS_SHLR);
            p[27] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SDBO5", pS_SDBO5);
            p[28] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SDCO", pS_SDCO);
            p[29] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SMES", pS_SMES);
            p[30] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SNTK", pS_SNTK);
            p[31] = new Microsoft.Reporting.WinForms.ReportParameter("pS_FactLim", pS_FactLim);
            p[32] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SurfUnitRet", pS_SurfUnitRet);
            p[33] = new Microsoft.Reporting.WinForms.ReportParameter("pS_Longeur", pS_Longeur);
            p[34] = new Microsoft.Reporting.WinForms.ReportParameter("pS_Largeur", pS_Largeur);
            p[35] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SurfUnitAmel", pS_SurfUnitAmel);
            p[36] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SurfTotAmel", pS_SurfTotAmel);
            p[37] = new Microsoft.Reporting.WinForms.ReportParameter("pS_SurfEqHab", pS_SurfEqHab);
            p[38] = new Microsoft.Reporting.WinForms.ReportParameter("pS_VolBach", pS_VolBach);
            p[39] = new Microsoft.Reporting.WinForms.ReportParameter("pS_NbreBachJour", pS_NbreBachJour);
            p[40] = new Microsoft.Reporting.WinForms.ReportParameter("pS_DebitAlimCas", pS_DebitAlimCas);
            p[41] = new Microsoft.Reporting.WinForms.ReportParameter("pS_DebitSurfRee", pS_DebitSurfRee);
            p[42] = new Microsoft.Reporting.WinForms.ReportParameter("pS_FreqBach", pS_FreqBach);
            p[43] = new Microsoft.Reporting.WinForms.ReportParameter("pS_DureeAlim", pS_DureeAlim);
            p[44] = new Microsoft.Reporting.WinForms.ReportParameter("pS_VolCouchFiltr", pS_VolCouchFiltr);
            p[45] = new Microsoft.Reporting.WinForms.ReportParameter("pS_VolCouchTr", pS_VolCouchTr);
            p[46] = new Microsoft.Reporting.WinForms.ReportParameter("pS_VolCouchDr", pS_VolCouchDr);
            p[47] = new Microsoft.Reporting.WinForms.ReportParameter("pS_VolCasSansRev", pS_VolCasSansRev);
            p[48] = new Microsoft.Reporting.WinForms.ReportParameter("pS_VolTotFiltrEtag1", pS_VolTotFiltrEtag1);
            p[49] = new Microsoft.Reporting.WinForms.ReportParameter("pS_ChPolMoyDCO", pS_ChPolMoyDCO);
            p[50] = new Microsoft.Reporting.WinForms.ReportParameter("pS_ChPolMoyDBO5", pS_ChPolMoyDBO5);
            p[51] = new Microsoft.Reporting.WinForms.ReportParameter("pS_ChPolMoyMES", pS_ChPolMoyMES);
            p[52] = new Microsoft.Reporting.WinForms.ReportParameter("pS_ChPolMoyNTK", pS_ChPolMoyNTK);


            reportViewer1.LocalReport.SetParameters(p);
            reportViewer1.LocalReport.Refresh();
            reportViewer1.RefreshReport();
        }

        private void frmImpressionFV1Mesure_Load(object sender, EventArgs e)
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
