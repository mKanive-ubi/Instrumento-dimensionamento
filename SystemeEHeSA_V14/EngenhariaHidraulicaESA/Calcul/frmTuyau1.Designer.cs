namespace EngenhariaHidraulicaESA.Calcul
{
    partial class frmTuyau1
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
            this.lblsection = new System.Windows.Forms.Label();
            this.btnCalculer = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnNouveau = new System.Windows.Forms.Button();
            this.btnEffacer = new System.Windows.Forms.Button();
            this.btnAnuler = new System.Windows.Forms.Button();
            this.lblRayon = new System.Windows.Forms.Label();
            this.cmbCoefRigosite = new System.Windows.Forms.ComboBox();
            this.label21 = new System.Windows.Forms.Label();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.label20 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.lblDiametre = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txtEpslon = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lblHauteur = new System.Windows.Forms.Label();
            this.lblVitess_Vh = new System.Windows.Forms.Label();
            this.lblVitessVH = new System.Windows.Forms.Label();
            this.lblDebit = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.txtRho = new System.Windows.Forms.TextBox();
            this.label23 = new System.Windows.Forms.Label();
            this.txtCoefManing = new System.Windows.Forms.TextBox();
            this.cmbNbreTube = new System.Windows.Forms.ComboBox();
            this.cmbTypeTuyau = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtPenteRaider = new System.Windows.Forms.TextBox();
            this.txtDebit = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtFactUniform = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label25 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.txtRapportDebit = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblsection
            // 
            this.lblsection.AutoSize = true;
            this.lblsection.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblsection.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblsection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblsection.Location = new System.Drawing.Point(340, 546);
            this.lblsection.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblsection.Name = "lblsection";
            this.lblsection.Size = new System.Drawing.Size(0, 18);
            this.lblsection.TabIndex = 27;
            this.lblsection.Visible = false;
            // 
            // btnCalculer
            // 
            this.btnCalculer.BackColor = System.Drawing.Color.Yellow;
            this.btnCalculer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculer.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalculer.Location = new System.Drawing.Point(19, 114);
            this.btnCalculer.Margin = new System.Windows.Forms.Padding(6);
            this.btnCalculer.Name = "btnCalculer";
            this.btnCalculer.Size = new System.Drawing.Size(120, 50);
            this.btnCalculer.TabIndex = 1;
            this.btnCalculer.Text = "Calculer";
            this.btnCalculer.UseVisualStyleBackColor = false;
            this.btnCalculer.Click += new System.EventHandler(this.btnCalculer_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupBox2.Controls.Add(this.btnNouveau);
            this.groupBox2.Controls.Add(this.btnEffacer);
            this.groupBox2.Controls.Add(this.btnAnuler);
            this.groupBox2.Controls.Add(this.btnCalculer);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(724, 15);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(6);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(6);
            this.groupBox2.Size = new System.Drawing.Size(156, 350);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Opérations";
            // 
            // btnNouveau
            // 
            this.btnNouveau.BackColor = System.Drawing.Color.Snow;
            this.btnNouveau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNouveau.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNouveau.Location = new System.Drawing.Point(19, 42);
            this.btnNouveau.Margin = new System.Windows.Forms.Padding(4);
            this.btnNouveau.Name = "btnNouveau";
            this.btnNouveau.Size = new System.Drawing.Size(120, 50);
            this.btnNouveau.TabIndex = 0;
            this.btnNouveau.Text = "Nouveau";
            this.btnNouveau.UseVisualStyleBackColor = false;
            this.btnNouveau.Click += new System.EventHandler(this.btnNouveau_Click);
            // 
            // btnEffacer
            // 
            this.btnEffacer.BackColor = System.Drawing.Color.Lime;
            this.btnEffacer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEffacer.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEffacer.Location = new System.Drawing.Point(19, 260);
            this.btnEffacer.Margin = new System.Windows.Forms.Padding(6);
            this.btnEffacer.Name = "btnEffacer";
            this.btnEffacer.Size = new System.Drawing.Size(120, 50);
            this.btnEffacer.TabIndex = 3;
            this.btnEffacer.Text = "Imprimer";
            this.btnEffacer.UseVisualStyleBackColor = false;
            this.btnEffacer.Click += new System.EventHandler(this.btnEffacer_Click);
            // 
            // btnAnuler
            // 
            this.btnAnuler.BackColor = System.Drawing.Color.Red;
            this.btnAnuler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnuler.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAnuler.Location = new System.Drawing.Point(19, 187);
            this.btnAnuler.Margin = new System.Windows.Forms.Padding(6);
            this.btnAnuler.Name = "btnAnuler";
            this.btnAnuler.Size = new System.Drawing.Size(120, 50);
            this.btnAnuler.TabIndex = 2;
            this.btnAnuler.Text = "Annuler";
            this.btnAnuler.UseVisualStyleBackColor = false;
            this.btnAnuler.Click += new System.EventHandler(this.btnAnuler_Click);
            // 
            // lblRayon
            // 
            this.lblRayon.AutoSize = true;
            this.lblRayon.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblRayon.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRayon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblRayon.Location = new System.Drawing.Point(654, 563);
            this.lblRayon.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRayon.Name = "lblRayon";
            this.lblRayon.Size = new System.Drawing.Size(0, 18);
            this.lblRayon.TabIndex = 28;
            // 
            // cmbCoefRigosite
            // 
            this.cmbCoefRigosite.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCoefRigosite.FormattingEnabled = true;
            this.cmbCoefRigosite.Items.AddRange(new object[] {
            "10",
            "20",
            "30",
            "40",
            "50",
            "60",
            "70",
            "80",
            "90",
            "100"});
            this.cmbCoefRigosite.Location = new System.Drawing.Point(167, 154);
            this.cmbCoefRigosite.Name = "cmbCoefRigosite";
            this.cmbCoefRigosite.Size = new System.Drawing.Size(177, 33);
            this.cmbCoefRigosite.TabIndex = 7;
            this.cmbCoefRigosite.Text = "Sélectionner ...";
            this.cmbCoefRigosite.SelectedIndexChanged += new System.EventHandler(this.cmbCoefRigosite_SelectedIndexChanged);
            this.cmbCoefRigosite.Enter += new System.EventHandler(this.cmbCoefRigosite_Enter);
            this.cmbCoefRigosite.Leave += new System.EventHandler(this.cmbCoefRigosite_Leave);
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(10, 158);
            this.label21.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(139, 25);
            this.label21.TabIndex = 6;
            this.label21.Text = "Coef. rugosité:";
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.ForeColor = System.Drawing.Color.Navy;
            this.label20.Location = new System.Drawing.Point(654, 191);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(36, 19);
            this.label20.TabIndex = 23;
            this.label20.Text = "s.u.";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(657, 75);
            this.label10.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(103, 25);
            this.label10.TabIndex = 3;
            this.label10.Text = "Hauteur h:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(380, 75);
            this.label9.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(113, 25);
            this.label9.TabIndex = 8;
            this.label9.Text = "Vitesse Vh:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(63, 75);
            this.label8.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(116, 25);
            this.label8.TabIndex = 2;
            this.label8.Text = "Vitesse VH:";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(83, 34);
            this.label6.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(96, 25);
            this.label6.TabIndex = 0;
            this.label6.Text = "Diamètre:";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.ForeColor = System.Drawing.Color.Navy;
            this.label19.Location = new System.Drawing.Point(654, 327);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(36, 19);
            this.label19.TabIndex = 20;
            this.label19.Text = "s.u.";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(382, 158);
            this.label18.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(135, 25);
            this.label18.TabIndex = 16;
            this.label18.Text = "Taux remplis.:";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(365, 292);
            this.label17.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(152, 25);
            this.label17.TabIndex = 12;
            this.label17.Text = "Rapport des vit.:";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.Navy;
            this.label16.Location = new System.Drawing.Point(304, 323);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(40, 19);
            this.label16.TabIndex = 22;
            this.label16.Text = "m/m";
            // 
            // lblDiametre
            // 
            this.lblDiametre.AutoSize = true;
            this.lblDiametre.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblDiametre.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiametre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblDiametre.Location = new System.Drawing.Point(201, 34);
            this.lblDiametre.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDiametre.Name = "lblDiametre";
            this.lblDiametre.Size = new System.Drawing.Size(0, 25);
            this.lblDiametre.TabIndex = 1;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.Navy;
            this.label15.Location = new System.Drawing.Point(308, 259);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(36, 19);
            this.label15.TabIndex = 21;
            this.label15.Text = "s.u.";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.Navy;
            this.label14.Location = new System.Drawing.Point(308, 191);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(36, 19);
            this.label14.TabIndex = 18;
            this.label14.Text = "s.u.";
            // 
            // txtEpslon
            // 
            this.txtEpslon.Enabled = false;
            this.txtEpslon.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEpslon.Location = new System.Drawing.Point(530, 289);
            this.txtEpslon.Margin = new System.Windows.Forms.Padding(6);
            this.txtEpslon.Name = "txtEpslon";
            this.txtEpslon.ReadOnly = true;
            this.txtEpslon.Size = new System.Drawing.Size(160, 30);
            this.txtEpslon.TabIndex = 13;
            this.txtEpslon.Text = "Valeur sortie...";
            this.txtEpslon.Enter += new System.EventHandler(this.txtEpslon_Enter);
            this.txtEpslon.Leave += new System.EventHandler(this.txtEpslon_Leave);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lblHauteur);
            this.groupBox3.Controls.Add(this.lblVitess_Vh);
            this.groupBox3.Controls.Add(this.lblVitessVH);
            this.groupBox3.Controls.Add(this.lblDebit);
            this.groupBox3.Controls.Add(this.lblDiametre);
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(4, 374);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(876, 110);
            this.groupBox3.TabIndex = 24;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Résultats";
            this.groupBox3.Enter += new System.EventHandler(this.groupBox3_Enter);
            // 
            // lblHauteur
            // 
            this.lblHauteur.AutoSize = true;
            this.lblHauteur.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblHauteur.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHauteur.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblHauteur.Location = new System.Drawing.Point(782, 75);
            this.lblHauteur.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblHauteur.Name = "lblHauteur";
            this.lblHauteur.Size = new System.Drawing.Size(0, 25);
            this.lblHauteur.TabIndex = 4;
            // 
            // lblVitess_Vh
            // 
            this.lblVitess_Vh.AutoSize = true;
            this.lblVitess_Vh.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblVitess_Vh.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVitess_Vh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblVitess_Vh.Location = new System.Drawing.Point(517, 75);
            this.lblVitess_Vh.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblVitess_Vh.Name = "lblVitess_Vh";
            this.lblVitess_Vh.Size = new System.Drawing.Size(0, 25);
            this.lblVitess_Vh.TabIndex = 9;
            // 
            // lblVitessVH
            // 
            this.lblVitessVH.AutoSize = true;
            this.lblVitessVH.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblVitessVH.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVitessVH.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblVitessVH.Location = new System.Drawing.Point(201, 75);
            this.lblVitessVH.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblVitessVH.Name = "lblVitessVH";
            this.lblVitessVH.Size = new System.Drawing.Size(0, 25);
            this.lblVitessVH.TabIndex = 5;
            // 
            // lblDebit
            // 
            this.lblDebit.AutoSize = true;
            this.lblDebit.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblDebit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDebit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblDebit.Location = new System.Drawing.Point(517, 34);
            this.lblDebit.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDebit.Name = "lblDebit";
            this.lblDebit.Size = new System.Drawing.Size(0, 25);
            this.lblDebit.TabIndex = 7;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(395, 34);
            this.label7.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(98, 25);
            this.label7.TabIndex = 6;
            this.label7.Text = "Débit QH:";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.ForeColor = System.Drawing.Color.Navy;
            this.label22.Location = new System.Drawing.Point(654, 130);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(36, 19);
            this.label22.TabIndex = 19;
            this.label22.Text = "s.u.";
            // 
            // txtRho
            // 
            this.txtRho.Enabled = false;
            this.txtRho.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRho.Location = new System.Drawing.Point(530, 155);
            this.txtRho.Margin = new System.Windows.Forms.Padding(6);
            this.txtRho.Name = "txtRho";
            this.txtRho.ReadOnly = true;
            this.txtRho.Size = new System.Drawing.Size(160, 30);
            this.txtRho.TabIndex = 17;
            this.txtRho.Text = "Valeur sortie...";
            this.txtRho.Enter += new System.EventHandler(this.txtRho_Enter);
            this.txtRho.Leave += new System.EventHandler(this.txtRho_Leave);
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.ForeColor = System.Drawing.Color.Navy;
            this.label23.Location = new System.Drawing.Point(646, 73);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(44, 19);
            this.label23.TabIndex = 6;
            this.label23.Text = "m3/s";
            // 
            // txtCoefManing
            // 
            this.txtCoefManing.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCoefManing.Location = new System.Drawing.Point(530, 99);
            this.txtCoefManing.Margin = new System.Windows.Forms.Padding(6);
            this.txtCoefManing.Name = "txtCoefManing";
            this.txtCoefManing.ReadOnly = true;
            this.txtCoefManing.Size = new System.Drawing.Size(160, 30);
            this.txtCoefManing.TabIndex = 9;
            // 
            // cmbNbreTube
            // 
            this.cmbNbreTube.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbNbreTube.FormattingEnabled = true;
            this.cmbNbreTube.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10"});
            this.cmbNbreTube.Location = new System.Drawing.Point(167, 98);
            this.cmbNbreTube.Margin = new System.Windows.Forms.Padding(6);
            this.cmbNbreTube.Name = "cmbNbreTube";
            this.cmbNbreTube.Size = new System.Drawing.Size(177, 33);
            this.cmbNbreTube.TabIndex = 3;
            this.cmbNbreTube.Text = "Sélectionner ...";
            this.cmbNbreTube.Enter += new System.EventHandler(this.cmbNbreTube_Enter);
            this.cmbNbreTube.Leave += new System.EventHandler(this.cmbNbreTube_Leave);
            // 
            // cmbTypeTuyau
            // 
            this.cmbTypeTuyau.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTypeTuyau.FormattingEnabled = true;
            this.cmbTypeTuyau.Items.AddRange(new object[] {
            "Collecteur",
            "Distributeur 1 Vertical",
            "Repartiteur 1 Vertical",
            "Distributeur 2 Vertical",
            "Repartiteur 2 Vertical",
            "Repartiteur 2 Horizontal",
            "Distributeur 2 Horizontal"});
            this.cmbTypeTuyau.Location = new System.Drawing.Point(167, 38);
            this.cmbTypeTuyau.Margin = new System.Windows.Forms.Padding(6);
            this.cmbTypeTuyau.Name = "cmbTypeTuyau";
            this.cmbTypeTuyau.Size = new System.Drawing.Size(218, 33);
            this.cmbTypeTuyau.TabIndex = 1;
            this.cmbTypeTuyau.Text = "Sélectionner ...";
            this.cmbTypeTuyau.SelectedIndexChanged += new System.EventHandler(this.cmbTypeTuyau_SelectedIndexChanged);
            this.cmbTypeTuyau.Enter += new System.EventHandler(this.cmbTypeTuyau_Enter);
            this.cmbTypeTuyau.Leave += new System.EventHandler(this.cmbTypeTuyau_Leave);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(371, 102);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(146, 25);
            this.label1.TabIndex = 8;
            this.label1.Text = "Coef. Manning:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(25, 42);
            this.label5.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(124, 25);
            this.label5.TabIndex = 0;
            this.label5.Text = "Type Tuyau:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(23, 102);
            this.label13.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(126, 25);
            this.label13.TabIndex = 2;
            this.label13.Text = "Nbre. Tubes:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(394, 42);
            this.label2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(123, 25);
            this.label2.TabIndex = 4;
            this.label2.Text = "Débit Pointe:";
            // 
            // txtPenteRaider
            // 
            this.txtPenteRaider.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPenteRaider.Location = new System.Drawing.Point(167, 289);
            this.txtPenteRaider.Margin = new System.Windows.Forms.Padding(6);
            this.txtPenteRaider.Name = "txtPenteRaider";
            this.txtPenteRaider.Size = new System.Drawing.Size(177, 30);
            this.txtPenteRaider.TabIndex = 15;
            this.txtPenteRaider.Text = "Taper ...";
            this.txtPenteRaider.Enter += new System.EventHandler(this.txtPenteRaider_Enter);
            this.txtPenteRaider.Leave += new System.EventHandler(this.txtPenteRaider_Leave);
            // 
            // txtDebit
            // 
            this.txtDebit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDebit.Location = new System.Drawing.Point(530, 39);
            this.txtDebit.Margin = new System.Windows.Forms.Padding(6);
            this.txtDebit.Name = "txtDebit";
            this.txtDebit.Size = new System.Drawing.Size(160, 30);
            this.txtDebit.TabIndex = 5;
            this.txtDebit.Text = "Taper ...";
            this.txtDebit.Enter += new System.EventHandler(this.txtDebit_Enter);
            this.txtDebit.Leave += new System.EventHandler(this.txtDebit_Leave);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(19, 292);
            this.label4.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(130, 25);
            this.label4.TabIndex = 14;
            this.label4.Text = "Pente Radier:";
            // 
            // txtFactUniform
            // 
            this.txtFactUniform.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFactUniform.Location = new System.Drawing.Point(167, 222);
            this.txtFactUniform.Margin = new System.Windows.Forms.Padding(6);
            this.txtFactUniform.Name = "txtFactUniform";
            this.txtFactUniform.ReadOnly = true;
            this.txtFactUniform.Size = new System.Drawing.Size(177, 30);
            this.txtFactUniform.TabIndex = 11;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(532, 563);
            this.label12.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(61, 18);
            this.label12.TabIndex = 25;
            this.label12.Text = "Rayon:";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.groupBox1.Controls.Add(this.cmbCoefRigosite);
            this.groupBox1.Controls.Add(this.label21);
            this.groupBox1.Controls.Add(this.label20);
            this.groupBox1.Controls.Add(this.label25);
            this.groupBox1.Controls.Add(this.label19);
            this.groupBox1.Controls.Add(this.label18);
            this.groupBox1.Controls.Add(this.label24);
            this.groupBox1.Controls.Add(this.label17);
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.label22);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.txtRapportDebit);
            this.groupBox1.Controls.Add(this.txtEpslon);
            this.groupBox1.Controls.Add(this.txtRho);
            this.groupBox1.Controls.Add(this.label23);
            this.groupBox1.Controls.Add(this.txtCoefManing);
            this.groupBox1.Controls.Add(this.cmbNbreTube);
            this.groupBox1.Controls.Add(this.cmbTypeTuyau);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtPenteRaider);
            this.groupBox1.Controls.Add(this.txtDebit);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtFactUniform);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(4, 5);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(6);
            this.groupBox1.Size = new System.Drawing.Size(718, 360);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Données";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label25.ForeColor = System.Drawing.Color.Navy;
            this.label25.Location = new System.Drawing.Point(654, 259);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(36, 19);
            this.label25.TabIndex = 20;
            this.label25.Text = "s.u.";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(374, 225);
            this.label24.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(143, 25);
            this.label24.TabIndex = 12;
            this.label24.Text = "Rapport débits:";
            // 
            // txtRapportDebit
            // 
            this.txtRapportDebit.Enabled = false;
            this.txtRapportDebit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRapportDebit.Location = new System.Drawing.Point(530, 222);
            this.txtRapportDebit.Margin = new System.Windows.Forms.Padding(6);
            this.txtRapportDebit.Name = "txtRapportDebit";
            this.txtRapportDebit.ReadOnly = true;
            this.txtRapportDebit.Size = new System.Drawing.Size(160, 30);
            this.txtRapportDebit.TabIndex = 13;
            this.txtRapportDebit.Text = "Valeur sortie...";
            this.txtRapportDebit.Enter += new System.EventHandler(this.txtEpslon_Enter);
            this.txtRapportDebit.Leave += new System.EventHandler(this.txtEpslon_Leave);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(21, 225);
            this.label3.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(128, 25);
            this.label3.TabIndex = 10;
            this.label3.Text = "Facteur Unif.:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(-6, 546);
            this.label11.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(194, 18);
            this.label11.TabIndex = 26;
            this.label11.Text = "Section Pleine Diamêtre:";
            this.label11.Visible = false;
            // 
            // frmTuyau1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(885, 489);
            this.Controls.Add(this.lblsection);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.lblRayon);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label11);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "frmTuyau1";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = ".:. CALCUL TUYAU .:.";
            this.Load += new System.EventHandler(this.frmTuyau1_Load_1);
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblsection;
        private System.Windows.Forms.Button btnCalculer;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnEffacer;
        private System.Windows.Forms.Button btnAnuler;
        private System.Windows.Forms.Label lblRayon;
        private System.Windows.Forms.ComboBox cmbCoefRigosite;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label lblHauteur;
        private System.Windows.Forms.Label lblVitess_Vh;
        private System.Windows.Forms.Label lblVitessVH;
        private System.Windows.Forms.Label lblDebit;
        private System.Windows.Forms.Label lblDiametre;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtEpslon;
        private System.Windows.Forms.TextBox txtRho;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox txtCoefManing;
        private System.Windows.Forms.ComboBox cmbNbreTube;
        private System.Windows.Forms.ComboBox cmbTypeTuyau;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtPenteRaider;
        private System.Windows.Forms.TextBox txtDebit;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtFactUniform;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btnNouveau;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.TextBox txtRapportDebit;
    }
}