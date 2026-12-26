namespace EngenhariaHidraulicaESA
{
    partial class frmRechercheActivite
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.idActivite = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idTypeactivite = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.activite = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.unite = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtRechercheActivite = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnNouveau = new System.Windows.Forms.Button();
            this.btnEditer = new System.Windows.Forms.Button();
            this.btnCanceler = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idActivite,
            this.idTypeactivite,
            this.activite,
            this.unite});
            this.dataGridView1.Location = new System.Drawing.Point(2, 38);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(685, 283);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            // 
            // idActivite
            // 
            this.idActivite.HeaderText = "ID ACTIVITÉ";
            this.idActivite.Name = "idActivite";
            this.idActivite.ReadOnly = true;
            this.idActivite.Width = 70;
            // 
            // idTypeactivite
            // 
            this.idTypeactivite.HeaderText = "TYPE ACTIVITÉ";
            this.idTypeactivite.Name = "idTypeactivite";
            this.idTypeactivite.ReadOnly = true;
            this.idTypeactivite.Width = 250;
            // 
            // activite
            // 
            this.activite.HeaderText = "ACTIVITÉ";
            this.activite.Name = "activite";
            this.activite.ReadOnly = true;
            this.activite.Width = 250;
            // 
            // unite
            // 
            this.unite.HeaderText = "UNITÉ";
            this.unite.Name = "unite";
            this.unite.ReadOnly = true;
            this.unite.Width = 70;
            // 
            // txtRechercheActivite
            // 
            this.txtRechercheActivite.Location = new System.Drawing.Point(217, 12);
            this.txtRechercheActivite.Name = "txtRechercheActivite";
            this.txtRechercheActivite.Size = new System.Drawing.Size(470, 20);
            this.txtRechercheActivite.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(2, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(205, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Rechercher par Designation ou Par Unité:";
            // 
            // btnNouveau
            // 
            this.btnNouveau.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnNouveau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNouveau.Location = new System.Drawing.Point(383, 327);
            this.btnNouveau.Name = "btnNouveau";
            this.btnNouveau.Size = new System.Drawing.Size(90, 33);
            this.btnNouveau.TabIndex = 3;
            this.btnNouveau.Text = "Nouveau";
            this.btnNouveau.UseVisualStyleBackColor = false;
            this.btnNouveau.Click += new System.EventHandler(this.btnNouveau_Click);
            // 
            // btnEditer
            // 
            this.btnEditer.BackColor = System.Drawing.Color.Yellow;
            this.btnEditer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditer.Location = new System.Drawing.Point(491, 327);
            this.btnEditer.Name = "btnEditer";
            this.btnEditer.Size = new System.Drawing.Size(90, 33);
            this.btnEditer.TabIndex = 3;
            this.btnEditer.Text = "Editer";
            this.btnEditer.UseVisualStyleBackColor = false;
            this.btnEditer.Click += new System.EventHandler(this.btnEditer_Click);
            // 
            // btnCanceler
            // 
            this.btnCanceler.BackColor = System.Drawing.Color.Red;
            this.btnCanceler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCanceler.Location = new System.Drawing.Point(597, 327);
            this.btnCanceler.Name = "btnCanceler";
            this.btnCanceler.Size = new System.Drawing.Size(90, 33);
            this.btnCanceler.TabIndex = 3;
            this.btnCanceler.Text = "Canceler";
            this.btnCanceler.UseVisualStyleBackColor = false;
            // 
            // frmRechercheActivite
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(689, 365);
            this.Controls.Add(this.btnCanceler);
            this.Controls.Add(this.btnEditer);
            this.Controls.Add(this.btnNouveau);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtRechercheActivite);
            this.Controls.Add(this.dataGridView1);
            this.MaximizeBox = false;
            this.Name = "frmRechercheActivite";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = ".:. Recherche Activité .:.";
            this.Load += new System.EventHandler(this.frmRechercheActivite_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn idActivite;
        private System.Windows.Forms.DataGridViewTextBoxColumn idTypeactivite;
        private System.Windows.Forms.DataGridViewTextBoxColumn activite;
        private System.Windows.Forms.DataGridViewTextBoxColumn unite;
        private System.Windows.Forms.TextBox txtRechercheActivite;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnNouveau;
        private System.Windows.Forms.Button btnEditer;
        private System.Windows.Forms.Button btnCanceler;
        public System.Windows.Forms.Timer timer1;
    }
}