namespace EngenhariaHidraulicaESA
{
    partial class frmFacruraDevis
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.crystalReportViewer1 = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.cryRapportFactureDevis1 = new EngenhariaHidraulicaESA.cryRapportFactureDevis();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.devis1BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.eHeSA_BD1DataSet = new EngenhariaHidraulicaESA.EHeSA_BD1DataSet();
            this.devis1TableAdapter = new EngenhariaHidraulicaESA.EHeSA_BD1DataSetTableAdapters.Devis1TableAdapter();
            this.eHeSABD1DataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.devis1BindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.devis1BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.eHeSA_BD1DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.eHeSABD1DataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.devis1BindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.crystalReportViewer1);
            this.panel1.Location = new System.Drawing.Point(1, 66);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1234, 610);
            this.panel1.TabIndex = 0;
            // 
            // crystalReportViewer1
            // 
            this.crystalReportViewer1.ActiveViewIndex = 0;
            this.crystalReportViewer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crystalReportViewer1.Cursor = System.Windows.Forms.Cursors.Default;
            this.crystalReportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crystalReportViewer1.Location = new System.Drawing.Point(0, 0);
            this.crystalReportViewer1.Margin = new System.Windows.Forms.Padding(4);
            this.crystalReportViewer1.Name = "crystalReportViewer1";
            this.crystalReportViewer1.ReportSource = this.cryRapportFactureDevis1;
            this.crystalReportViewer1.Size = new System.Drawing.Size(1234, 610);
            this.crystalReportViewer1.TabIndex = 0;
            this.crystalReportViewer1.ToolPanelWidth = 267;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(529, 18);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(147, 28);
            this.button1.TabIndex = 1;
            this.button1.Text = "Consultez";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(38, 24);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(149, 17);
            this.label1.TabIndex = 2;
            this.label1.Text = "Selectionnez ID Dévis:";
            // 
            // comboBox1
            // 
            this.comboBox1.DataSource = this.devis1BindingSource1;
            this.comboBox1.DisplayMember = "IDDevis";
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(195, 21);
            this.comboBox1.Margin = new System.Windows.Forms.Padding(4);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(305, 24);
            this.comboBox1.TabIndex = 3;
            this.comboBox1.ValueMember = "IDDevis";
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // devis1BindingSource
            // 
            this.devis1BindingSource.DataMember = "Devis1";
            this.devis1BindingSource.DataSource = this.eHeSA_BD1DataSet;
            // 
            // eHeSA_BD1DataSet
            // 
            this.eHeSA_BD1DataSet.DataSetName = "EHeSA_BD1DataSet";
            this.eHeSA_BD1DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // devis1TableAdapter
            // 
            this.devis1TableAdapter.ClearBeforeFill = true;
            // 
            // eHeSABD1DataSetBindingSource
            // 
            this.eHeSABD1DataSetBindingSource.DataSource = this.eHeSA_BD1DataSet;
            this.eHeSABD1DataSetBindingSource.Position = 0;
            // 
            // devis1BindingSource1
            // 
            this.devis1BindingSource1.DataMember = "Devis1";
            this.devis1BindingSource1.DataSource = this.eHeSA_BD1DataSet;
            // 
            // frmFacruraDevis
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1236, 678);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmFacruraDevis";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = ".:. Facrura Dévis .:.";
            this.Load += new System.EventHandler(this.frmFacruraDevis_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.devis1BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.eHeSA_BD1DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.eHeSABD1DataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.devis1BindingSource1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBox1;
        private EHeSA_BD1DataSet eHeSA_BD1DataSet;
        private System.Windows.Forms.BindingSource devis1BindingSource;
        private EHeSA_BD1DataSetTableAdapters.Devis1TableAdapter devis1TableAdapter;
        private CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReportViewer1;
        private cryRapportFactureDevis cryRapportFactureDevis1;
        private System.Windows.Forms.BindingSource devis1BindingSource1;
        private System.Windows.Forms.BindingSource eHeSABD1DataSetBindingSource;
    }
}