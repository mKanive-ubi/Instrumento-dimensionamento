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
    public partial class frmRechercheActivite : Form
    {
        int Lister = 0;
        private clsActivite P = new clsActivite();

        public frmRechercheActivite()
        {
            InitializeComponent();
        }

        private void frmRechercheActivite_Load(object sender, EventArgs e)
        {
            timer1.Start();
            timer1.Interval = 5000;
            ChargerListe();
            dataGridView1.ClearSelection();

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
            //if (dataGridView1.SelectedRows.Count > 0){
            //    MessageBox.Show("La Fila no debe Estar Seleccionada.");
            //    frmActivite P = new frmActivite();
            //    dataGridView1.ClearSelection();
            //    P.Show();
            //}else{
                frmActivite P = new frmActivite();
            if (dataGridView1.SelectedRows.Count > 0)
                Program.Evento = 1;
            else
                Program.Evento = 0;
            dataGridView1.ClearSelection();
            P.Show();
            //}

        }

        private void btnEditer_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }
    }
}
