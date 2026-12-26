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
    public partial class frmLogin : Form
    {
        clsUtilisateur U = new clsUtilisateur();

        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Êtes-vous sûr de vouloir annuler?", "Accès au système.", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnEntrer_Click(object sender, EventArgs e)
        {
            if (txtUser.Text.Trim() != "")
            {
                if (txtPassword.Text.Trim() != "")
                {
                    String Messaje = "";
                    U.User = txtUser.Text;
                    U.Password = txtPassword.Text;
                    Messaje = U.InicierSession();
                    if (Messaje == "La clé est incorrecte.")
                    {
                        MessageBox.Show(Messaje, "Accès au système.", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        txtPassword.Clear();
                        txtPassword.Focus();
                    }
                    else
                        if (Messaje == "Utilisateur inexistant!!!!.")
                        {
                            MessageBox.Show(Messaje, "Accès au système.", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            txtUser.Clear();
                            txtPassword.Clear();
                            txtUser.Focus();
                        }
                        else
                        {
                            MessageBox.Show(Messaje, "Accès au système.", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            frmPrincipal MP = new frmPrincipal();
                            RecupererDonneesSession();
                            MP.Show();
                            this.Hide();
                        }
                }
                else
                {
                    MessageBox.Show("SVP, Digitez votre mot de pass.", "Accès au système.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Focus();
                }
            }
            else
            {
                MessageBox.Show("SVP, Digitez votre utilisateur.", "Accès au système.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUser.Focus();
            }

        }

        private void RecupererDonneesSession()
        {
            DataRow row;
            DataTable dt = new DataTable();
            dt = U.RetourneDoneesSession(txtUser.Text, txtPassword.Text);
            if (dt.Rows.Count == 1)
            {
                row = dt.Rows[0];
                Program.IdFuncionnaireLogue = Convert.ToInt32(row[0].ToString());
                Program.NomFuncionnaireLogue = row[1].ToString();
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            txtUser.Focus();
        }
    }
}
