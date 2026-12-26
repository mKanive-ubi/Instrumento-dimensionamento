using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using BLL;

namespace EngenhariaHidraulicaESA
{
    public partial class frmActivite : Form
    {
        private clsTypeActivite C = new clsTypeActivite();
        private clsActivite P = new clsActivite();

        public frmActivite()
        {
            InitializeComponent();
        }
        private void activer()
        {
            
        }
        private void desactiver()
        {
            
        }

        private void frmActivite_Load(object sender, EventArgs e)
        {
            ListerTypeActivite();
        }

        private void ListerTypeActivite()
        {
            if (IDTypeA.Text.Trim() != "")
            {
                cmbTypeActivite.DisplayMember = "descrition";
                cmbTypeActivite.ValueMember = "id";
                cmbTypeActivite.DataSource = C.Lister();
                cmbTypeActivite.SelectedValue = IDTypeA.Text;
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
                if (txtUnite.Text.Trim() !="")
                {
                    if (Program.Evento == 0)
                    {
                        P.IdTypeActivite = Convert.ToInt32(cmbTypeActivite.SelectedValue);
                        P.Designation = txtActivite.Text;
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
                        P.IdA = Convert.ToInt32(txtActivite.Text);
                        P.IdTypeActivite = Convert.ToInt32(cmbTypeActivite.SelectedValue);
                        P.Designation = txtActivite.Text;
                        P.Unite = txtUnite.Text;
                        effacer();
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
            frmRechercheActivite LP = new frmRechercheActivite();
            LP.timer1.Start();
        }

        private void effacer()
        {
            
        }

        private void btnType_Click(object sender, EventArgs e)
        {
            frmTypeActivite C = new frmTypeActivite();
            C.Show();
        }

        private void btnCanceler_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Voulez-vous annuler cette action?", "Activité.", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
            {
                this.Close();
            }

        }
    }
}
