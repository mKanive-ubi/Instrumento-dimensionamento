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
    public partial class frmTypeActivite : Form
    {
        private clsTypeActivite C = new clsTypeActivite();

        public frmTypeActivite()
        {
            InitializeComponent();
        }

        private void btnGarder_Click(object sender, EventArgs e)
        {
            clsTypeActivite C = new clsTypeActivite();
            String Messaje = "";
            try
            {
                if (txtDesignation.Text.Trim() != "")
                {
                    if (Program.Evento == 0)
                    {
                        C.Description = txtDesignation.Text;
                        Messaje = C.RegistrerTypeActivite();
                        if (Messaje == "Type dejà enregistré.")
                        {
                            MessageBox.Show(Messaje, "Type Activité.", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        }
                        else
                        {
                            MessageBox.Show(Messaje, "Type Activité.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Effacer();
                        }

                    }
                    else
                    {
                        C.IdTypeActivite = Convert.ToInt32(txtIdActivite.Text);
                        C.Description = txtDesignation.Text;
                        MessageBox.Show(C.ActualiserTypeActivite(), "Type Activité.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Effacer();
                    }
                }
                else
                {
                    MessageBox.Show("Por Favor Digíte Datos.", "Sistema de Ventas.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtDesignation.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void Effacer()
        {
            txtDesignation.Clear();
            txtDesignation.Focus();
        }

        private void btnCanceler_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Voulez-vous annuler cette action?", "Type Activité.", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
            {
                this.Close();
            }

        }
    }
}
