namespace EngenhariaHidraulicaESA
{
    partial class frmActiviteDevis1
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
            System.Windows.Forms.Label iDActiviteDevisLabel;
            System.Windows.Forms.Label descritionLabel;
            System.Windows.Forms.Label iDTypeActiviteLabel;
            System.Windows.Forms.Label prixLabel;
            System.Windows.Forms.Label notesLabel;
            System.Windows.Forms.Label uniteLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmActiviteDevis1));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.eHeSA_BD1DataSet = new EngenhariaHidraulicaESA.EHeSA_BD1DataSet();
            this.activiteDevisBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.activiteDevisTableAdapter = new EngenhariaHidraulicaESA.EHeSA_BD1DataSetTableAdapters.ActiviteDevisTableAdapter();
            this.tableAdapterManager = new EngenhariaHidraulicaESA.EHeSA_BD1DataSetTableAdapters.TableAdapterManager();
            this.typeActiviteTableAdapter = new EngenhariaHidraulicaESA.EHeSA_BD1DataSetTableAdapters.TypeActiviteTableAdapter();
            this.activiteDevisBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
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
            this.activiteDevisBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorCancelar = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorEditar = new System.Windows.Forms.ToolStripButton();
            this.activiteDevisDataGridView = new System.Windows.Forms.DataGridView();
            this.typeActiviteBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.btnNouveau = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnEffacer = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.btnGarder = new System.Windows.Forms.Button();
            this.btnEditer = new System.Windows.Forms.Button();
            this.iDActiviteDevisTextBox = new System.Windows.Forms.TextBox();
            this.descritionTextBox = new System.Windows.Forms.TextBox();
            this.iDTypeActiviteComboBox = new System.Windows.Forms.ComboBox();
            this.typeActiviteBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.prixTextBox = new System.Windows.Forms.TextBox();
            this.notesTextBox = new System.Windows.Forms.TextBox();
            this.uniteTextBox = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            iDActiviteDevisLabel = new System.Windows.Forms.Label();
            descritionLabel = new System.Windows.Forms.Label();
            iDTypeActiviteLabel = new System.Windows.Forms.Label();
            prixLabel = new System.Windows.Forms.Label();
            notesLabel = new System.Windows.Forms.Label();
            uniteLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.eHeSA_BD1DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.activiteDevisBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.activiteDevisBindingNavigator)).BeginInit();
            this.activiteDevisBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.activiteDevisDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.typeActiviteBindingSource1)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.typeActiviteBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // iDActiviteDevisLabel
            // 
            iDActiviteDevisLabel.AutoSize = true;
            iDActiviteDevisLabel.Location = new System.Drawing.Point(16, 33);
            iDActiviteDevisLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            iDActiviteDevisLabel.Name = "iDActiviteDevisLabel";
            iDActiviteDevisLabel.Size = new System.Drawing.Size(74, 17);
            iDActiviteDevisLabel.TabIndex = 3;
            iDActiviteDevisLabel.Text = "ID Activité:";
            // 
            // descritionLabel
            // 
            descritionLabel.AutoSize = true;
            descritionLabel.Location = new System.Drawing.Point(236, 33);
            descritionLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            descritionLabel.Name = "descritionLabel";
            descritionLabel.Size = new System.Drawing.Size(83, 17);
            descritionLabel.TabIndex = 5;
            descritionLabel.Text = "Description:";
            // 
            // iDTypeActiviteLabel
            // 
            iDTypeActiviteLabel.AutoSize = true;
            iDTypeActiviteLabel.Location = new System.Drawing.Point(-1, 78);
            iDTypeActiviteLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            iDTypeActiviteLabel.Name = "iDTypeActiviteLabel";
            iDTypeActiviteLabel.Size = new System.Drawing.Size(93, 17);
            iDTypeActiviteLabel.TabIndex = 7;
            iDTypeActiviteLabel.Text = "Type Activité:";
            // 
            // prixLabel
            // 
            prixLabel.AutoSize = true;
            prixLabel.Location = new System.Drawing.Point(59, 124);
            prixLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            prixLabel.Name = "prixLabel";
            prixLabel.Size = new System.Drawing.Size(35, 17);
            prixLabel.TabIndex = 9;
            prixLabel.Text = "Prix:";
            // 
            // notesLabel
            // 
            notesLabel.AutoSize = true;
            notesLabel.Location = new System.Drawing.Point(44, 162);
            notesLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            notesLabel.Name = "notesLabel";
            notesLabel.Size = new System.Drawing.Size(49, 17);
            notesLabel.TabIndex = 11;
            notesLabel.Text = "Notes:";
            // 
            // uniteLabel
            // 
            uniteLabel.AutoSize = true;
            uniteLabel.Location = new System.Drawing.Point(391, 124);
            uniteLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            uniteLabel.Name = "uniteLabel";
            uniteLabel.Size = new System.Drawing.Size(45, 17);
            uniteLabel.TabIndex = 13;
            uniteLabel.Text = "Unite:";
            // 
            // eHeSA_BD1DataSet
            // 
            this.eHeSA_BD1DataSet.DataSetName = "EHeSA_BD1DataSet";
            this.eHeSA_BD1DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // activiteDevisBindingSource
            // 
            this.activiteDevisBindingSource.DataMember = "ActiviteDevis";
            this.activiteDevisBindingSource.DataSource = this.eHeSA_BD1DataSet;
            // 
            // activiteDevisTableAdapter
            // 
            this.activiteDevisTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.ActiviteDevisTableAdapter = this.activiteDevisTableAdapter;
            this.tableAdapterManager.ActiviteTableAdapter = null;
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.CompteurTableAdapter = null;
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
            this.tableAdapterManager.TypeActiviteTableAdapter = this.typeActiviteTableAdapter;
            this.tableAdapterManager.UpdateOrder = EngenhariaHidraulicaESA.EHeSA_BD1DataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.UtilisateurTableAdapter = null;
            // 
            // typeActiviteTableAdapter
            // 
            this.typeActiviteTableAdapter.ClearBeforeFill = true;
            // 
            // activiteDevisBindingNavigator
            // 
            this.activiteDevisBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.activiteDevisBindingNavigator.BindingSource = this.activiteDevisBindingSource;
            this.activiteDevisBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.activiteDevisBindingNavigator.CountItemFormat = "de {0}";
            this.activiteDevisBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.activiteDevisBindingNavigator.Dock = System.Windows.Forms.DockStyle.None;
            this.activiteDevisBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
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
            this.activiteDevisBindingNavigatorSaveItem,
            this.bindingNavigatorCancelar,
            this.bindingNavigatorEditar});
            this.activiteDevisBindingNavigator.Location = new System.Drawing.Point(519, 34);
            this.activiteDevisBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.activiteDevisBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.activiteDevisBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.activiteDevisBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.activiteDevisBindingNavigator.Name = "activiteDevisBindingNavigator";
            this.activiteDevisBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.activiteDevisBindingNavigator.Size = new System.Drawing.Size(237, 27);
            this.activiteDevisBindingNavigator.TabIndex = 0;
            this.activiteDevisBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorAddNewItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorAddNewItem.Image")));
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(23, 24);
            this.bindingNavigatorAddNewItem.Text = "Add new";
            this.bindingNavigatorAddNewItem.Visible = false;
            this.bindingNavigatorAddNewItem.Click += new System.EventHandler(this.bindingNavigatorAddNewItem_Click);
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(48, 24);
            this.bindingNavigatorCountItem.Text = "de {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Total de  items";
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(23, 24);
            this.bindingNavigatorDeleteItem.Text = "Delete";
            this.bindingNavigatorDeleteItem.Visible = false;
            this.bindingNavigatorDeleteItem.Click += new System.EventHandler(this.bindingNavigatorDeleteItem_Click);
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(23, 24);
            this.bindingNavigatorMoveFirstItem.Text = "Move first";
            this.bindingNavigatorMoveFirstItem.ToolTipText = "Prémier Registre";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(23, 24);
            this.bindingNavigatorMovePreviousItem.Text = "Move previous";
            this.bindingNavigatorMovePreviousItem.ToolTipText = "Registre Antérieur";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 27);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Position";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(65, 27);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Position Actuelle";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator1";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 27);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(23, 24);
            this.bindingNavigatorMoveNextItem.Text = "Move next";
            this.bindingNavigatorMoveNextItem.ToolTipText = "Registre suivant";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(23, 24);
            this.bindingNavigatorMoveLastItem.Text = "Move last";
            this.bindingNavigatorMoveLastItem.ToolTipText = "Dérnier registre";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator2";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 27);
            // 
            // activiteDevisBindingNavigatorSaveItem
            // 
            this.activiteDevisBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.activiteDevisBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("activiteDevisBindingNavigatorSaveItem.Image")));
            this.activiteDevisBindingNavigatorSaveItem.Name = "activiteDevisBindingNavigatorSaveItem";
            this.activiteDevisBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 24);
            this.activiteDevisBindingNavigatorSaveItem.Text = "Save Data";
            this.activiteDevisBindingNavigatorSaveItem.Visible = false;
            this.activiteDevisBindingNavigatorSaveItem.Click += new System.EventHandler(this.activiteDevisBindingNavigatorSaveItem_Click);
            // 
            // bindingNavigatorCancelar
            // 
            this.bindingNavigatorCancelar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorCancelar.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorCancelar.Image")));
            this.bindingNavigatorCancelar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.bindingNavigatorCancelar.Name = "bindingNavigatorCancelar";
            this.bindingNavigatorCancelar.Size = new System.Drawing.Size(23, 24);
            this.bindingNavigatorCancelar.Text = "toolStripButton1";
            this.bindingNavigatorCancelar.Visible = false;
            this.bindingNavigatorCancelar.Click += new System.EventHandler(this.bindingNavigatorCancelar_Click);
            // 
            // bindingNavigatorEditar
            // 
            this.bindingNavigatorEditar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorEditar.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorEditar.Image")));
            this.bindingNavigatorEditar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.bindingNavigatorEditar.Name = "bindingNavigatorEditar";
            this.bindingNavigatorEditar.Size = new System.Drawing.Size(23, 24);
            this.bindingNavigatorEditar.Text = "toolStripButton2";
            this.bindingNavigatorEditar.Visible = false;
            this.bindingNavigatorEditar.Click += new System.EventHandler(this.bindingNavigatorEditar_Click);
            // 
            // activiteDevisDataGridView
            // 
            this.activiteDevisDataGridView.AllowUserToAddRows = false;
            this.activiteDevisDataGridView.AllowUserToDeleteRows = false;
            this.activiteDevisDataGridView.AllowUserToOrderColumns = true;
            this.activiteDevisDataGridView.AutoGenerateColumns = false;
            this.activiteDevisDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.activiteDevisDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6});
            this.activiteDevisDataGridView.DataSource = this.activiteDevisBindingSource;
            this.activiteDevisDataGridView.Location = new System.Drawing.Point(0, 351);
            this.activiteDevisDataGridView.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.activiteDevisDataGridView.Name = "activiteDevisDataGridView";
            this.activiteDevisDataGridView.ReadOnly = true;
            this.activiteDevisDataGridView.Size = new System.Drawing.Size(920, 399);
            this.activiteDevisDataGridView.TabIndex = 1;
            // 
            // typeActiviteBindingSource1
            // 
            this.typeActiviteBindingSource1.DataMember = "TypeActivite";
            this.typeActiviteBindingSource1.DataSource = this.eHeSA_BD1DataSet;
            // 
            // btnNouveau
            // 
            this.btnNouveau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNouveau.Location = new System.Drawing.Point(8, 30);
            this.btnNouveau.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnNouveau.Name = "btnNouveau";
            this.btnNouveau.Size = new System.Drawing.Size(93, 43);
            this.btnNouveau.TabIndex = 2;
            this.btnNouveau.Text = "Nouveau";
            this.btnNouveau.UseVisualStyleBackColor = true;
            this.btnNouveau.Click += new System.EventHandler(this.btnNouveau_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnEffacer);
            this.groupBox1.Controls.Add(this.button4);
            this.groupBox1.Controls.Add(this.btnGarder);
            this.groupBox1.Controls.Add(this.btnEditer);
            this.groupBox1.Controls.Add(this.btnNouveau);
            this.groupBox1.Controls.Add(this.activiteDevisBindingNavigator);
            this.groupBox1.Location = new System.Drawing.Point(3, 263);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Size = new System.Drawing.Size(807, 80);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Opérations";
            // 
            // btnEffacer
            // 
            this.btnEffacer.BackColor = System.Drawing.Color.Red;
            this.btnEffacer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEffacer.Location = new System.Drawing.Point(413, 30);
            this.btnEffacer.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnEffacer.Name = "btnEffacer";
            this.btnEffacer.Size = new System.Drawing.Size(93, 43);
            this.btnEffacer.TabIndex = 2;
            this.btnEffacer.Text = "Effacer";
            this.btnEffacer.UseVisualStyleBackColor = false;
            this.btnEffacer.Click += new System.EventHandler(this.btnEffacer_Click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Location = new System.Drawing.Point(312, 30);
            this.button4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(93, 43);
            this.button4.TabIndex = 2;
            this.button4.Text = "Annuler";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // btnGarder
            // 
            this.btnGarder.BackColor = System.Drawing.Color.Green;
            this.btnGarder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGarder.Location = new System.Drawing.Point(211, 30);
            this.btnGarder.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnGarder.Name = "btnGarder";
            this.btnGarder.Size = new System.Drawing.Size(93, 43);
            this.btnGarder.TabIndex = 2;
            this.btnGarder.Text = "Garder";
            this.btnGarder.UseVisualStyleBackColor = false;
            this.btnGarder.Click += new System.EventHandler(this.btnGarder_Click);
            // 
            // btnEditer
            // 
            this.btnEditer.BackColor = System.Drawing.Color.Yellow;
            this.btnEditer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditer.Location = new System.Drawing.Point(109, 30);
            this.btnEditer.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnEditer.Name = "btnEditer";
            this.btnEditer.Size = new System.Drawing.Size(93, 43);
            this.btnEditer.TabIndex = 2;
            this.btnEditer.Text = "Editer";
            this.btnEditer.UseVisualStyleBackColor = false;
            this.btnEditer.Click += new System.EventHandler(this.btnEditer_Click);
            // 
            // iDActiviteDevisTextBox
            // 
            this.iDActiviteDevisTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.activiteDevisBindingSource, "IDActiviteDevis", true));
            this.iDActiviteDevisTextBox.Enabled = false;
            this.iDActiviteDevisTextBox.Location = new System.Drawing.Point(99, 30);
            this.iDActiviteDevisTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.iDActiviteDevisTextBox.Name = "iDActiviteDevisTextBox";
            this.iDActiviteDevisTextBox.ReadOnly = true;
            this.iDActiviteDevisTextBox.Size = new System.Drawing.Size(87, 22);
            this.iDActiviteDevisTextBox.TabIndex = 4;
            // 
            // descritionTextBox
            // 
            this.descritionTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.activiteDevisBindingSource, "Descrition", true));
            this.descritionTextBox.Location = new System.Drawing.Point(360, 30);
            this.descritionTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.descritionTextBox.Name = "descritionTextBox";
            this.descritionTextBox.ReadOnly = true;
            this.descritionTextBox.Size = new System.Drawing.Size(448, 22);
            this.descritionTextBox.TabIndex = 6;
            // 
            // iDTypeActiviteComboBox
            // 
            this.iDTypeActiviteComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.activiteDevisBindingSource, "IDTypeActivite", true));
            this.iDTypeActiviteComboBox.DataSource = this.typeActiviteBindingSource;
            this.iDTypeActiviteComboBox.DisplayMember = "descrition";
            this.iDTypeActiviteComboBox.Enabled = false;
            this.iDTypeActiviteComboBox.FormattingEnabled = true;
            this.iDTypeActiviteComboBox.Location = new System.Drawing.Point(99, 74);
            this.iDTypeActiviteComboBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.iDTypeActiviteComboBox.Name = "iDTypeActiviteComboBox";
            this.iDTypeActiviteComboBox.Size = new System.Drawing.Size(709, 24);
            this.iDTypeActiviteComboBox.TabIndex = 8;
            this.iDTypeActiviteComboBox.ValueMember = "id";
            // 
            // typeActiviteBindingSource
            // 
            this.typeActiviteBindingSource.DataMember = "TypeActivite";
            this.typeActiviteBindingSource.DataSource = this.eHeSA_BD1DataSet;
            // 
            // prixTextBox
            // 
            this.prixTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.activiteDevisBindingSource, "Prix", true));
            this.prixTextBox.Location = new System.Drawing.Point(97, 121);
            this.prixTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.prixTextBox.Name = "prixTextBox";
            this.prixTextBox.ReadOnly = true;
            this.prixTextBox.Size = new System.Drawing.Size(284, 22);
            this.prixTextBox.TabIndex = 10;
            // 
            // notesTextBox
            // 
            this.notesTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.activiteDevisBindingSource, "Notes", true));
            this.notesTextBox.Location = new System.Drawing.Point(99, 162);
            this.notesTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.notesTextBox.Multiline = true;
            this.notesTextBox.Name = "notesTextBox";
            this.notesTextBox.ReadOnly = true;
            this.notesTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.notesTextBox.Size = new System.Drawing.Size(709, 82);
            this.notesTextBox.TabIndex = 12;
            // 
            // uniteTextBox
            // 
            this.uniteTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.activiteDevisBindingSource, "Unite", true));
            this.uniteTextBox.Location = new System.Drawing.Point(459, 121);
            this.uniteTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.uniteTextBox.Name = "uniteTextBox";
            this.uniteTextBox.ReadOnly = true;
            this.uniteTextBox.Size = new System.Drawing.Size(349, 22);
            this.uniteTextBox.TabIndex = 14;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(17, 758);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(100, 28);
            this.button1.TabIndex = 15;
            this.button1.Text = "Print";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "IDActiviteDevis";
            this.dataGridViewTextBoxColumn1.HeaderText = "ID Activité";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Descrition";
            this.dataGridViewTextBoxColumn2.HeaderText = "Description";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.Width = 250;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "IDTypeActivite";
            this.dataGridViewTextBoxColumn3.DataSource = this.typeActiviteBindingSource1;
            this.dataGridViewTextBoxColumn3.DisplayMember = "descrition";
            this.dataGridViewTextBoxColumn3.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.dataGridViewTextBoxColumn3.HeaderText = "Type Activité";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dataGridViewTextBoxColumn3.ValueMember = "id";
            this.dataGridViewTextBoxColumn3.Width = 250;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "Prix";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle1.Format = "C2";
            dataGridViewCellStyle1.NullValue = null;
            this.dataGridViewTextBoxColumn4.DefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewTextBoxColumn4.HeaderText = "Prix";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            this.dataGridViewTextBoxColumn4.Width = 150;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "Notes";
            this.dataGridViewTextBoxColumn5.HeaderText = "Observation";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            this.dataGridViewTextBoxColumn5.Visible = false;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "Unite";
            this.dataGridViewTextBoxColumn6.HeaderText = "Unite";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.ReadOnly = true;
            this.dataGridViewTextBoxColumn6.Width = 120;
            // 
            // frmActiviteDevis1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(933, 789);
            this.Controls.Add(this.button1);
            this.Controls.Add(iDActiviteDevisLabel);
            this.Controls.Add(this.iDActiviteDevisTextBox);
            this.Controls.Add(descritionLabel);
            this.Controls.Add(this.descritionTextBox);
            this.Controls.Add(iDTypeActiviteLabel);
            this.Controls.Add(this.iDTypeActiviteComboBox);
            this.Controls.Add(prixLabel);
            this.Controls.Add(this.prixTextBox);
            this.Controls.Add(notesLabel);
            this.Controls.Add(this.notesTextBox);
            this.Controls.Add(uniteLabel);
            this.Controls.Add(this.uniteTextBox);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.activiteDevisDataGridView);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "frmActiviteDevis1";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = ".:. Activité Dévis .:.";
            this.Load += new System.EventHandler(this.frmActiviteDevis1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.eHeSA_BD1DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.activiteDevisBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.activiteDevisBindingNavigator)).EndInit();
            this.activiteDevisBindingNavigator.ResumeLayout(false);
            this.activiteDevisBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.activiteDevisDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.typeActiviteBindingSource1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.typeActiviteBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private EHeSA_BD1DataSet eHeSA_BD1DataSet;
        private System.Windows.Forms.BindingSource activiteDevisBindingSource;
        private EHeSA_BD1DataSetTableAdapters.ActiviteDevisTableAdapter activiteDevisTableAdapter;
        private EHeSA_BD1DataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator activiteDevisBindingNavigator;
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
        private System.Windows.Forms.ToolStripButton activiteDevisBindingNavigatorSaveItem;
        private System.Windows.Forms.DataGridView activiteDevisDataGridView;
        private System.Windows.Forms.Button btnNouveau;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnEffacer;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button btnGarder;
        private System.Windows.Forms.Button btnEditer;
        private EHeSA_BD1DataSetTableAdapters.TypeActiviteTableAdapter typeActiviteTableAdapter;
        private System.Windows.Forms.ToolStripButton bindingNavigatorCancelar;
        private System.Windows.Forms.ToolStripButton bindingNavigatorEditar;
        private System.Windows.Forms.TextBox iDActiviteDevisTextBox;
        private System.Windows.Forms.TextBox descritionTextBox;
        private System.Windows.Forms.ComboBox iDTypeActiviteComboBox;
        private System.Windows.Forms.TextBox prixTextBox;
        private System.Windows.Forms.TextBox notesTextBox;
        private System.Windows.Forms.TextBox uniteTextBox;
        private System.Windows.Forms.BindingSource typeActiviteBindingSource;
        private System.Windows.Forms.BindingSource typeActiviteBindingSource1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
    }
}