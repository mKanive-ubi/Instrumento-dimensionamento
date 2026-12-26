namespace EngenhariaHidraulicaESA
{
    partial class frmDevis1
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.btnTrouverActivite = new System.Windows.Forms.Button();
            this.lblActivite = new System.Windows.Forms.Label();
            this.txtActivite = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtPrix = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtTotalEuro = new System.Windows.Forms.TextBox();
            this.dgvDonnees = new System.Windows.Forms.DataGridView();
            this.label6 = new System.Windows.Forms.Label();
            this.txtQuantite = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnGarder = new System.Windows.Forms.Button();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.btnsupprimerLigne = new System.Windows.Forms.Button();
            this.btnSupprimerToutesLignes = new System.Windows.Forms.Button();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.txtTaux = new System.Windows.Forms.TextBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.cmbMonnaieInter = new System.Windows.Forms.ComboBox();
            this.cmbMonnaieLocal = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblMonnaieLocal = new System.Windows.Forms.Label();
            this.lblMonnaieInter = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonnees)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(44, 32);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Date:";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Enabled = false;
            this.dateTimePicker1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker1.Location = new System.Drawing.Point(96, 27);
            this.dateTimePicker1.Margin = new System.Windows.Forms.Padding(4);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(183, 30);
            this.dateTimePicker1.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(29, 69);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 25);
            this.label2.TabIndex = 2;
            this.label2.Text = "Activité:";
            // 
            // btnTrouverActivite
            // 
            this.btnTrouverActivite.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTrouverActivite.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrouverActivite.Location = new System.Drawing.Point(501, 66);
            this.btnTrouverActivite.Margin = new System.Windows.Forms.Padding(4);
            this.btnTrouverActivite.Name = "btnTrouverActivite";
            this.btnTrouverActivite.Size = new System.Drawing.Size(54, 31);
            this.btnTrouverActivite.TabIndex = 4;
            this.btnTrouverActivite.Text = "...";
            this.btnTrouverActivite.UseVisualStyleBackColor = true;
            this.btnTrouverActivite.Click += new System.EventHandler(this.btnTrouverActivite_Click);
            // 
            // lblActivite
            // 
            this.lblActivite.AutoSize = true;
            this.lblActivite.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblActivite.ForeColor = System.Drawing.Color.Green;
            this.lblActivite.Location = new System.Drawing.Point(28, 103);
            this.lblActivite.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblActivite.Name = "lblActivite";
            this.lblActivite.Size = new System.Drawing.Size(75, 25);
            this.lblActivite.TabIndex = 7;
            this.lblActivite.Text = "Activité";
            // 
            // txtActivite
            // 
            this.txtActivite.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtActivite.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtActivite.Location = new System.Drawing.Point(118, 66);
            this.txtActivite.Margin = new System.Windows.Forms.Padding(4);
            this.txtActivite.Name = "txtActivite";
            this.txtActivite.Size = new System.Drawing.Size(376, 30);
            this.txtActivite.TabIndex = 3;
            this.txtActivite.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtActivite_KeyPress);
            this.txtActivite.Validating += new System.ComponentModel.CancelEventHandler(this.txtActivite_Validating);
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(11, 162);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 25);
            this.label4.TabIndex = 8;
            this.label4.Text = "Prix:";
            // 
            // txtPrix
            // 
            this.txtPrix.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPrix.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPrix.Location = new System.Drawing.Point(71, 159);
            this.txtPrix.Margin = new System.Windows.Forms.Padding(4);
            this.txtPrix.Name = "txtPrix";
            this.txtPrix.ReadOnly = true;
            this.txtPrix.Size = new System.Drawing.Size(173, 30);
            this.txtPrix.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(456, 588);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 25);
            this.label5.TabIndex = 25;
            this.label5.Text = "Total:";
            // 
            // txtTotalEuro
            // 
            this.txtTotalEuro.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTotalEuro.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalEuro.Location = new System.Drawing.Point(872, 583);
            this.txtTotalEuro.Margin = new System.Windows.Forms.Padding(4);
            this.txtTotalEuro.Name = "txtTotalEuro";
            this.txtTotalEuro.ReadOnly = true;
            this.txtTotalEuro.Size = new System.Drawing.Size(276, 30);
            this.txtTotalEuro.TabIndex = 27;
            this.txtTotalEuro.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // dgvDonnees
            // 
            this.dgvDonnees.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDonnees.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDonnees.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDonnees.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDonnees.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDonnees.Location = new System.Drawing.Point(13, 290);
            this.dgvDonnees.Margin = new System.Windows.Forms.Padding(4);
            this.dgvDonnees.Name = "dgvDonnees";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDonnees.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvDonnees.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDonnees.Size = new System.Drawing.Size(1135, 285);
            this.dgvDonnees.TabIndex = 24;
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(563, 69);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(92, 25);
            this.label6.TabIndex = 5;
            this.label6.Text = "Quantité:";
            // 
            // txtQuantite
            // 
            this.txtQuantite.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtQuantite.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQuantite.Location = new System.Drawing.Point(663, 66);
            this.txtQuantite.Margin = new System.Windows.Forms.Padding(4);
            this.txtQuantite.Name = "txtQuantite";
            this.txtQuantite.Size = new System.Drawing.Size(142, 30);
            this.txtQuantite.TabIndex = 6;
            this.txtQuantite.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtQuantite_KeyPress);
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(58, 227);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(4);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(128, 31);
            this.btnAdd.TabIndex = 17;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnGarder
            // 
            this.btnGarder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGarder.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGarder.Location = new System.Drawing.Point(914, 224);
            this.btnGarder.Margin = new System.Windows.Forms.Padding(4);
            this.btnGarder.Name = "btnGarder";
            this.btnGarder.Size = new System.Drawing.Size(226, 37);
            this.btnGarder.TabIndex = 21;
            this.btnGarder.Text = "Guarder";
            this.btnGarder.UseVisualStyleBackColor = true;
            this.btnGarder.Click += new System.EventHandler(this.btnGarder_Click);
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAnnuler.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAnnuler.Location = new System.Drawing.Point(695, 224);
            this.btnAnnuler.Margin = new System.Windows.Forms.Padding(4);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(201, 37);
            this.btnAnnuler.TabIndex = 20;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.UseVisualStyleBackColor = true;
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);
            // 
            // btnsupprimerLigne
            // 
            this.btnsupprimerLigne.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnsupprimerLigne.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsupprimerLigne.Location = new System.Drawing.Point(212, 224);
            this.btnsupprimerLigne.Margin = new System.Windows.Forms.Padding(4);
            this.btnsupprimerLigne.Name = "btnsupprimerLigne";
            this.btnsupprimerLigne.Size = new System.Drawing.Size(209, 37);
            this.btnsupprimerLigne.TabIndex = 18;
            this.btnsupprimerLigne.Text = "Suprimer";
            this.btnsupprimerLigne.UseVisualStyleBackColor = true;
            this.btnsupprimerLigne.Click += new System.EventHandler(this.btnsupprimerLigne_Click);
            // 
            // btnSupprimerToutesLignes
            // 
            this.btnSupprimerToutesLignes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSupprimerToutesLignes.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSupprimerToutesLignes.Location = new System.Drawing.Point(429, 224);
            this.btnSupprimerToutesLignes.Margin = new System.Windows.Forms.Padding(4);
            this.btnSupprimerToutesLignes.Name = "btnSupprimerToutesLignes";
            this.btnSupprimerToutesLignes.Size = new System.Drawing.Size(247, 37);
            this.btnSupprimerToutesLignes.TabIndex = 19;
            this.btnSupprimerToutesLignes.Text = "Suprimer tout";
            this.btnSupprimerToutesLignes.UseVisualStyleBackColor = true;
            this.btnSupprimerToutesLignes.Click += new System.EventHandler(this.btnSupprimerToutesLignes_Click);
            // 
            // txtTotal
            // 
            this.txtTotal.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotal.Location = new System.Drawing.Point(526, 583);
            this.txtTotal.Margin = new System.Windows.Forms.Padding(4);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.ReadOnly = true;
            this.txtTotal.Size = new System.Drawing.Size(338, 30);
            this.txtTotal.TabIndex = 26;
            this.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // txtTaux
            // 
            this.txtTaux.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTaux.Location = new System.Drawing.Point(857, 159);
            this.txtTaux.Name = "txtTaux";
            this.txtTaux.ReadOnly = true;
            this.txtTaux.Size = new System.Drawing.Size(153, 30);
            this.txtTaux.TabIndex = 15;
            this.txtTaux.Text = "Lancez taux d\'échange... Tapez la touche ENTER";
            this.txtTaux.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtTaux.Visible = false;
            this.txtTaux.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTaux_KeyPress);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox1.Location = new System.Drawing.Point(1019, 160);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(94, 29);
            this.checkBox1.TabIndex = 16;
            this.checkBox1.Text = "Activer";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.Visible = false;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // cmbMonnaieInter
            // 
            this.cmbMonnaieInter.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbMonnaieInter.FormattingEnabled = true;
            this.cmbMonnaieInter.Items.AddRange(new object[] {
            "Dollar Américain",
            "Euro Europe"});
            this.cmbMonnaieInter.Location = new System.Drawing.Point(636, 158);
            this.cmbMonnaieInter.Name = "cmbMonnaieInter";
            this.cmbMonnaieInter.Size = new System.Drawing.Size(215, 33);
            this.cmbMonnaieInter.TabIndex = 13;
            this.cmbMonnaieInter.SelectedIndexChanged += new System.EventHandler(this.cmbMonnaieInter_SelectedIndexChanged);
            // 
            // cmbMonnaieLocal
            // 
            this.cmbMonnaieLocal.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.cmbMonnaieLocal.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbMonnaieLocal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbMonnaieLocal.FormattingEnabled = true;
            this.cmbMonnaieLocal.Items.AddRange(new object[] {
            "Afghanistan - Afghani",
            "Afrique du Sud - Rand sud-africain",
            "Albanie - Lek albanais",
            "Algérie - Dinar algérien",
            "Allemagne - Euro",
            "Andorre - Euro",
            "Angola - Kwanza angolais",
            "Antigua-et-Barbuda - Dollar des Caraïbes orientales",
            "Arabie Saoudite - Riyal saoudien",
            "Argentine - Peso argentin",
            "Arménie - Dram",
            "Australie - Dollar australien",
            "Autriche - Euro",
            "Azerbaïdjan - Manat azerbaïdjanais",
            "Bahamas\t- Dollar bahaméen",
            "Bahreïn - Dinar bahreïni",
            "Bangladesh - Taka",
            "Barbade - Dollar barbadien",
            "Belgique - Euro",
            "Belize - Dollar bélizien",
            "Bénin - Franc CFA",
            "Bhoutan - Ngultrum",
            "Biélorussie - Rouble biélorusse",
            "Birmanie - Kyat",
            "Bolivie - Boliviano bolivien",
            "Bosnie-Herzégovine - Mark convertible",
            "Botswana - Pula botswanais",
            "Brésil - Réal brésilien",
            "Brunei - Dollar de Brunei",
            "Bulgarie - Lev bulgare",
            "Burkina Faso - Franc CFA",
            "Burundi - Franc burundais",
            "Cambodge - Riel",
            "Cameroun - Franc CFA",
            "Canada - Dollar canadien",
            "Cap-Vert - Escudo cap-verdien",
            "Chili - Peso chilien",
            "Chine - Yuan",
            "Chypre - Euro",
            "Colombie - Peso colombien",
            "Comores\t- Franc comorien",
            "Congo - Franc CFA",
            "Corée du Nord - Won nord-coréen",
            "Corée du Sud - Won sud-coréen",
            "Costa Rica - Colon costaricien",
            "Côte d\'Ivoire - Franc CFA",
            "Croatie - Kuna",
            "Cuba - Peso cubain\t",
            "Danemark - Couronne danoise",
            "Djibouti - Franc de Djibouti",
            "Dominique - Dollar des Caraïbes orientales",
            "Egypte - Livre égyptienne",
            "Emirats Arabes Unis - Dirham des émirats arabes unis",
            "Equateur\t- Dollar américain",
            "Erythrée - Nakfa érythréen",
            "Espagne - Euro",
            "Estonie - Euro",
            "Etats-Unis - Dollar américain\t",
            "Ethiopie - Birr éthiopien",
            "Fidji - Dollar de Fidji",
            "Finlande - Euro",
            "France - Euro",
            "Gabon - Franc CFA",
            "Gambie - Dalasi gambien",
            "Géorgie - Lari",
            "Ghana - Cedi",
            "Grèce - Euro",
            "Grenade - Dollar des Caraïbes orientales",
            "Guatemala - Quetzal guatémaltèque",
            "Guinée - Franc guinéen",
            "Guinée équatoriale - Franc CFA",
            "Guinée-Bissau - Franc CFA",
            "Guyana - Dollar guyanien",
            "Haïti - Gourde haïtienne",
            "Honduras - Lempira hondurien",
            "Hongrie - Forint hongrois",
            "Île Maurice - Roupie mauricienne",
            "Inde - Roupie indienne",
            "Indonésie - Roupie indonésienne",
            "Irak - Dinar irakien",
            "Iran - Rial iranien",
            "Irlande - Euro",
            "Islande - Couronne islandaise",
            "Israël - Shekel",
            "Italie - Euro",
            "Jamaïque\t - Dollar jamaïcain",
            "Japon - Yen",
            "Jordanie - Dinar jordanien",
            "Kazakhstan - Tenge",
            "Kenya - Shilling kényan",
            "Kirghizistan - Som",
            "Kiribati - Dollar australien",
            "Kosovo - Euro (de facto)",
            "Koweït - Dinar koweïtien",
            "Laos - Kip",
            "Lesotho - Loti lesothan",
            "Lettonie - Euro",
            "Liban - Livre libanaise",
            "Liberia - Dollar libérien",
            "Libye - Dinar libyen",
            "Liechtenstein - Franc suisse",
            "Lituanie - Euro",
            "Luxembourg - Euro\t",
            "Macédoine - Denar",
            "Madagascar - Ariary malgache",
            "Malaisie - Ringgit",
            "Malawi - Kwacha malawien",
            "Maldives - Rufiyaa",
            "Mali - Franc CFA",
            "Malte - Euro",
            "Maroc - Dirham marocain",
            "Marshall - Dollar américain",
            "Mauritanie - Ouguiya mauritanien",
            "Mexique - Peso mexicain",
            "Micronésie - Dollar américain",
            "Moldavie\t - Leu moldave",
            "Monaco - Euro",
            "Mongolie - Tugrik",
            "Monténégro - Euro (de facto)",
            "Mozambique - Metical mozambicain",
            "Namibie - Dollar namibien",
            "Nauru - Dollar australien",
            "Népal - Roupie népalaise",
            "Nicaragua - Córdoba nicaraguayen",
            "Niger - Franc CFA",
            "Nigeria - Naira nigérian",
            "Norvège - Couronne norvégienne",
            "Nouvelle-Zélande - Dollar néo-zélandais",
            "Oman - Rial omanais",
            "Ouganda - Shilling ougandais",
            "Ouzbékistan - Sum",
            "Pakistan - Roupie pakistanaise",
            "Palaos - Dollar américain",
            "Palestine - Shekel israélien",
            "Panama - Balboa panaméen",
            "Papouasie-Nouvelle-Guinée - Kina",
            "Paraguay - Guaraní paraguayen",
            "Pays-Bas - Euro",
            "Pérou - Nuevo sol péruvien",
            "Philippines - Peso philippin",
            "Pologne - Zloty polonais",
            "Portugal - Euro",
            "Qatar - Riyal qatari\t",
            "République Centrafricaine - Franc CFA",
            "République Démocratique du Congo - Franc congolais",
            "République Dominicaine - Peso dominicain",
            "République Tchèque - Couronne tchèque",
            "Roumanie - Leu roumain",
            "Royaume-Uni - Livre sterling",
            "Russie - Rouble russe",
            "Rwanda - Franc rwandais",
            "Saint-Kitts-et-Nevis - Dollar des Caraïbes orientales",
            "Saint-Marin - Euro",
            "Saint-Vincent-et-les-Grenadines - Dollar des Caraïbes orientales",
            "Sainte-Lucie - Dollar des Caraïbes orientales",
            "Salomon - Dollar des îles Salomon",
            "Salvador - Dollar américain",
            "Samoa - Tala",
            "São Tomé et Príncipe - Dobra santoméen",
            "Sénégal - Franc CFA",
            "Serbie - Dinar serbe",
            "Seychelles - Roupie seychelloise",
            "Sierra Leone - Leone sierra-léonais",
            "Singapour - Dollar de Singapour",
            "Slovaquie - Euro",
            "Slovénie - Euro",
            "Somalie - Shilling somalien",
            "Soudan - Livre soudanaise",
            "Soudan du Sud - Livre sud-soudanaise",
            "Sri Lanka - Roupie srilankaise",
            "Suède - Couronne suédoise",
            "Suisse - Franc suisse",
            "Suriname\t - Dollar de Surinam",
            "Swaziland - Lilangeni swazilandais",
            "Syrie - Livre syrienne",
            "Tadjikistan - Somoni",
            "Taïwan - Nouveau dollar de Taïwan",
            "Tanzanie - Shilling tanzanien",
            "Tchad - Franc CFA",
            "Thaïlande - Baht ",
            "Timor-Oriental - Dollar américain",
            "Togo - Franc CFA",
            "Tonga - Pa\'anga",
            "Trinité-et-Tobago - Dollar trinidadien",
            "Tunisie - Dinar tunisien",
            "Turkménistan - Manat turkmène",
            "Turquie - Livre turque",
            "Tuvalu - Dollar australien",
            "Ukraine - Hryvnia",
            "Uruguay - Peso uruguayen",
            "Vanuatu - Vatu",
            "Vatican - Euro",
            "Venezuela - Bolívar vénézuélien",
            "Viêt Nam\t - Dong",
            "Yémen - Rial yéménite",
            "Zambie - Kwacha zambien",
            "Zimbabwe - Dollar américain",
            "Autre"});
            this.cmbMonnaieLocal.Location = new System.Drawing.Point(272, 158);
            this.cmbMonnaieLocal.Name = "cmbMonnaieLocal";
            this.cmbMonnaieLocal.Size = new System.Drawing.Size(358, 33);
            this.cmbMonnaieLocal.TabIndex = 11;
            this.cmbMonnaieLocal.SelectedIndexChanged += new System.EventHandler(this.cmbMonnaieLocal_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(854, 137);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(115, 18);
            this.label3.TabIndex = 14;
            this.label3.Text = "Taux d\'échange:";
            this.label3.Visible = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(632, 138);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(199, 18);
            this.label7.TabIndex = 12;
            this.label7.Text = "Choisir monnaie international";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(269, 137);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(151, 18);
            this.label8.TabIndex = 10;
            this.label8.Text = "Choisir monnaie local";
            // 
            // lblMonnaieLocal
            // 
            this.lblMonnaieLocal.AutoSize = true;
            this.lblMonnaieLocal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMonnaieLocal.ForeColor = System.Drawing.Color.Red;
            this.lblMonnaieLocal.Location = new System.Drawing.Point(269, 194);
            this.lblMonnaieLocal.Name = "lblMonnaieLocal";
            this.lblMonnaieLocal.Size = new System.Drawing.Size(41, 18);
            this.lblMonnaieLocal.TabIndex = 22;
            this.lblMonnaieLocal.Text = "AOA";
            // 
            // lblMonnaieInter
            // 
            this.lblMonnaieInter.AutoSize = true;
            this.lblMonnaieInter.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMonnaieInter.ForeColor = System.Drawing.Color.Red;
            this.lblMonnaieInter.Location = new System.Drawing.Point(632, 194);
            this.lblMonnaieInter.Name = "lblMonnaieInter";
            this.lblMonnaieInter.Size = new System.Drawing.Size(69, 18);
            this.lblMonnaieInter.TabIndex = 23;
            this.lblMonnaieInter.Text = "€ - Euro";
            // 
            // frmDevis1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(1153, 623);
            this.Controls.Add(this.lblMonnaieInter);
            this.Controls.Add(this.lblMonnaieLocal);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbMonnaieLocal);
            this.Controls.Add(this.cmbMonnaieInter);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.txtTaux);
            this.Controls.Add(this.btnSupprimerToutesLignes);
            this.Controls.Add(this.btnsupprimerLigne);
            this.Controls.Add(this.btnAnnuler);
            this.Controls.Add(this.btnGarder);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dgvDonnees);
            this.Controls.Add(this.txtQuantite);
            this.Controls.Add(this.txtTotal);
            this.Controls.Add(this.txtTotalEuro);
            this.Controls.Add(this.txtPrix);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtActivite);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnTrouverActivite);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblActivite);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmDevis1";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = ".:. Créer Devis .:. ";
            this.Load += new System.EventHandler(this.frmDevis1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonnees)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnTrouverActivite;
        private System.Windows.Forms.Label lblActivite;
        private System.Windows.Forms.TextBox txtActivite;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtPrix;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtTotalEuro;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtQuantite;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnGarder;
        private System.Windows.Forms.Button btnAnnuler;
        private System.Windows.Forms.Button btnsupprimerLigne;
        private System.Windows.Forms.Button btnSupprimerToutesLignes;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.TextBox txtTaux;
        private System.Windows.Forms.DataGridView dgvDonnees;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbMonnaieLocal;
        private System.Windows.Forms.ComboBox cmbMonnaieInter;
        private System.Windows.Forms.Label lblMonnaieLocal;
        private System.Windows.Forms.Label lblMonnaieInter;
    }
}