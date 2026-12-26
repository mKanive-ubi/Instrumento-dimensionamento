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
    public partial class frmRechercheFonction : Form
    {
        private clsFonction C = new clsFonction();
        int Liste = 0;

        public frmRechercheFonction()
        {
            InitializeComponent();
        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                MessageBox.Show("Vous devez selectionner une ligne.", "Recherche Fonction.", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                frmFonction C = new frmFonction();
            if (dataGridView1.SelectedRows.Count > 0)
                Program.Evento = 1;
            else
                Program.Evento = 0;
            dataGridView1.ClearSelection();
            C.Show();
            }

        }

        private void btnEditer_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                frmFonction C = new frmFonction();
                C.txtIdF.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                C.txtNomeFonction.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                if (dataGridView1.SelectedRows.Count > 0)
                    Program.Evento = 1;
                else
                    Program.Evento = 0;
                dataGridView1.ClearSelection();
                C.Show();
            }
            else
            {
                MessageBox.Show("Selectionner la ligne à editer.", "Recherche fonction", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

        }

        private void frmRechercheFonction_Load(object sender, EventArgs e)
        {
            timer1.Start();
            timer1.Interval = 5000;
            ListerElements();
            dataGridView1.ClearSelection(); 
        }

        private void ListerElements()
        {
            DataTable dt = new DataTable();
            dt = C.Listar();
            try
            {
                dataGridView1.Rows.Clear();
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    dataGridView1.Rows.Add(dt.Rows[i][0]);
                    dataGridView1.Rows[i].Cells[0].Value = dt.Rows[i][0].ToString();
                    dataGridView1.Rows[i].Cells[1].Value = dt.Rows[i][1].ToString();
                }
                dataGridView1.ClearSelection();
            }
            catch (Exception ex)
            {
               MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                dataGridView1.Rows[dataGridView1.CurrentRow.Index].Selected = true;
                timer1.Stop();
            }
        }

        private void txtRechercheFonction_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == 13)
                {
                    TrouverFonction();
                }
                else
                {
                    ListerElements();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }     

        }

        private void TrouverFonction()
        {
            try
            {
                DataTable dt = new DataTable();
                C.NomFonction = txtRechercheFonction.Text;
                dt = C.TrouverFonction(C.NomFonction);
                dataGridView1.Rows.Clear();
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    dataGridView1.Rows.Add(dt.Rows[i][0]);
                    dataGridView1.Rows[i].Cells[0].Value = dt.Rows[i][0].ToString();
                    dataGridView1.Rows[i].Cells[1].Value = dt.Rows[i][1].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                if (e.KeyChar == 13)
                {
                    DialogResult Resultat = new System.Windows.Forms.DialogResult();
                    Resultat = MessageBox.Show("Êtes-vous sûr de éditer ctte ligne?.", "Sistema de Ventas.", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                    if (Resultat == DialogResult.Yes)
                    {
                        if (dataGridView1.SelectedRows.Count > 0)
                        {
                            frmFonction C = new frmFonction();
                            C.txtIdF.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                            C.txtNomeFonction.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                            if (dataGridView1.SelectedRows.Count > 0)
                                Program.Evento = 1;
                            else
                                Program.Evento = 0;
                            dataGridView1.ClearSelection();
                            C.Show();
                        }
                    }
                }
            }
        }

        private void btnCanceler_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Êtes-vous sûr de fermer cette\nfenêtre?", "Recherche Fonction.", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
            {
                this.Close();
            }        

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            switch (Liste)
            {
                case 0: ListerElements(); break;
            }

        }
    }
}
