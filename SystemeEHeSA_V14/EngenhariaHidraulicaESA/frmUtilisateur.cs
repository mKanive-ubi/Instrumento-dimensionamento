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
    public partial class frmUtilisateur : Form
    {
        clsUtilisateur U = new clsUtilisateur();

        public frmUtilisateur()
        {
            InitializeComponent();
        }

        private void btnGarder_Click(object sender, EventArgs e)
        {
            if (txtUser.Text.Trim() != "")
            {
                if (txtPassword.Text.Trim() != "")
                {
                    if (Program.IdFonctionnaire != 0)
                    {
                        U.IdFonctionnaire = Program.IdFonctionnaire;
                        U.User = txtUser.Text;
                        U.Password = txtPassword.Text;
                        MessageBox.Show(U.RegistreUtilisateur(), "Utilisateur.", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        
                    }
                    else
                    {
                        MessageBox.Show("Désolé! Vous dever lier ces données à un  \nFonctionnaire pour la création de cette compte.", "Utilisateur.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("SVP, digitez votre clé(Password).", "Utilisateur.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Focus();
                }
            }
            else
            {
                MessageBox.Show("SVP, digitez votre utilisateur(User).", "Utilisateur.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUser.Focus();
            }

        }
    }
}
