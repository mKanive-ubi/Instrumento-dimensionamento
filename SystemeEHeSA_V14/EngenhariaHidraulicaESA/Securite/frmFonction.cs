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
    public partial class frmFonction : Form
    {
        private clsFonction C = new clsFonction();

        public frmFonction()
        {
            InitializeComponent();
        }

        private void btnCanceler_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Voulez-vous annuler cette action?", "Fonction.", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
            {
                this.Close();
            }

        }

        private void btnGarder_Click(object sender, EventArgs e)
        {
            String Messaje = "";
            try
            {
                if (txtNomeFonction.Text.Trim() != "")
                {
                    if (Program.Evento == 0)
                    {
                        C.NomFonction = txtNomeFonction.Text;
                        Messaje = C.RegistreFonction();
                        if (Messaje == "Cette fonction a été dejá enregistrée.")
                        {
                            MessageBox.Show(Messaje, "Fonction.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            MessageBox.Show(Messaje, "Fonction.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            
                        }
                    }
                    else
                    {
                        C.IdFonction = Convert.ToInt32(txtIdF.Text);
                        C.NomFonction = txtNomeFonction.Text;
                        MessageBox.Show(C.ActualiserFonction(), "Fonction.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                    }
                }
                else
                {
                    MessageBox.Show("SVP, informez le nom de la fonction.", "Sistema de Ventas.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtNomeFonction.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            

        }
    }
}
