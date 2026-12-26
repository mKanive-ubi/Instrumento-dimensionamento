namespace EngenhariaHidraulicaESA
{
    partial class FactureDevis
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
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource3 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.EHeSA_BD1DataSet = new EngenhariaHidraulicaESA.EHeSA_BD1DataSet();
            this.RapportFactureDevisBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.RapportFactureDevisTableAdapter = new EngenhariaHidraulicaESA.EHeSA_BD1DataSetTableAdapters.RapportFactureDevisTableAdapter();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.devis1BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.devis1TableAdapter = new EngenhariaHidraulicaESA.EHeSA_BD1DataSetTableAdapters.Devis1TableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.EHeSA_BD1DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RapportFactureDevisBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.devis1BindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // reportViewer1
            // 
            this.reportViewer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            reportDataSource3.Name = "DataSet1";
            reportDataSource3.Value = this.RapportFactureDevisBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource3);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "EngenhariaHidraulicaESA.FacturaDevis.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(3, 94);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(781, 435);
            this.reportViewer1.TabIndex = 0;
            // 
            // EHeSA_BD1DataSet
            // 
            this.EHeSA_BD1DataSet.DataSetName = "EHeSA_BD1DataSet";
            this.EHeSA_BD1DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // RapportFactureDevisBindingSource
            // 
            this.RapportFactureDevisBindingSource.DataMember = "RapportFactureDevis";
            this.RapportFactureDevisBindingSource.DataSource = this.EHeSA_BD1DataSet;
            // 
            // RapportFactureDevisTableAdapter
            // 
            this.RapportFactureDevisTableAdapter.ClearBeforeFill = true;
            // 
            // comboBox1
            // 
            this.comboBox1.DataSource = this.devis1BindingSource;
            this.comboBox1.DisplayMember = "IDDevis";
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(13, 48);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(354, 21);
            this.comboBox1.TabIndex = 1;
            this.comboBox1.ValueMember = "IDDevis";
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // devis1BindingSource
            // 
            this.devis1BindingSource.DataMember = "Devis1";
            this.devis1BindingSource.DataSource = this.EHeSA_BD1DataSet;
            // 
            // devis1TableAdapter
            // 
            this.devis1TableAdapter.ClearBeforeFill = true;
            // 
            // FactureDevis
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(783, 541);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.reportViewer1);
            this.Name = "FactureDevis";
            this.Text = "FactureDevis";
            this.Load += new System.EventHandler(this.FactureDevis_Load);
            ((System.ComponentModel.ISupportInitialize)(this.EHeSA_BD1DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RapportFactureDevisBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.devis1BindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource RapportFactureDevisBindingSource;
        private EHeSA_BD1DataSet EHeSA_BD1DataSet;
        private EHeSA_BD1DataSetTableAdapters.RapportFactureDevisTableAdapter RapportFactureDevisTableAdapter;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.BindingSource devis1BindingSource;
        private EHeSA_BD1DataSetTableAdapters.Devis1TableAdapter devis1TableAdapter;
    }
}