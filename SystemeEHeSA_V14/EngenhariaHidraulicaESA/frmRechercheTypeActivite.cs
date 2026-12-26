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
    public partial class frmRechercheTypeActivite : Form
    {
        private clsTypeActivite C = new clsTypeActivite();

        public frmRechercheTypeActivite()
        {
            InitializeComponent();
        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                MessageBox.Show("La Fila no debe Estar Seleccionada.", "Sistema de Ventas.", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                frmTypeActivite C = new frmTypeActivite();
                C.Show();
                if (dataGridView1.SelectedRows.Count > 0)
                    Program.Evento = 1;
                else
                    Program.Evento = 0;
                dataGridView1.ClearSelection();
            }
        }

        private void frmRechercheTypeActivite_Load(object sender, EventArgs e)
        {
            ListerElements();
            dataGridView1.ClearSelection();
        }

        private void ListerElements()
        {
            dataGridView1.ClearSelection();
            DataTable dt = new DataTable();
            dt = C.Lister();
            try
            {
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1.Rows[dataGridView1.CurrentRow.Index].Selected = true;
        }

        private void txtRechercher_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                ListerRecherche();
            }
            else
            {
                ListerElements();
            }

        }

        private void ListerRecherche()
        {
            try
            {
                DataTable dt = new DataTable();
                clsTypeActivite C = new clsTypeActivite();
                C.Description = txtRechercher.Text;
                dt = C.TrouverTypeActivite(C.Description);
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

        private void btnEditer_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                frmTypeActivite C = new frmTypeActivite();
                C.txtIdActivite.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                C.txtDesignation.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                if (dataGridView1.SelectedRows.Count > 0)
                    Program.Evento = 1;
                else
                    Program.Evento = 0;
                dataGridView1.ClearSelection();
                C.Show();
            }
            else
            {
                MessageBox.Show("SVP, selectionner la ligne a editer.", "Type activité", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            
            
        }

        private void btnCanceler_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Voudriez-vous vraiment annuler\ncette action?", "Type activité.", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                this.Close();
            }

        }

    }
}
