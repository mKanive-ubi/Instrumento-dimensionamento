namespace EngenhariaHidraulicaESA
{
    partial class RechercheActiviteDevis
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
            this.btnCanceler = new System.Windows.Forms.Button();
            this.btnEditer = new System.Windows.Forms.Button();
            this.btnNouveau = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtRechercheActivite = new System.Windows.Forms.TextBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.btnPrintDevis = new System.Windows.Forms.Button();
            this.dS1 = new EngenhariaHidraulicaESA.DS1();
            this.typeActiviteBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.typeActiviteTableAdapter = new EngenhariaHidraulicaESA.DS1TableAdapters.TypeActiviteTableAdapter();
            this.dS = new EngenhariaHidraulicaESA.DS();
            this.typeActiviteBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.typeActiviteTableAdapter1 = new EngenhariaHidraulicaESA.DSTableAdapters.TypeActiviteTableAdapter();
            this.dS1BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.typeActiviteBindingSource2 = new System.Windows.Forms.BindingSource(this.components);
            this.idActivite = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descrition = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.typeactivite = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.prix = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.unite = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.obs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dS1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.typeActiviteBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.typeActiviteBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dS1BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.typeActiviteBindingSource2)).BeginInit();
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
            this.descrition,
            this.typeactivite,
            this.prix,
            this.unite,
            this.obs});
            this.dataGridView1.Location = new System.Drawing.Point(16, 42);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(913, 348);
            this.dataGridView1.TabIndex = 4;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            // 
            // btnCanceler
            // 
            this.btnCanceler.BackColor = System.Drawing.Color.Red;
            this.btnCanceler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCanceler.Location = new System.Drawing.Point(646, 398);
            this.btnCanceler.Margin = new System.Windows.Forms.Padding(4);
            this.btnCanceler.Name = "btnCanceler";
            this.btnCanceler.Size = new System.Drawing.Size(120, 41);
            this.btnCanceler.TabIndex = 7;
            this.btnCanceler.Text = "Canceler";
            this.btnCanceler.UseVisualStyleBackColor = false;
            this.btnCanceler.Click += new System.EventHandler(this.btnCanceler_Click);
            // 
            // btnEditer
            // 
            this.btnEditer.BackColor = System.Drawing.Color.Yellow;
            this.btnEditer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditer.Location = new System.Drawing.Point(518, 398);
            this.btnEditer.Margin = new System.Windows.Forms.Padding(4);
            this.btnEditer.Name = "btnEditer";
            this.btnEditer.Size = new System.Drawing.Size(120, 41);
            this.btnEditer.TabIndex = 8;
            this.btnEditer.Text = "Editer";
            this.btnEditer.UseVisualStyleBackColor = false;
            this.btnEditer.Click += new System.EventHandler(this.btnEditer_Click);
            // 
            // btnNouveau
            // 
            this.btnNouveau.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnNouveau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNouveau.Location = new System.Drawing.Point(390, 398);
            this.btnNouveau.Margin = new System.Windows.Forms.Padding(4);
            this.btnNouveau.Name = "btnNouveau";
            this.btnNouveau.Size = new System.Drawing.Size(120, 41);
            this.btnNouveau.TabIndex = 9;
            this.btnNouveau.Text = "Nouveau";
            this.btnNouveau.UseVisualStyleBackColor = false;
            this.btnNouveau.Click += new System.EventHandler(this.btnNouveau_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 11);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(273, 17);
            this.label1.TabIndex = 6;
            this.label1.Text = "Rechercher par Designation ou Par Unité:";
            // 
            // txtRechercheActivite
            // 
            this.txtRechercheActivite.Location = new System.Drawing.Point(303, 10);
            this.txtRechercheActivite.Margin = new System.Windows.Forms.Padding(4);
            this.txtRechercheActivite.Name = "txtRechercheActivite";
            this.txtRechercheActivite.Size = new System.Drawing.Size(625, 22);
            this.txtRechercheActivite.TabIndex = 5;
            this.txtRechercheActivite.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtRechercheActivite_KeyPress);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // btnPrintDevis
            // 
            this.btnPrintDevis.BackColor = System.Drawing.Color.LawnGreen;
            this.btnPrintDevis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrintDevis.Location = new System.Drawing.Point(774, 398);
            this.btnPrintDevis.Margin = new System.Windows.Forms.Padding(4);
            this.btnPrintDevis.Name = "btnPrintDevis";
            this.btnPrintDevis.Size = new System.Drawing.Size(120, 41);
            this.btnPrintDevis.TabIndex = 9;
            this.btnPrintDevis.Text = "Print Dévis";
            this.btnPrintDevis.UseVisualStyleBackColor = false;
            this.btnPrintDevis.Click += new System.EventHandler(this.btnPrintDevis_Click);
            // 
            // dS1
            // 
            this.dS1.DataSetName = "DS1";
            this.dS1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // typeActiviteBindingSource
            // 
            this.typeActiviteBindingSource.DataMember = "TypeActivite";
            this.typeActiviteBindingSource.DataSource = this.dS1;
            // 
            // typeActiviteTableAdapter
            // 
            this.typeActiviteTableAdapter.ClearBeforeFill = true;
            // 
            // dS
            // 
            this.dS.DataSetName = "DS";
            this.dS.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // typeActiviteBindingSource1
            // 
            this.typeActiviteBindingSource1.DataMember = "TypeActivite";
            this.typeActiviteBindingSource1.DataSource = this.dS;
            // 
            // typeActiviteTableAdapter1
            // 
            this.typeActiviteTableAdapter1.ClearBeforeFill = true;
            // 
            // dS1BindingSource
            // 
            this.dS1BindingSource.DataSource = this.dS1;
            this.dS1BindingSource.Position = 0;
            // 
            // typeActiviteBindingSource2
            // 
            this.typeActiviteBindingSource2.DataMember = "TypeActivite";
            this.typeActiviteBindingSource2.DataSource = this.dS1;
            // 
            // idActivite
            // 
            this.idActivite.HeaderText = "ID ACTIVITÉ";
            this.idActivite.Name = "idActivite";
            this.idActivite.ReadOnly = true;
            this.idActivite.Width = 60;
            // 
            // descrition
            // 
            this.descrition.HeaderText = "DESCRIPTION";
            this.descrition.Name = "descrition";
            this.descrition.ReadOnly = true;
            this.descrition.Width = 400;
            // 
            // typeactivite
            // 
            this.typeactivite.HeaderText = "TYPE";
            this.typeactivite.Name = "typeactivite";
            this.typeactivite.ReadOnly = true;
            this.typeactivite.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.typeactivite.Visible = false;
            this.typeactivite.Width = 250;
            // 
            // prix
            // 
            this.prix.HeaderText = "PRIX";
            this.prix.Name = "prix";
            this.prix.ReadOnly = true;
            // 
            // unite
            // 
            this.unite.HeaderText = "UNITÉ";
            this.unite.Name = "unite";
            this.unite.ReadOnly = true;
            // 
            // obs
            // 
            this.obs.HeaderText = "OBSERVATION";
            this.obs.Name = "obs";
            this.obs.ReadOnly = true;
            this.obs.Visible = false;
            // 
            // RechercheActiviteDevis
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(932, 443);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnCanceler);
            this.Controls.Add(this.btnEditer);
            this.Controls.Add(this.btnPrintDevis);
            this.Controls.Add(this.btnNouveau);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtRechercheActivite);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "RechercheActiviteDevis";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RechercheActiviteDevis";
            this.Load += new System.EventHandler(this.RechercheActiviteDevis_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dS1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.typeActiviteBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.typeActiviteBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dS1BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.typeActiviteBindingSource2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnCanceler;
        private System.Windows.Forms.Button btnEditer;
        private System.Windows.Forms.Button btnNouveau;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtRechercheActivite;
        public System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button btnPrintDevis;
        private DS1 dS1;
        private System.Windows.Forms.BindingSource typeActiviteBindingSource;
        private DS1TableAdapters.TypeActiviteTableAdapter typeActiviteTableAdapter;
        private DS dS;
        private System.Windows.Forms.BindingSource typeActiviteBindingSource1;
        private DSTableAdapters.TypeActiviteTableAdapter typeActiviteTableAdapter1;
        private System.Windows.Forms.BindingSource typeActiviteBindingSource2;
        private System.Windows.Forms.BindingSource dS1BindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn idActivite;
        private System.Windows.Forms.DataGridViewTextBoxColumn descrition;
        private System.Windows.Forms.DataGridViewTextBoxColumn typeactivite;
        private System.Windows.Forms.DataGridViewTextBoxColumn prix;
        private System.Windows.Forms.DataGridViewTextBoxColumn unite;
        private System.Windows.Forms.DataGridViewTextBoxColumn obs;
    }
}