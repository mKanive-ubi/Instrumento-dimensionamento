using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using BLL;

namespace EngenhariaHidraulicaESA
{
    public partial class frmFonctionnaire : Form
    {
        clsFonction C = new clsFonction();
        clsFonctionnaire E = new clsFonctionnaire();
        int Liste = 0;

        public frmFonctionnaire()
        {
            InitializeComponent();
        }

        private void frmFonctionnaire_Load(object sender, EventArgs e)
        {
            timer1.Start();
            timer1.Interval = 1000;
            ChargerComboBox();

        }

        private void ChargerComboBox()
        {
            comboBox1.DataSource = C.Listar();
            comboBox1.DisplayMember = "nomFonction";
            comboBox1.ValueMember = "idFonction";
        }

        private void btnFonction_Click(object sender, EventArgs e)
        {
            frmFonction C = new frmFonction();
            C.Show();

        }

        private void btnGarder_Click(object sender, EventArgs e)
        {
            try
            {
                E.IdFonctionnaire = Convert.ToInt32(txtIdFonct.Text);
                E.NomFonctionnaire = txtNom.Text;
                E.IdFonction = Convert.ToInt32(comboBox1.SelectedValue);

                MessageBox.Show(E.RegistreFonctionnaire(), "Fonctionnaire.", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            }
            catch (SqlException ex)
            {

                MessageBox.Show("Impossible de Garder ces données -->>\n"+ex.Message);
            }

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            switch (Liste)
            {
                case 0: ChargerComboBox(); break;
            }

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        private void frmFonctionnaire_Activated(object sender, EventArgs e)
        {
            if (Program.IdFonction != 0)
                comboBox1.SelectedValue = Program.IdFonction;
        }
    }
}
