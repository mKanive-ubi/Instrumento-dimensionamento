namespace EngenhariaHidraulicaESA
{
    partial class frmTuyau_111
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtCoefManing = new System.Windows.Forms.TextBox();
            this.txtDebit = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtFactUniform = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtPenteRaider = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbTypeTuyau = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.lblDiametre = new System.Windows.Forms.Label();
            this.lblDebit = new System.Windows.Forms.Label();
            this.lblVitessVH = new System.Windows.Forms.Label();
            this.lblVitess_Vh = new System.Windows.Forms.Label();
            this.lblHauteur = new System.Windows.Forms.Label();
            this.lblsection = new System.Windows.Forms.Label();
            this.lblRayon = new System.Windows.Forms.Label();
            this.btnCalculer = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnImprimer = new System.Windows.Forms.Button();
            this.btnAnuler = new System.Windows.Forms.Button();
            this.btnNouveau = new System.Windows.Forms.Button();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(18, 112);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(240, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Coef. de Manning (s.u.)";
            // 
            // txtCoefManing
            // 
            this.txtCoefManing.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCoefManing.Location = new System.Drawing.Point(22, 141);
            this.txtCoefManing.Margin = new System.Windows.Forms.Padding(4);
            this.txtCoefManing.Name = "txtCoefManing";
            this.txtCoefManing.ReadOnly = true;
            this.txtCoefManing.Size = new System.Drawing.Size(269, 28);
            this.txtCoefManing.TabIndex = 1;
            // 
            // txtDebit
            // 
            this.txtDebit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDebit.Location = new System.Drawing.Point(336, 60);
            this.txtDebit.Margin = new System.Windows.Forms.Padding(4);
            this.txtDebit.Name = "txtDebit";
            this.txtDebit.ReadOnly = true;
            this.txtDebit.Size = new System.Drawing.Size(271, 28);
            this.txtDebit.TabIndex = 3;
            this.txtDebit.Text = "Taper ...";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(331, 31);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(198, 25);
            this.label2.TabIndex = 2;
            this.label2.Text = "Débit Pointe (m3/s)";
            // 
            // txtFactUniform
            // 
            this.txtFactUniform.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFactUniform.Location = new System.Drawing.Point(336, 141);
            this.txtFactUniform.Margin = new System.Windows.Forms.Padding(4);
            this.txtFactUniform.Name = "txtFactUniform";
            this.txtFactUniform.ReadOnly = true;
            this.txtFactUniform.Size = new System.Drawing.Size(271, 28);
            this.txtFactUniform.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(331, 112);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(239, 25);
            this.label3.TabIndex = 4;
            this.label3.Text = "Facteur Uniformité (s.u)";
            // 
            // txtPenteRaider
            // 
            this.txtPenteRaider.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPenteRaider.Location = new System.Drawing.Point(20, 224);
            this.txtPenteRaider.Margin = new System.Windows.Forms.Padding(4);
            this.txtPenteRaider.Name = "txtPenteRaider";
            this.txtPenteRaider.ReadOnly = true;
            this.txtPenteRaider.Size = new System.Drawing.Size(271, 28);
            this.txtPenteRaider.TabIndex = 7;
            this.txtPenteRaider.Text = "Taper ...";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(18, 195);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(199, 25);
            this.label4.TabIndex = 6;
            this.label4.Text = "Pente Radier (m/m)";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(18, 29);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(128, 25);
            this.label5.TabIndex = 8;
            this.label5.Text = "Type Tuyau";
            // 
            // cmbTypeTuyau
            // 
            this.cmbTypeTuyau.Enabled = false;
            this.cmbTypeTuyau.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTypeTuyau.FormattingEnabled = true;
            this.cmbTypeTuyau.Items.AddRange(new object[] {
            "Collecteur",
            "Distributeur 1 Vert-Vert",
            "Repartiteur 1 Vert-Vert",
            "Distributeur 2 Vert-Vert",
            "Repartiteur 2 Vert-Vert",
            "Repartiteur 2 Vert-Horiz",
            "Distributeur 2 Vert-Horiz"});
            this.cmbTypeTuyau.Location = new System.Drawing.Point(22, 58);
            this.cmbTypeTuyau.Margin = new System.Windows.Forms.Padding(4);
            this.cmbTypeTuyau.Name = "cmbTypeTuyau";
            this.cmbTypeTuyau.Size = new System.Drawing.Size(271, 30);
            this.cmbTypeTuyau.TabIndex = 9;
            this.cmbTypeTuyau.Text = "Sélectionner ...";
            this.cmbTypeTuyau.SelectedIndexChanged += new System.EventHandler(this.cmbTypeTuyau_SelectedIndexChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.groupBox1.Controls.Add(this.txtCoefManing);
            this.groupBox1.Controls.Add(this.cmbTypeTuyau);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtPenteRaider);
            this.groupBox1.Controls.Add(this.txtDebit);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtFactUniform);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(11, 15);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(627, 273);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Données";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(30, 35);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(99, 24);
            this.label6.TabIndex = 11;
            this.label6.Text = "Diamètre:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(397, 35);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(64, 24);
            this.label7.TabIndex = 12;
            this.label7.Text = "Débit:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(10, 71);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(119, 24);
            this.label8.TabIndex = 13;
            this.label8.Text = "Vitesse VH:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(340, 71);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(116, 24);
            this.label9.TabIndex = 14;
            this.label9.Text = "Vitesse Vh:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(21, 109);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(108, 24);
            this.label10.TabIndex = 14;
            this.label10.Text = "Hauteur h:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(8, 145);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(121, 24);
            this.label11.TabIndex = 14;
            this.label11.Text = "Section DN:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(386, 109);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(75, 24);
            this.label12.TabIndex = 14;
            this.label12.Text = "Rayon:";
            // 
            // lblDiametre
            // 
            this.lblDiametre.AutoSize = true;
            this.lblDiametre.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblDiametre.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiametre.ForeColor = System.Drawing.Color.Black;
            this.lblDiametre.Location = new System.Drawing.Point(147, 35);
            this.lblDiametre.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDiametre.Name = "lblDiametre";
            this.lblDiametre.Size = new System.Drawing.Size(16, 24);
            this.lblDiametre.TabIndex = 15;
            this.lblDiametre.Text = ".";
            // 
            // lblDebit
            // 
            this.lblDebit.AutoSize = true;
            this.lblDebit.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblDebit.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDebit.ForeColor = System.Drawing.Color.Black;
            this.lblDebit.Location = new System.Drawing.Point(473, 35);
            this.lblDebit.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDebit.Name = "lblDebit";
            this.lblDebit.Size = new System.Drawing.Size(16, 24);
            this.lblDebit.TabIndex = 16;
            this.lblDebit.Text = ".";
            // 
            // lblVitessVH
            // 
            this.lblVitessVH.AutoSize = true;
            this.lblVitessVH.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblVitessVH.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVitessVH.ForeColor = System.Drawing.Color.Black;
            this.lblVitessVH.Location = new System.Drawing.Point(147, 71);
            this.lblVitessVH.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblVitessVH.Name = "lblVitessVH";
            this.lblVitessVH.Size = new System.Drawing.Size(16, 24);
            this.lblVitessVH.TabIndex = 17;
            this.lblVitessVH.Text = ".";
            // 
            // lblVitess_Vh
            // 
            this.lblVitess_Vh.AutoSize = true;
            this.lblVitess_Vh.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblVitess_Vh.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVitess_Vh.ForeColor = System.Drawing.Color.Black;
            this.lblVitess_Vh.Location = new System.Drawing.Point(473, 71);
            this.lblVitess_Vh.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblVitess_Vh.Name = "lblVitess_Vh";
            this.lblVitess_Vh.Size = new System.Drawing.Size(16, 24);
            this.lblVitess_Vh.TabIndex = 18;
            this.lblVitess_Vh.Text = ".";
            // 
            // lblHauteur
            // 
            this.lblHauteur.AutoSize = true;
            this.lblHauteur.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblHauteur.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHauteur.ForeColor = System.Drawing.Color.Black;
            this.lblHauteur.Location = new System.Drawing.Point(147, 109);
            this.lblHauteur.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHauteur.Name = "lblHauteur";
            this.lblHauteur.Size = new System.Drawing.Size(16, 24);
            this.lblHauteur.TabIndex = 19;
            this.lblHauteur.Text = ".";
            // 
            // lblsection
            // 
            this.lblsection.AutoSize = true;
            this.lblsection.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblsection.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblsection.ForeColor = System.Drawing.Color.Black;
            this.lblsection.Location = new System.Drawing.Point(147, 145);
            this.lblsection.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblsection.Name = "lblsection";
            this.lblsection.Size = new System.Drawing.Size(16, 24);
            this.lblsection.TabIndex = 20;
            this.lblsection.Text = ".";
            // 
            // lblRayon
            // 
            this.lblRayon.AutoSize = true;
            this.lblRayon.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblRayon.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRayon.ForeColor = System.Drawing.Color.Black;
            this.lblRayon.Location = new System.Drawing.Point(473, 109);
            this.lblRayon.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRayon.Name = "lblRayon";
            this.lblRayon.Size = new System.Drawing.Size(16, 24);
            this.lblRayon.TabIndex = 21;
            this.lblRayon.Text = ".";
            // 
            // btnCalculer
            // 
            this.btnCalculer.BackColor = System.Drawing.Color.SpringGreen;
            this.btnCalculer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculer.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalculer.Location = new System.Drawing.Point(8, 83);
            this.btnCalculer.Margin = new System.Windows.Forms.Padding(4);
            this.btnCalculer.Name = "btnCalculer";
            this.btnCalculer.Size = new System.Drawing.Size(147, 52);
            this.btnCalculer.TabIndex = 22;
            this.btnCalculer.Text = "Calculer";
            this.btnCalculer.UseVisualStyleBackColor = false;
            this.btnCalculer.Click += new System.EventHandler(this.btnCalculer_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupBox2.Controls.Add(this.btnImprimer);
            this.groupBox2.Controls.Add(this.btnAnuler);
            this.groupBox2.Controls.Add(this.btnNouveau);
            this.groupBox2.Controls.Add(this.btnCalculer);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(646, 15);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(163, 273);
            this.groupBox2.TabIndex = 23;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Opérations";
            // 
            // btnImprimer
            // 
            this.btnImprimer.BackColor = System.Drawing.Color.Red;
            this.btnImprimer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImprimer.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImprimer.Location = new System.Drawing.Point(8, 211);
            this.btnImprimer.Margin = new System.Windows.Forms.Padding(4);
            this.btnImprimer.Name = "btnImprimer";
            this.btnImprimer.Size = new System.Drawing.Size(147, 54);
            this.btnImprimer.TabIndex = 22;
            this.btnImprimer.Text = "Imprimer";
            this.btnImprimer.UseVisualStyleBackColor = false;
            this.btnImprimer.Click += new System.EventHandler(this.btnEffacer_Click);
            // 
            // btnAnuler
            // 
            this.btnAnuler.BackColor = System.Drawing.Color.Yellow;
            this.btnAnuler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnuler.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAnuler.Location = new System.Drawing.Point(8, 143);
            this.btnAnuler.Margin = new System.Windows.Forms.Padding(4);
            this.btnAnuler.Name = "btnAnuler";
            this.btnAnuler.Size = new System.Drawing.Size(147, 53);
            this.btnAnuler.TabIndex = 22;
            this.btnAnuler.Text = "Annuler";
            this.btnAnuler.UseVisualStyleBackColor = false;
            this.btnAnuler.Click += new System.EventHandler(this.btnAnuler_Click);
            // 
            // btnNouveau
            // 
            this.btnNouveau.BackColor = System.Drawing.Color.Snow;
            this.btnNouveau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNouveau.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNouveau.Location = new System.Drawing.Point(8, 19);
            this.btnNouveau.Margin = new System.Windows.Forms.Padding(4);
            this.btnNouveau.Name = "btnNouveau";
            this.btnNouveau.Size = new System.Drawing.Size(147, 52);
            this.btnNouveau.TabIndex = 22;
            this.btnNouveau.Text = "Nouveau";
            this.btnNouveau.UseVisualStyleBackColor = false;
            this.btnNouveau.Click += new System.EventHandler(this.btnNouveau_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.lblRayon);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.lblsection);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.lblHauteur);
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Controls.Add(this.lblVitess_Vh);
            this.groupBox3.Controls.Add(this.label11);
            this.groupBox3.Controls.Add(this.lblVitessVH);
            this.groupBox3.Controls.Add(this.label12);
            this.groupBox3.Controls.Add(this.lblDebit);
            this.groupBox3.Controls.Add(this.lblDiametre);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(12, 295);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(797, 184);
            this.groupBox3.TabIndex = 24;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Résultats";
            // 
            // frmTuyau
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(815, 485);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmTuyau";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = ".:. Tuyau .:.";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCoefManing;
        private System.Windows.Forms.TextBox txtDebit;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtFactUniform;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtPenteRaider;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbTypeTuyau;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label lblDiametre;
        private System.Windows.Forms.Label lblDebit;
        private System.Windows.Forms.Label lblVitessVH;
        private System.Windows.Forms.Label lblVitess_Vh;
        private System.Windows.Forms.Label lblHauteur;
        private System.Windows.Forms.Label lblsection;
        private System.Windows.Forms.Label lblRayon;
        private System.Windows.Forms.Button btnCalculer;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnImprimer;
        private System.Windows.Forms.Button btnAnuler;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnNouveau;
    }
}

