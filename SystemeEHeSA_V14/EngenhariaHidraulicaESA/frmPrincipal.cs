using EngenhariaHidraulicaESA.Calcul;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace EngenhariaHidraulicaESA
{
    public partial class frmPrincipal : Form
    {
        int EnvoyerDate = 0;

        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            Program.surface = 0;
            Program.surface1 = 0;

            timer1.Interval = 500;
            timer1.Start();
            //toolStripStatusLabel4.Text = DateTime.Now.ToShortDateString();
            compteurToolStripMenuItem.Visible = false;
            siphonAutoAmorçantToolStripMenuItem.Visible = false;
            rECHERCHEToolStripMenuItem1.Visible = false;

        }
        private void CapturarFechaSistema()
        {
            toolStripStatusLabel4.Text = DateTime.Now.ToShortDateString();
            toolStripStatusLabel7.Text = DateTime.Now.ToShortTimeString();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            switch (EnvoyerDate)
            {
                case 0: CapturarFechaSistema(); break;
            }
        }

        private void tuyauToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTuyau1 f = new frmTuyau1();
            f.MdiParent = this;
            f.Show();
        }

        private void filtreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frmFiltre f = new frmFiltre();
            //f.MdiParent = this;
            //f.Show();
        }

        private void dégrilleurToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDegrilleur f = new frmDegrilleur();
            f.MdiParent = this;
            f.Show();
        }

        private void regardDarrivéeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRegArrive f = new frmRegArrive();
            f.MdiParent = this;
            f.Show();
        }

        private void regardDeRepartitionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRegardRepartition f = new frmRegardRepartition();
            f.MdiParent = this;
            f.Show();
        }

        private void siphonAutoAmorçantToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSiphonAutoAmorcant f = new frmSiphonAutoAmorcant();
            f.MdiParent = this;
            f.Show();
        }

        private void noueDinfiltrationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNoueInfiltration f = new frmNoueInfiltration();
            f.MdiParent = this;
            f.Show();
        }

        private void compteurToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCompteur f = new frmCompteur();
            f.MdiParent = this;
            f.Show();                                                                         
        }

        private void cOMPTEURToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmActiviteDevis1 f = new frmActiviteDevis1();
            f.MdiParent = this;
            f.Show(); 
        }

        private void tYPESACTIVITÉToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTypeActivite f = new frmTypeActivite();
            f.MdiParent = this;
            f.Show(); 
        }

        private void dÉVISToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDevis1 f = new frmDevis1();
            f.MdiParent = this;
            f.Show();
        }

        private void rECHERCHEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRechercheTypeActivite f = new frmRechercheTypeActivite();
            f.MdiParent = this;
            f.Show();
        }

        private void rECHERCHEToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            RechercheActiviteDevis f = new RechercheActiviteDevis();
            f.MdiParent = this;
            f.Show();

        }

        private void fONCTIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmFonction f = new frmFonction();
            f.MdiParent = this;
            f.Show();
        }

        private void rECHERCHEToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            frmRechercheFonction f = new frmRechercheFonction();
            f.MdiParent = this;
            f.Show();
        }

        private void fONCTIONNAIREToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmFonctionnaire f = new frmFonctionnaire();
            f.MdiParent = this;
            f.Show();
        }

        private void rECHERCHEToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            frmRechercheFonctionnaire f = new frmRechercheFonctionnaire();
            f.MdiParent = this;
            f.Show();
        }

        private void frmPrincipal_Activated(object sender, EventArgs e)
        {
            toolStripStatusLabel1.Text = "Bienvenue à notre Système -> " + Program.NomFuncionnaireLogue;
        }

        private void frmPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void aCTIVITÉToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRapportTypeActivite f = new frmRapportTypeActivite();
            f.MdiParent = this;
            f.Show();
        }

        private void dEVISToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmConsDevis1 f = new frmConsDevis1();
            f.MdiParent = this;
            f.Show();
        }

        private void filtreE1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void étage1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmFVNME1 f = new frmFVNME1();
            f.MdiParent = this;
            f.Show();
        }

        private void étage2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Program.surface1 == 0)
            {
                MessageBox.Show("Commencer par le 1º étage. Aucunne valeur trouvée", "Erreur->Verifiez le 1º étage",
                                  MessageBoxButtons.OK,MessageBoxIcon.Information);
                return;
            }
            frmFVNME2 f = new frmFVNME2();
            f.MdiParent = this;
            f.Show();
        }

        private void étage2FiltreHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmFHNME2 f = new frmFHNME2();
            f.MdiParent = this;
            f.Show();
        }

        private void fVÉtage1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmFVME1 f = new frmFVME1();
            f.MdiParent = this;
            f.Show();
        }

        private void étage2FiltreHorizontalToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmFHM2 f = new frmFHM2();
            f.MdiParent = this;
            f.Show();
        }

        private void étage2FiltreVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Program.surface == 0)
            {
                MessageBox.Show("Commencer par le 1º étage. Aucunne valeur trouvée", "Erreur->Verifiez le 1º étage",
                                   MessageBoxButtons.OK,MessageBoxIcon.Information);
                return;
            } frmFVME2 f = new frmFVME2();
            f.MdiParent = this;
            f.Show();
        }

        private void regardDarrivéeToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            regardDarrivéeToolStripMenuItem_Click(sender, e);
        }

        private void regardDeRépartitionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            regardDeRepartitionToolStripMenuItem_Click(sender, e);
        }

        private void noueDinfiltrationToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            noueDinfiltrationToolStripMenuItem_Click(sender, e);
        }
    
    }
}
