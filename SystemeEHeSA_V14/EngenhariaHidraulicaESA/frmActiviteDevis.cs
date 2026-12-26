using BLL;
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
    public partial class frmActiviteDevis : Form
    {
        private clsTypeActivite C = new clsTypeActivite();
        private clsActivite P = new clsActivite();

        public frmActiviteDevis()
        {
            InitializeComponent();
        }

        private void frmActiviteDevis_Load(object sender, EventArgs e)
        {

            ListerTypeActivite();
        }

        private void ListerTypeActivite()
        {
            if (txtIdTypeA.Text.Trim() != "")
            {
                cmbTypeActivite.DisplayMember = "descrition";
                cmbTypeActivite.ValueMember = "id";
                cmbTypeActivite.DataSource = C.Lister();
                cmbTypeActivite.SelectedValue = txtIdTypeA.Text;
            }
            else
            {
                cmbTypeActivite.DisplayMember = "Descrition";
                cmbTypeActivite.ValueMember = "id";
                cmbTypeActivite.DataSource = C.Lister();

            }
        }

        private void btnGarder_Click(object sender, EventArgs e)
        {
            String Messaje = "";
            if (txtActivite.Text.Trim() != "")
            {
                if (txtUnite.Text.Trim() != "")
                {
                    if (Program.Evento == 0)
                    {
                        P.IdTypeActivite = Convert.ToInt32(cmbTypeActivite.SelectedValue);
                        P.Designation = txtActivite.Text;
                        P.Prix = Convert.ToDecimal(txtPrix.Text);
                        P.Observation = txtObs.Text;
                        P.Unite = txtUnite.Text;
                        Messaje = P.RegistrerActivite();
                        if (Messaje == "Cette activié a déjà été enregistré.")
                        {
                            MessageBox.Show(Messaje, "Actité.", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        }
                        else
                        {
                            MessageBox.Show(Messaje, "Activité.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            effacer();
                        }
                    }
                    else
                    {
                        //P.IdA = Convert.ToInt32(txtActivite.Text);
                        //P.IdTypeActivite = Convert.ToInt32(cmbTypeActivite.SelectedValue);
                        //P.Designation = txtActivite.Text;
                        //P.Prix = Convert.ToDecimal(txtPrix.Text);
                        //P.Observation = txtObs.Text;
                        //P.Unite = txtUnite.Text;
                        //effacer();

                        P.UpdateActiviteDevis(txtActivite.Text, Convert.ToInt32(txtIdTypeA.Text),
                            Convert.ToDecimal(txtPrix.Text), txtObs.Text, txtUnite.Text, Convert.ToInt32(txtIdActiv.Text));
                    }
                }
                 else 
                {
                    MessageBox.Show("Digiter unité.", "Activité.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtUnite.Focus();                
                }
            }
            else
            {
                MessageBox.Show("Digiter activité.", "Activité.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtActivite.Focus();
            }
            RechercheActiviteDevis LP = new RechercheActiviteDevis();
            LP.timer1.Start();

                
            }
        

        private void effacer()
        {
            txtActivite.Text = "";
            txtPrix.Text = "";
            txtUnite.Text = "";
            txtObs.Text = "";
        }   

    }
}


