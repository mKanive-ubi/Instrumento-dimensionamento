using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace EngenhariaHidraulicaESA
{
    public partial class RechercheActiviteDevis : Form
    {
        int Lister = 0;
        private clsActivite P = new clsActivite();

        private int _idActivite;

        public int IdActivite
        {
            get { return _idActivite; }
            set { _idActivite = value; }
        }



        public RechercheActiviteDevis()
        {
            InitializeComponent();
        }

        private void RechercheActiviteDevis_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dS.TypeActivite' table. You can move, or remove it, as needed.
            //this.typeActiviteTableAdapter1.Fill(this.dS.TypeActivite);
            // TODO: This line of code loads data into the 'dS1.TypeActivite' table. You can move, or remove it, as needed.
            try
            {
                this.typeActiviteTableAdapter.Fill(this.dS1.TypeActivite);
                timer1.Start();
                timer1.Interval = 5000;
                ChargerListe();
                dataGridView1.ClearSelection();
            }
            catch (SqlException ex)
            {
                
                MessageBox.Show("Impossible de afficher les données --\n" +ex.Message,"Erreur",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            
        }

        private void ChargerListe()
        {
            DataTable dt = new DataTable();
            dt = P.Lister();
            try
            {
                dataGridView1.Rows.Clear();
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    dataGridView1.Rows.Add(dt.Rows[i][0]);
                    dataGridView1.Rows[i].Cells[0].Value = dt.Rows[i][0].ToString();
                    dataGridView1.Rows[i].Cells[1].Value = dt.Rows[i][1].ToString();
                    dataGridView1.Rows[i].Cells[2].Value = dt.Rows[i][2].ToString();
                    dataGridView1.Rows[i].Cells[3].Value = dt.Rows[i][3].ToString();
                    dataGridView1.Rows[i].Cells[4].Value = dt.Rows[i][4].ToString();
                    dataGridView1.Rows[i].Cells[5].Value = dt.Rows[i][5].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            dataGridView1.ClearSelection();

        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            frmActiviteDevis P = new frmActiviteDevis();
            if (dataGridView1.SelectedRows.Count > 0)
                Program.Evento = 1;
            else
                Program.Evento = 0;
            dataGridView1.ClearSelection();
            P.Show();

        }

        private void btnEditer_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                frmActiviteDevis P = new frmActiviteDevis();

                P.txtIdActiv.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                P.txtActivite.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                P.txtPrix.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                P.txtUnite.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
                P.txtObs.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
                P.txtIdTypeA.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();

                P.Show();
                if (dataGridView1.SelectedRows.Count > 0)
                    Program.Evento = 1;
                else
                    Program.Evento = 0;
                dataGridView1.ClearSelection();
            }
            else
            {
                MessageBox.Show("Selectionner une ligne pour editer.", "Recherche Activité.", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

        }

        private void btnCanceler_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Voudriez-vous vraiment sortir?", "Recherche Activité.", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
            {
                Close();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            switch (Lister)
            {
                case 0: ChargerListe(); break;
            }
        }

        private void txtRechercheActivite_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                TrouverActivite();
                timer1.Stop();
            }
            else
            {
                ChargerListe();
                timer1.Start();
            }
        }
        private void TrouverActivite()
        {
            DataTable dt = new DataTable();
            try
            {
                P.Designation = txtRechercheActivite.Text;
                dt = P.RechercheActivite(P.Designation);
                dataGridView1.Rows.Clear();
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    dataGridView1.Rows.Add(dt.Rows[i][0]);
                    dataGridView1.Rows[i].Cells[0].Value = dt.Rows[i][0].ToString();
                    dataGridView1.Rows[i].Cells[1].Value = dt.Rows[i][1].ToString();
                    dataGridView1.Rows[i].Cells[2].Value = dt.Rows[i][2].ToString();
                    dataGridView1.Rows[i].Cells[3].Value = dt.Rows[i][3].ToString();
                    dataGridView1.Rows[i].Cells[4].Value = dt.Rows[i][4].ToString();
                    dataGridView1.Rows[i].Cells[5].Value = dt.Rows[i][5].ToString();
                     }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            dataGridView1.ClearSelection();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            frmDevis d = new frmDevis();
            Program.IdActivite = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value.ToString());
            Program.Activite = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            Program.TypeActivite= dataGridView1.CurrentRow.Cells[2].Value.ToString();
            Program.PrixActivite = Convert.ToDecimal(dataGridView1.CurrentRow.Cells[3].Value.ToString());
            Program.Unite = dataGridView1.CurrentRow.Cells[4].Value.ToString();

            d.txtIdActivite.Text = Program.IdActivite + "";
            d.txtActivite.Text = Program.Activite;
            //d.txtIdActivite.Text = Convert.ToString(Program.IdActivite);
            //d.txtActivite.Text = Convert.ToString(Program.IdActivite);


            if (dataGridView1.RowCount == 0)
            {
                _idActivite = 0;
            }
            else if (dataGridView1.SelectedRows.Count != 0)
            {
                _idActivite =Convert.ToInt32 (dataGridView1.SelectedRows[0].Cells[0].Value);
            }
            else
            {
                _idActivite = Convert.ToInt32 (dataGridView1.Rows[0].Cells[0].Value);
            }

            this.Close();
        
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Rows.Count > 0)
            {
                dataGridView1.Rows[dataGridView1.CurrentRow.Index].Selected = true;
                timer1.Stop();
            }        
       
        }

        private void btnPrintDevis_Click(object sender, EventArgs e)
        {
            frmRapportDevis r = new frmRapportDevis();
            r.ShowDialog();
            
        }

    }
}
