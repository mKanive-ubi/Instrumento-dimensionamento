namespace EngenhariaHidraulicaESA
{
    partial class frmConsDevis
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
            this.eHeSA_BD1DataSet = new EngenhariaHidraulicaESA.EHeSA_BD1DataSet();
            this.rapportFactureDevisBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.rapportFactureDevisTableAdapter = new EngenhariaHidraulicaESA.EHeSA_BD1DataSetTableAdapters.RapportFactureDevisTableAdapter();
            this.tableAdapterManager = new EngenhariaHidraulicaESA.EHeSA_BD1DataSetTableAdapters.TableAdapterManager();
            this.fillIdDevisToolStrip = new System.Windows.Forms.ToolStrip();
            this.iDDevisToolStripLabel = new System.Windows.Forms.ToolStripLabel();
            this.iDDevisToolStripTextBox = new System.Windows.Forms.ToolStripTextBox();
            this.fillIdDevisToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.rapportFactureDevisDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.crystalReportViewer1 = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.cryRapportFactureDevis1 = new EngenhariaHidraulicaESA.cryRapportFactureDevis();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.eHeSA_BD1DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rapportFactureDevisBindingSource)).BeginInit();
            this.fillIdDevisToolStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rapportFactureDevisDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // eHeSA_BD1DataSet
            // 
            this.eHeSA_BD1DataSet.DataSetName = "EHeSA_BD1DataSet";
            this.eHeSA_BD1DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // rapportFactureDevisBindingSource
            // 
            this.rapportFactureDevisBindingSource.DataMember = "RapportFactureDevis";
            this.rapportFactureDevisBindingSource.DataSource = this.eHeSA_BD1DataSet;
            // 
            // rapportFactureDevisTableAdapter
            // 
            this.rapportFactureDevisTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.ActiviteDevisTableAdapter = null;
            this.tableAdapterManager.ActiviteTableAdapter = null;
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.CompteurTableAdapter = null;
            this.tableAdapterManager.Connection = null;
            this.tableAdapterManager.DegrilleurTableAdapter = null;
            this.tableAdapterManager.DetailleActiviteTableAdapter = null;
            this.tableAdapterManager.Devis1TableAdapter = null;
            this.tableAdapterManager.DevisDetailleTableAdapter = null;
            this.tableAdapterManager.DevisTableAdapter = null;
            this.tableAdapterManager.DistributeurTableAdapter = null;
            this.tableAdapterManager.FiltreTableAdapter = null;
            this.tableAdapterManager.FonctionnaireTableAdapter = null;
            this.tableAdapterManager.FonctionTableAdapter = null;
            this.tableAdapterManager.NoueInfiltrationTableAdapter = null;
            this.tableAdapterManager.RegardArriveTableAdapter = null;
            this.tableAdapterManager.RegardRepartionTableAdapter = null;
            this.tableAdapterManager.TuyauTableAdapter = null;
            this.tableAdapterManager.TypeActiviteTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = EngenhariaHidraulicaESA.EHeSA_BD1DataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.UtilisateurTableAdapter = null;
            // 
            // fillIdDevisToolStrip
            // 
            this.fillIdDevisToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.iDDevisToolStripLabel,
            this.iDDevisToolStripTextBox,
            this.fillIdDevisToolStripButton});
            this.fillIdDevisToolStrip.Location = new System.Drawing.Point(0, 0);
            this.fillIdDevisToolStrip.Name = "fillIdDevisToolStrip";
            this.fillIdDevisToolStrip.Size = new System.Drawing.Size(1368, 27);
            this.fillIdDevisToolStrip.TabIndex = 1;
            this.fillIdDevisToolStrip.Text = "fillIdDevisToolStrip";
            // 
            // iDDevisToolStripLabel
            // 
            this.iDDevisToolStripLabel.Name = "iDDevisToolStripLabel";
            this.iDDevisToolStripLabel.Size = new System.Drawing.Size(109, 24);
            this.iDDevisToolStripLabel.Text = "Tapez ID Devis:";
            // 
            // iDDevisToolStripTextBox
            // 
            this.iDDevisToolStripTextBox.Name = "iDDevisToolStripTextBox";
            this.iDDevisToolStripTextBox.Size = new System.Drawing.Size(100, 27);
            // 
            // fillIdDevisToolStripButton
            // 
            this.fillIdDevisToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.fillIdDevisToolStripButton.Name = "fillIdDevisToolStripButton";
            this.fillIdDevisToolStripButton.Size = new System.Drawing.Size(86, 24);
            this.fillIdDevisToolStripButton.Text = "Rechercher";
            this.fillIdDevisToolStripButton.Click += new System.EventHandler(this.fillIdDevisToolStripButton_Click);
            // 
            // rapportFactureDevisDataGridView
            // 
            this.rapportFactureDevisDataGridView.AllowUserToAddRows = false;
            this.rapportFactureDevisDataGridView.AllowUserToDeleteRows = false;
            this.rapportFactureDevisDataGridView.AllowUserToOrderColumns = true;
            this.rapportFactureDevisDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rapportFactureDevisDataGridView.AutoGenerateColumns = false;
            this.rapportFactureDevisDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.rapportFactureDevisDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewTextBoxColumn8,
            this.dataGridViewTextBoxColumn9});
            this.rapportFactureDevisDataGridView.DataSource = this.rapportFactureDevisBindingSource;
            this.rapportFactureDevisDataGridView.Location = new System.Drawing.Point(0, 30);
            this.rapportFactureDevisDataGridView.Name = "rapportFactureDevisDataGridView";
            this.rapportFactureDevisDataGridView.ReadOnly = true;
            this.rapportFactureDevisDataGridView.RowTemplate.Height = 24;
            this.rapportFactureDevisDataGridView.Size = new System.Drawing.Size(1368, 290);
            this.rapportFactureDevisDataGridView.TabIndex = 2;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "IDDevis";
            this.dataGridViewTextBoxColumn1.HeaderText = "IDDevis";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Visible = false;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Date";
            this.dataGridViewTextBoxColumn2.HeaderText = "Date";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.Width = 120;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "IDTYPEACTIVITE";
            this.dataGridViewTextBoxColumn3.HeaderText = "IDTYPEACTIVITE";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.Visible = false;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "TYPEACTIVITE";
            this.dataGridViewTextBoxColumn4.HeaderText = "TYPE ACTIVITE";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            this.dataGridViewTextBoxColumn4.Width = 400;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "IDACTIVITE";
            this.dataGridViewTextBoxColumn5.HeaderText = "IDACTIVITE";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            this.dataGridViewTextBoxColumn5.Visible = false;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "ACTIVITE";
            this.dataGridViewTextBoxColumn6.HeaderText = "ACTIVITE";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.ReadOnly = true;
            this.dataGridViewTextBoxColumn6.Width = 400;
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "PRIXUNITAIRE";
            this.dataGridViewTextBoxColumn7.HeaderText = "PRIX UNITAIRE";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.ReadOnly = true;
            this.dataGridViewTextBoxColumn7.Width = 150;
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.DataPropertyName = "QUANTITE";
            this.dataGridViewTextBoxColumn8.HeaderText = "QUANTITE";
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.DataPropertyName = "TOTAL";
            this.dataGridViewTextBoxColumn9.HeaderText = "TOTAL";
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            this.dataGridViewTextBoxColumn9.ReadOnly = true;
            this.dataGridViewTextBoxColumn9.Width = 200;
            // 
            // crystalReportViewer1
            // 
            this.crystalReportViewer1.ActiveViewIndex = 0;
            this.crystalReportViewer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.crystalReportViewer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crystalReportViewer1.Cursor = System.Windows.Forms.Cursors.Default;
            this.crystalReportViewer1.Location = new System.Drawing.Point(0, 366);
            this.crystalReportViewer1.Name = "crystalReportViewer1";
            this.crystalReportViewer1.ReportSource = this.cryRapportFactureDevis1;
            this.crystalReportViewer1.Size = new System.Drawing.Size(1368, 369);
            this.crystalReportViewer1.TabIndex = 3;
            // 
            // button1
            // 
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Location = new System.Drawing.Point(12, 327);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(128, 33);
            this.button1.TabIndex = 4;
            this.button1.Text = "Print";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // frmConsDevis
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(1368, 747);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.crystalReportViewer1);
            this.Controls.Add(this.rapportFactureDevisDataGridView);
            this.Controls.Add(this.fillIdDevisToolStrip);
            this.MaximizeBox = false;
            this.Name = "frmConsDevis";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = ".:. Consuter Devis .:.";
            ((System.ComponentModel.ISupportInitialize)(this.eHeSA_BD1DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rapportFactureDevisBindingSource)).EndInit();
            this.fillIdDevisToolStrip.ResumeLayout(false);
            this.fillIdDevisToolStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rapportFactureDevisDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private EHeSA_BD1DataSet eHeSA_BD1DataSet;
        private System.Windows.Forms.BindingSource rapportFactureDevisBindingSource;
        private EHeSA_BD1DataSetTableAdapters.RapportFactureDevisTableAdapter rapportFactureDevisTableAdapter;
        private EHeSA_BD1DataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.ToolStrip fillIdDevisToolStrip;
        private System.Windows.Forms.ToolStripLabel iDDevisToolStripLabel;
        private System.Windows.Forms.ToolStripTextBox iDDevisToolStripTextBox;
        private System.Windows.Forms.ToolStripButton fillIdDevisToolStripButton;
        private System.Windows.Forms.DataGridView rapportFactureDevisDataGridView;
        private CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReportViewer1;
        private cryRapportFactureDevis cryRapportFactureDevis1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
    }
}