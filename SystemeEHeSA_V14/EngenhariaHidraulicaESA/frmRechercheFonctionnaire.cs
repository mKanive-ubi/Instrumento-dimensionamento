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
    public partial class frmRechercheFonctionnaire : Form
    {
        clsFonctionnaire E = new clsFonctionnaire();
        int Listado = 0;

        public frmRechercheFonctionnaire()
        {
            InitializeComponent();
        }

        private void frmRechercheFonctionnaire_Load(object sender, EventArgs e)
        {
            timer1.Start();
            timer1.Interval = 1000;
            MontrerListeFonctionnaires();
        }

        private void MontrerListeFonctionnaires()
        {
            DataTable dt = new DataTable();
            dt = E.ListeFonctionnaire();
            dataGridView1.Rows.Clear();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                dataGridView1.Rows.Add(dt.Rows[i][0]);
                dataGridView1.Rows[i].Cells[0].Value = dt.Rows[i][0].ToString();
                dataGridView1.Rows[i].Cells[1].Value = dt.Rows[i][1].ToString();
                dataGridView1.Rows[i].Cells[2].Value = dt.Rows[i][2].ToString();
                
            }
            dataGridView1.ClearSelection();
        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            frmFonctionnaire E = new frmFonctionnaire();
            E.txtIdFonct.Text = "0";
            Program.IdFonction = 0;
            E.Show();
            dataGridView1.ClearSelection();
        }

        private void btnEditer_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count > 0)
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    frmFonctionnaire E = new frmFonctionnaire();
                    E.txtIdFonct.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                    Program.IdFonction = Convert.ToInt32(dataGridView1.CurrentRow.Cells[1].Value.ToString());
                    E.txtNom.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                    
                    E.Show();
                }
                dataGridView1.ClearSelection();
                timer1.Start();
            }

        }

        private void btnCanceler_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Voulez-vous vraiment fermer cette\nfenêtre?", 
                "Recherche Fonctionnaire.", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
            {
                this.Close();
            }

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            switch (Listado)
            {
                case 0: MontrerListeFonctionnaires(); break;
            }
        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.RowCount > 0)
            {
                dataGridView1.Rows[dataGridView1.CurrentRow.Index].Selected = true;
                timer1.Stop();
            }

        }

        private void txtRechercheNom_TextChanged(object sender, EventArgs e)
        {
            if (txtRechercheNom.TextLength > 0)
            {

                DataTable dt = new DataTable();
                E.NomFonctionnaire = txtRechercheNom.Text;
                dt = E.TrouverFonctionnaire(E.NomFonctionnaire);
                try
                {
                    dataGridView1.Rows.Clear();
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        dataGridView1.Rows.Add(dt.Rows[i][0]);
                        dataGridView1.Rows[i].Cells[0].Value = dt.Rows[i][0].ToString();
                        dataGridView1.Rows[i].Cells[1].Value = dt.Rows[i][1].ToString();
                        dataGridView1.Rows[i].Cells[2].Value = dt.Rows[i][2].ToString();
                    }
                    dataGridView1.ClearSelection();
                    timer1.Stop();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MontrerListeFonctionnaires();
            }

        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea Crear Una Cuenta de Usuario Para este Empleado.?", "Sistema de Ventas.", MessageBoxButtons.YesNoCancel) == DialogResult.Yes)
            {
                frmUtilisateur U = new frmUtilisateur();
                Program.IdFonctionnaire = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value.ToString());
                U.txtFonctionnaire.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                U.txtFonction.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                U.Show();
            }
        }
    }
}
