namespace EngenhariaHidraulicaESA
{
    partial class frmDegrilleur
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cmbTirant = new System.Windows.Forms.ComboBox();
            this.cmbCoefColmatage = new System.Windows.Forms.ComboBox();
            this.cmbTypeGrille = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.cmbForme = new System.Windows.Forms.ComboBox();
            this.txtForme = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txtAngle = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtDebitPointe = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtVitesse = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtEspacelibre = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtEpaisseur = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.button3 = new System.Windows.Forms.Button();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.btnCalculer = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.lblRapport = new System.Windows.Forms.Label();
            this.lblSurface = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.lblPerteCharde = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lblHauteurMax = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lblLargeur = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblLongueur = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.groupBox1.Controls.Add(this.cmbTirant);
            this.groupBox1.Controls.Add(this.cmbCoefColmatage);
            this.groupBox1.Controls.Add(this.cmbTypeGrille);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.cmbForme);
            this.groupBox1.Controls.Add(this.txtForme);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.txtAngle);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txtDebitPointe);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txtVitesse);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtEspacelibre);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtEpaisseur);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(19, 18);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(546, 251);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Données";
            // 
            // cmbTirant
            // 
            this.cmbTirant.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTirant.FormattingEnabled = true;
            this.cmbTirant.Items.AddRange(new object[] {
            "0.10",
            "0.15",
            "0.20",
            "0.25",
            "0.30",
            "0.35",
            "0.40"});
            this.cmbTirant.Location = new System.Drawing.Point(377, 211);
            this.cmbTirant.Margin = new System.Windows.Forms.Padding(4);
            this.cmbTirant.Name = "cmbTirant";
            this.cmbTirant.Size = new System.Drawing.Size(133, 26);
            this.cmbTirant.TabIndex = 18;
            // 
            // cmbCoefColmatage
            // 
            this.cmbCoefColmatage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCoefColmatage.FormattingEnabled = true;
            this.cmbCoefColmatage.Location = new System.Drawing.Point(372, 133);
            this.cmbCoefColmatage.Margin = new System.Windows.Forms.Padding(4);
            this.cmbCoefColmatage.Name = "cmbCoefColmatage";
            this.cmbCoefColmatage.Size = new System.Drawing.Size(138, 26);
            this.cmbCoefColmatage.TabIndex = 11;
            this.cmbCoefColmatage.Text = "Choisir...";
            // 
            // cmbTypeGrille
            // 
            this.cmbTypeGrille.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTypeGrille.FormattingEnabled = true;
            this.cmbTypeGrille.Items.AddRange(new object[] {
            "Automatique",
            "Manuelle"});
            this.cmbTypeGrille.Location = new System.Drawing.Point(122, 24);
            this.cmbTypeGrille.Margin = new System.Windows.Forms.Padding(4);
            this.cmbTypeGrille.Name = "cmbTypeGrille";
            this.cmbTypeGrille.Size = new System.Drawing.Size(163, 26);
            this.cmbTypeGrille.TabIndex = 1;
            this.cmbTypeGrille.Text = "Choisir...";
            this.cmbTypeGrille.TextChanged += new System.EventHandler(this.cmbTypeGrille_TextChanged);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(28, 30);
            this.label15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(82, 18);
            this.label15.TabIndex = 0;
            this.label15.Text = "Type Grille:";
            // 
            // cmbForme
            // 
            this.cmbForme.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbForme.FormattingEnabled = true;
            this.cmbForme.Items.AddRange(new object[] {
            "Circulaire",
            "Rectângulaire"});
            this.cmbForme.Location = new System.Drawing.Point(21, 169);
            this.cmbForme.Margin = new System.Windows.Forms.Padding(4);
            this.cmbForme.Name = "cmbForme";
            this.cmbForme.Size = new System.Drawing.Size(237, 26);
            this.cmbForme.TabIndex = 12;
            this.cmbForme.Text = "Selectionner la forme";
            this.cmbForme.TextChanged += new System.EventHandler(this.cmbForme_TextChanged);
            // 
            // txtForme
            // 
            this.txtForme.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtForme.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtForme.Location = new System.Drawing.Point(370, 169);
            this.txtForme.Margin = new System.Windows.Forms.Padding(4);
            this.txtForme.Name = "txtForme";
            this.txtForme.Size = new System.Drawing.Size(140, 24);
            this.txtForme.TabIndex = 14;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(243, 139);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(124, 18);
            this.label13.TabIndex = 10;
            this.label13.Text = "Coef. Colmatage:";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(273, 176);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(96, 18);
            this.label14.TabIndex = 13;
            this.label14.Text = "Coef. Forme:";
            // 
            // txtAngle
            // 
            this.txtAngle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAngle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAngle.Location = new System.Drawing.Point(116, 209);
            this.txtAngle.Margin = new System.Windows.Forms.Padding(4);
            this.txtAngle.Name = "txtAngle";
            this.txtAngle.Size = new System.Drawing.Size(143, 24);
            this.txtAngle.TabIndex = 16;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(63, 214);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(48, 18);
            this.label6.TabIndex = 15;
            this.label6.Text = "Ângle:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(269, 214);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(95, 18);
            this.label5.TabIndex = 17;
            this.label5.Text = "Tirant d\'eaux:";
            // 
            // txtDebitPointe
            // 
            this.txtDebitPointe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDebitPointe.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDebitPointe.Location = new System.Drawing.Point(116, 137);
            this.txtDebitPointe.Margin = new System.Windows.Forms.Padding(4);
            this.txtDebitPointe.Name = "txtDebitPointe";
            this.txtDebitPointe.Size = new System.Drawing.Size(120, 24);
            this.txtDebitPointe.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(17, 139);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(92, 18);
            this.label4.TabIndex = 8;
            this.label4.Text = "Débit Pointe:";
            // 
            // txtVitesse
            // 
            this.txtVitesse.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVitesse.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVitesse.Location = new System.Drawing.Point(116, 101);
            this.txtVitesse.Margin = new System.Windows.Forms.Padding(4);
            this.txtVitesse.Name = "txtVitesse";
            this.txtVitesse.Size = new System.Drawing.Size(395, 24);
            this.txtVitesse.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 103);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(103, 18);
            this.label3.TabIndex = 6;
            this.label3.Text = "Vitesse Fluide:";
            // 
            // txtEspacelibre
            // 
            this.txtEspacelibre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEspacelibre.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEspacelibre.Location = new System.Drawing.Point(116, 65);
            this.txtEspacelibre.Margin = new System.Windows.Forms.Padding(4);
            this.txtEspacelibre.Name = "txtEspacelibre";
            this.txtEspacelibre.Size = new System.Drawing.Size(395, 24);
            this.txtEspacelibre.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(10, 67);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 18);
            this.label2.TabIndex = 4;
            this.label2.Text = "Espace Libre:";
            // 
            // txtEpaisseur
            // 
            this.txtEpaisseur.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEpaisseur.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEpaisseur.Location = new System.Drawing.Point(426, 24);
            this.txtEpaisseur.Margin = new System.Windows.Forms.Padding(4);
            this.txtEpaisseur.Name = "txtEpaisseur";
            this.txtEpaisseur.Size = new System.Drawing.Size(84, 24);
            this.txtEpaisseur.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(296, 29);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(114, 18);
            this.label1.TabIndex = 2;
            this.label1.Text = "Épaisseur Barr.:";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.groupBox2.Controls.Add(this.button3);
            this.groupBox2.Controls.Add(this.btnAnnuler);
            this.groupBox2.Controls.Add(this.btnCalculer);
            this.groupBox2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(582, 18);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(154, 251);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Opérations";
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.GreenYellow;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(15, 176);
            this.button3.Margin = new System.Windows.Forms.Padding(4);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(122, 40);
            this.button3.TabIndex = 2;
            this.button3.Text = "Imprimer";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.BackColor = System.Drawing.Color.Red;
            this.btnAnnuler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnnuler.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAnnuler.Location = new System.Drawing.Point(15, 101);
            this.btnAnnuler.Margin = new System.Windows.Forms.Padding(4);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(122, 48);
            this.btnAnnuler.TabIndex = 1;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.UseVisualStyleBackColor = false;
            // 
            // btnCalculer
            // 
            this.btnCalculer.BackColor = System.Drawing.Color.Yellow;
            this.btnCalculer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalculer.Location = new System.Drawing.Point(15, 29);
            this.btnCalculer.Margin = new System.Windows.Forms.Padding(4);
            this.btnCalculer.Name = "btnCalculer";
            this.btnCalculer.Size = new System.Drawing.Size(122, 41);
            this.btnCalculer.TabIndex = 0;
            this.btnCalculer.Text = "Calculer";
            this.btnCalculer.UseVisualStyleBackColor = false;
            this.btnCalculer.Click += new System.EventHandler(this.btnCalculer_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.groupBox4.Controls.Add(this.lblRapport);
            this.groupBox4.Controls.Add(this.lblSurface);
            this.groupBox4.Controls.Add(this.label12);
            this.groupBox4.Controls.Add(this.lblPerteCharde);
            this.groupBox4.Controls.Add(this.label11);
            this.groupBox4.Controls.Add(this.lblHauteurMax);
            this.groupBox4.Controls.Add(this.label10);
            this.groupBox4.Controls.Add(this.label9);
            this.groupBox4.Controls.Add(this.lblLargeur);
            this.groupBox4.Controls.Add(this.label8);
            this.groupBox4.Controls.Add(this.lblLongueur);
            this.groupBox4.Controls.Add(this.label7);
            this.groupBox4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(19, 276);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox4.Size = new System.Drawing.Size(717, 103);
            this.groupBox4.TabIndex = 0;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Résultats";
            // 
            // lblRapport
            // 
            this.lblRapport.AutoSize = true;
            this.lblRapport.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRapport.ForeColor = System.Drawing.Color.Green;
            this.lblRapport.Location = new System.Drawing.Point(243, 103);
            this.lblRapport.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRapport.Name = "lblRapport";
            this.lblRapport.Size = new System.Drawing.Size(68, 18);
            this.lblRapport.TabIndex = 4;
            this.lblRapport.Text = "Rapport";
            this.lblRapport.Visible = false;
            // 
            // lblSurface
            // 
            this.lblSurface.AutoSize = true;
            this.lblSurface.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSurface.ForeColor = System.Drawing.Color.Green;
            this.lblSurface.Location = new System.Drawing.Point(560, 103);
            this.lblSurface.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSurface.Name = "lblSurface";
            this.lblSurface.Size = new System.Drawing.Size(66, 18);
            this.lblSurface.TabIndex = 3;
            this.lblSurface.Text = "Surface";
            this.lblSurface.Visible = false;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(30, 103);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(189, 18);
            this.label12.TabIndex = 0;
            this.label12.Text = "Rapport Epaisseur Espace:";
            this.label12.Visible = false;
            // 
            // lblPerteCharde
            // 
            this.lblPerteCharde.AutoSize = true;
            this.lblPerteCharde.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPerteCharde.ForeColor = System.Drawing.Color.Green;
            this.lblPerteCharde.Location = new System.Drawing.Point(558, 29);
            this.lblPerteCharde.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPerteCharde.Name = "lblPerteCharde";
            this.lblPerteCharde.Size = new System.Drawing.Size(102, 18);
            this.lblPerteCharde.TabIndex = 5;
            this.lblPerteCharde.Text = "PerteCharde";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(480, 103);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(63, 18);
            this.label11.TabIndex = 0;
            this.label11.Text = "Surface:";
            this.label11.Visible = false;
            // 
            // lblHauteurMax
            // 
            this.lblHauteurMax.AutoSize = true;
            this.lblHauteurMax.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHauteurMax.ForeColor = System.Drawing.Color.Green;
            this.lblHauteurMax.Location = new System.Drawing.Point(559, 66);
            this.lblHauteurMax.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHauteurMax.Name = "lblHauteurMax";
            this.lblHauteurMax.Size = new System.Drawing.Size(98, 18);
            this.lblHauteurMax.TabIndex = 2;
            this.lblHauteurMax.Text = "HauteurMax";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(438, 29);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(99, 18);
            this.label10.TabIndex = 0;
            this.label10.Text = "Perte Charge:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(437, 66);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(100, 18);
            this.label9.TabIndex = 0;
            this.label9.Text = "Hauteur Max.:";
            // 
            // lblLargeur
            // 
            this.lblLargeur.AutoSize = true;
            this.lblLargeur.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLargeur.ForeColor = System.Drawing.Color.Green;
            this.lblLargeur.Location = new System.Drawing.Point(130, 66);
            this.lblLargeur.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLargeur.Name = "lblLargeur";
            this.lblLargeur.Size = new System.Drawing.Size(65, 18);
            this.lblLargeur.TabIndex = 1;
            this.lblLargeur.Text = "Largeur";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(50, 66);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(62, 18);
            this.label8.TabIndex = 0;
            this.label8.Text = "Largeur:";
            // 
            // lblLongueur
            // 
            this.lblLongueur.AutoSize = true;
            this.lblLongueur.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLongueur.ForeColor = System.Drawing.Color.Green;
            this.lblLongueur.Location = new System.Drawing.Point(130, 29);
            this.lblLongueur.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLongueur.Name = "lblLongueur";
            this.lblLongueur.Size = new System.Drawing.Size(78, 18);
            this.lblLongueur.TabIndex = 0;
            this.lblLongueur.Text = "Longueur";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(36, 29);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(74, 18);
            this.label7.TabIndex = 0;
            this.label7.Text = "Longueur:";
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // frmDegrilleur
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(743, 385);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmDegrilleur";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = ".:. DEGRILLEUR .:.";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox txtAngle;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtDebitPointe;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtVitesse;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtEspacelibre;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtEpaisseur;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btnAnnuler;
        private System.Windows.Forms.Button btnCalculer;
        private System.Windows.Forms.Label lblPerteCharde;
        private System.Windows.Forms.Label lblHauteurMax;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblLargeur;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblLongueur;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblRapport;
        private System.Windows.Forms.Label lblSurface;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.ComboBox cmbForme;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.TextBox txtForme;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox cmbCoefColmatage;
        private System.Windows.Forms.ComboBox cmbTypeGrille;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.ComboBox cmbTirant;
    }
}