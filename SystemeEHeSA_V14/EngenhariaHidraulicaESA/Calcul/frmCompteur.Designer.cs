namespace EngenhariaHidraulicaESA
{
    partial class frmCompteur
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
            System.Windows.Forms.Label idCompteurLabel;
            System.Windows.Forms.Label idDegrilleurLabel;
            System.Windows.Forms.Label tipoCompteurLabel;
            System.Windows.Forms.Label idFiltreLabel;
            System.Windows.Forms.Label datePrelevementLabel;
            System.Windows.Forms.Label heurePrelevementLabel;
            System.Windows.Forms.Label volumeLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCompteur));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.compteurBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.compteurBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dS = new EngenhariaHidraulicaESA.DS();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.compteurBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.idCompteurTextBox = new System.Windows.Forms.TextBox();
            this.idDegrilleurComboBox = new System.Windows.Forms.ComboBox();
            this.tipoCompteurComboBox = new System.Windows.Forms.ComboBox();
            this.idFiltreComboBox = new System.Windows.Forms.ComboBox();
            this.datePrelevementDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.heurePrelevementDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.volumeTextBox = new System.Windows.Forms.TextBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.compteurTableAdapter = new EngenhariaHidraulicaESA.DSTableAdapters.CompteurTableAdapter();
            this.tableAdapterManager = new EngenhariaHidraulicaESA.DSTableAdapters.TableAdapterManager();
            idCompteurLabel = new System.Windows.Forms.Label();
            idDegrilleurLabel = new System.Windows.Forms.Label();
            tipoCompteurLabel = new System.Windows.Forms.Label();
            idFiltreLabel = new System.Windows.Forms.Label();
            datePrelevementLabel = new System.Windows.Forms.Label();
            heurePrelevementLabel = new System.Windows.Forms.Label();
            volumeLabel = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.compteurBindingNavigator)).BeginInit();
            this.compteurBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.compteurBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dS)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // idCompteurLabel
            // 
            idCompteurLabel.AutoSize = true;
            idCompteurLabel.Location = new System.Drawing.Point(90, 50);
            idCompteurLabel.Name = "idCompteurLabel";
            idCompteurLabel.Size = new System.Drawing.Size(21, 13);
            idCompteurLabel.TabIndex = 0;
            idCompteurLabel.Text = "ID:";
            // 
            // idDegrilleurLabel
            // 
            idDegrilleurLabel.AutoSize = true;
            idDegrilleurLabel.Location = new System.Drawing.Point(57, 76);
            idDegrilleurLabel.Name = "idDegrilleurLabel";
            idDegrilleurLabel.Size = new System.Drawing.Size(54, 13);
            idDegrilleurLabel.TabIndex = 2;
            idDegrilleurLabel.Text = "Degrilleur:";
            // 
            // tipoCompteurLabel
            // 
            tipoCompteurLabel.AutoSize = true;
            tipoCompteurLabel.Location = new System.Drawing.Point(29, 103);
            tipoCompteurLabel.Name = "tipoCompteurLabel";
            tipoCompteurLabel.Size = new System.Drawing.Size(82, 13);
            tipoCompteurLabel.TabIndex = 4;
            tipoCompteurLabel.Text = "Type Compteur:";
            // 
            // idFiltreLabel
            // 
            idFiltreLabel.AutoSize = true;
            idFiltreLabel.Location = new System.Drawing.Point(79, 130);
            idFiltreLabel.Name = "idFiltreLabel";
            idFiltreLabel.Size = new System.Drawing.Size(32, 13);
            idFiltreLabel.TabIndex = 6;
            idFiltreLabel.Text = "Filtre:";
            // 
            // datePrelevementLabel
            // 
            datePrelevementLabel.AutoSize = true;
            datePrelevementLabel.Location = new System.Drawing.Point(16, 159);
            datePrelevementLabel.Name = "datePrelevementLabel";
            datePrelevementLabel.Size = new System.Drawing.Size(95, 13);
            datePrelevementLabel.TabIndex = 8;
            datePrelevementLabel.Text = "Date Prelevement:";
            // 
            // heurePrelevementLabel
            // 
            heurePrelevementLabel.AutoSize = true;
            heurePrelevementLabel.Location = new System.Drawing.Point(212, 159);
            heurePrelevementLabel.Name = "heurePrelevementLabel";
            heurePrelevementLabel.Size = new System.Drawing.Size(39, 13);
            heurePrelevementLabel.TabIndex = 10;
            heurePrelevementLabel.Text = "Heure:";
            // 
            // volumeLabel
            // 
            volumeLabel.AutoSize = true;
            volumeLabel.Location = new System.Drawing.Point(66, 187);
            volumeLabel.Name = "volumeLabel";
            volumeLabel.Size = new System.Drawing.Size(45, 13);
            volumeLabel.TabIndex = 12;
            volumeLabel.Text = "Volume:";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(3, 1);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(520, 267);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.compteurBindingNavigator);
            this.tabPage1.Controls.Add(idCompteurLabel);
            this.tabPage1.Controls.Add(this.idCompteurTextBox);
            this.tabPage1.Controls.Add(idDegrilleurLabel);
            this.tabPage1.Controls.Add(this.idDegrilleurComboBox);
            this.tabPage1.Controls.Add(tipoCompteurLabel);
            this.tabPage1.Controls.Add(this.tipoCompteurComboBox);
            this.tabPage1.Controls.Add(idFiltreLabel);
            this.tabPage1.Controls.Add(this.idFiltreComboBox);
            this.tabPage1.Controls.Add(datePrelevementLabel);
            this.tabPage1.Controls.Add(this.datePrelevementDateTimePicker);
            this.tabPage1.Controls.Add(heurePrelevementLabel);
            this.tabPage1.Controls.Add(this.heurePrelevementDateTimePicker);
            this.tabPage1.Controls.Add(volumeLabel);
            this.tabPage1.Controls.Add(this.volumeTextBox);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(512, 241);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Données";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // compteurBindingNavigator
            // 
            this.compteurBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.compteurBindingNavigator.BindingSource = this.compteurBindingSource;
            this.compteurBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.compteurBindingNavigator.CountItemFormat = "de {0}";
            this.compteurBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.compteurBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2,
            this.bindingNavigatorAddNewItem,
            this.bindingNavigatorDeleteItem,
            this.compteurBindingNavigatorSaveItem});
            this.compteurBindingNavigator.Location = new System.Drawing.Point(3, 3);
            this.compteurBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.compteurBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.compteurBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.compteurBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.compteurBindingNavigator.Name = "compteurBindingNavigator";
            this.compteurBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.compteurBindingNavigator.Size = new System.Drawing.Size(506, 25);
            this.compteurBindingNavigator.TabIndex = 14;
            this.compteurBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorAddNewItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorAddNewItem.Image")));
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorAddNewItem.Text = "Add new";
            this.bindingNavigatorAddNewItem.ToolTipText = "Nouvelle Donnée";
            // 
            // compteurBindingSource
            // 
            this.compteurBindingSource.DataMember = "Compteur";
            this.compteurBindingSource.DataSource = this.dS;
            // 
            // dS
            // 
            this.dS.DataSetName = "DS";
            this.dS.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(37, 22);
            this.bindingNavigatorCountItem.Text = "de {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Total number of items";
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorDeleteItem.Text = "Delete";
            this.bindingNavigatorDeleteItem.ToolTipText = "Eliminer";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveFirstItem.Text = "Move first";
            this.bindingNavigatorMoveFirstItem.ToolTipText = "Prémier";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMovePreviousItem.Text = "Move previous";
            this.bindingNavigatorMovePreviousItem.ToolTipText = "Anterieur";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Position";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 23);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Position Actual";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator1";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveNextItem.Text = "Move next";
            this.bindingNavigatorMoveNextItem.ToolTipText = "Suivant";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveLastItem.Text = "Move last";
            this.bindingNavigatorMoveLastItem.ToolTipText = "Dernier";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator2";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // compteurBindingNavigatorSaveItem
            // 
            this.compteurBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.compteurBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("compteurBindingNavigatorSaveItem.Image")));
            this.compteurBindingNavigatorSaveItem.Name = "compteurBindingNavigatorSaveItem";
            this.compteurBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 22);
            this.compteurBindingNavigatorSaveItem.Text = "Save Data";
            this.compteurBindingNavigatorSaveItem.ToolTipText = "Guarder";
            // 
            // idCompteurTextBox
            // 
            this.idCompteurTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.compteurBindingSource, "idCompteur", true));
            this.idCompteurTextBox.Location = new System.Drawing.Point(114, 47);
            this.idCompteurTextBox.Name = "idCompteurTextBox";
            this.idCompteurTextBox.Size = new System.Drawing.Size(212, 20);
            this.idCompteurTextBox.TabIndex = 1;
            // 
            // idDegrilleurComboBox
            // 
            this.idDegrilleurComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.compteurBindingSource, "idDegrilleur", true));
            this.idDegrilleurComboBox.FormattingEnabled = true;
            this.idDegrilleurComboBox.Location = new System.Drawing.Point(114, 73);
            this.idDegrilleurComboBox.Name = "idDegrilleurComboBox";
            this.idDegrilleurComboBox.Size = new System.Drawing.Size(212, 21);
            this.idDegrilleurComboBox.TabIndex = 3;
            // 
            // tipoCompteurComboBox
            // 
            this.tipoCompteurComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.compteurBindingSource, "tipoCompteur", true));
            this.tipoCompteurComboBox.FormattingEnabled = true;
            this.tipoCompteurComboBox.Location = new System.Drawing.Point(114, 100);
            this.tipoCompteurComboBox.Name = "tipoCompteurComboBox";
            this.tipoCompteurComboBox.Size = new System.Drawing.Size(212, 21);
            this.tipoCompteurComboBox.TabIndex = 5;
            // 
            // idFiltreComboBox
            // 
            this.idFiltreComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.compteurBindingSource, "idFiltre", true));
            this.idFiltreComboBox.FormattingEnabled = true;
            this.idFiltreComboBox.Location = new System.Drawing.Point(114, 127);
            this.idFiltreComboBox.Name = "idFiltreComboBox";
            this.idFiltreComboBox.Size = new System.Drawing.Size(212, 21);
            this.idFiltreComboBox.TabIndex = 7;
            // 
            // datePrelevementDateTimePicker
            // 
            this.datePrelevementDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.compteurBindingSource, "datePrelevement", true));
            this.datePrelevementDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.datePrelevementDateTimePicker.Location = new System.Drawing.Point(114, 155);
            this.datePrelevementDateTimePicker.Name = "datePrelevementDateTimePicker";
            this.datePrelevementDateTimePicker.Size = new System.Drawing.Size(83, 20);
            this.datePrelevementDateTimePicker.TabIndex = 9;
            // 
            // heurePrelevementDateTimePicker
            // 
            this.heurePrelevementDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.compteurBindingSource, "heurePrelevement", true));
            this.heurePrelevementDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.heurePrelevementDateTimePicker.Location = new System.Drawing.Point(257, 155);
            this.heurePrelevementDateTimePicker.Name = "heurePrelevementDateTimePicker";
            this.heurePrelevementDateTimePicker.ShowUpDown = true;
            this.heurePrelevementDateTimePicker.Size = new System.Drawing.Size(69, 20);
            this.heurePrelevementDateTimePicker.TabIndex = 11;
            // 
            // volumeTextBox
            // 
            this.volumeTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.compteurBindingSource, "volume", true));
            this.volumeTextBox.Location = new System.Drawing.Point(114, 184);
            this.volumeTextBox.Name = "volumeTextBox";
            this.volumeTextBox.Size = new System.Drawing.Size(212, 20);
            this.volumeTextBox.TabIndex = 13;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.chart1);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(512, 241);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Consulter Grafique";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // chart1
            // 
            chartArea1.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea1);
            this.chart1.DataSource = this.compteurBindingSource;
            legend1.Name = "Legend1";
            this.chart1.Legends.Add(legend1);
            this.chart1.Location = new System.Drawing.Point(0, 6);
            this.chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            series1.XValueMember = "datePrelevement";
            series1.YValueMembers = "volume";
            this.chart1.Series.Add(series1);
            this.chart1.Size = new System.Drawing.Size(504, 232);
            this.chart1.TabIndex = 0;
            this.chart1.Text = "chart1";
            // 
            // compteurTableAdapter
            // 
            this.compteurTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.CompteurTableAdapter = this.compteurTableAdapter;
            this.tableAdapterManager.DegrilleurTableAdapter = null;
            this.tableAdapterManager.DistributeurTableAdapter = null;
            this.tableAdapterManager.FiltreTableAdapter = null;
            this.tableAdapterManager.NoueInfiltrationTableAdapter = null;
            this.tableAdapterManager.RegardArriveTableAdapter = null;
            this.tableAdapterManager.RegardRepartionTableAdapter = null;
            this.tableAdapterManager.TuyauTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = EngenhariaHidraulicaESA.DSTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // frmCompteur
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(523, 270);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmCompteur";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = ".:. COMPTEUR .:.";
            this.Load += new System.EventHandler(this.frmCompteur_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.compteurBindingNavigator)).EndInit();
            this.compteurBindingNavigator.ResumeLayout(false);
            this.compteurBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.compteurBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dS)).EndInit();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private DS dS;
        private System.Windows.Forms.BindingSource compteurBindingSource;
        private DSTableAdapters.CompteurTableAdapter compteurTableAdapter;
        private DSTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator compteurBindingNavigator;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton compteurBindingNavigatorSaveItem;
        private System.Windows.Forms.TextBox idCompteurTextBox;
        private System.Windows.Forms.ComboBox idDegrilleurComboBox;
        private System.Windows.Forms.ComboBox tipoCompteurComboBox;
        private System.Windows.Forms.ComboBox idFiltreComboBox;
        private System.Windows.Forms.DateTimePicker datePrelevementDateTimePicker;
        private System.Windows.Forms.DateTimePicker heurePrelevementDateTimePicker;
        private System.Windows.Forms.TextBox volumeTextBox;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
    }
}