namespace EngenhariaHidraulicaESA
{
    partial class frmTuyau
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
            this.btnEffacer = new System.Windows.Forms.Button();
            this.btnAnuler = new System.Windows.Forms.Button();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 90);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Coef. de Manning:";
            // 
            // txtCoefManing
            // 
            this.txtCoefManing.Location = new System.Drawing.Point(112, 86);
            this.txtCoefManing.Name = "txtCoefManing";
            this.txtCoefManing.Size = new System.Drawing.Size(203, 20);
            this.txtCoefManing.TabIndex = 1;
            // 
            // txtDebit
            // 
            this.txtDebit.Location = new System.Drawing.Point(110, 57);
            this.txtDebit.Name = "txtDebit";
            this.txtDebit.Size = new System.Drawing.Size(204, 20);
            this.txtDebit.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(38, 57);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Débit Pointe:";
            // 
            // txtFactUniform
            // 
            this.txtFactUniform.Location = new System.Drawing.Point(111, 115);
            this.txtFactUniform.Name = "txtFactUniform";
            this.txtFactUniform.Size = new System.Drawing.Size(204, 20);
            this.txtFactUniform.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 118);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(96, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Facteur Uniformité:";
            // 
            // txtPenteRaider
            // 
            this.txtPenteRaider.Location = new System.Drawing.Point(111, 141);
            this.txtPenteRaider.Name = "txtPenteRaider";
            this.txtPenteRaider.Size = new System.Drawing.Size(204, 20);
            this.txtPenteRaider.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(34, 144);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(72, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Pente Radier:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(39, 31);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Type Tuyau:";
            // 
            // cmbTypeTuyau
            // 
            this.cmbTypeTuyau.FormattingEnabled = true;
            this.cmbTypeTuyau.Items.AddRange(new object[] {
            "Collecteur",
            "Distributeur 1 Vert-Vert",
            "Repartiteur 1 Vert-Vert",
            "Distributeur 2 Vert-Vert",
            "Repartiteur 2 Vert-Vert",
            "Repartiteur 2 Vert-Horiz",
            "Distributeur 2 Vert-Horiz"});
            this.cmbTypeTuyau.Location = new System.Drawing.Point(110, 27);
            this.cmbTypeTuyau.Name = "cmbTypeTuyau";
            this.cmbTypeTuyau.Size = new System.Drawing.Size(204, 21);
            this.cmbTypeTuyau.TabIndex = 9;
            this.cmbTypeTuyau.Text = "Selectionner le tuyau...";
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
            this.groupBox1.Location = new System.Drawing.Point(8, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(341, 169);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Données";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(12, 197);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(70, 15);
            this.label6.TabIndex = 11;
            this.label6.Text = "Diamètre:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(262, 197);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(45, 15);
            this.label7.TabIndex = 12;
            this.label7.Text = "Débit:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(3, 226);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(79, 15);
            this.label8.TabIndex = 13;
            this.label8.Text = "Vitesse VH:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(226, 226);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(81, 15);
            this.label9.TabIndex = 14;
            this.label9.Text = "Vitesse_Vh:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(4, 257);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(78, 15);
            this.label10.TabIndex = 14;
            this.label10.Text = "Hauteur_h:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(3, 293);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(167, 15);
            this.label11.TabIndex = 14;
            this.label11.Text = "Section Pleine Diamêtre:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(272, 302);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(51, 15);
            this.label12.TabIndex = 14;
            this.label12.Text = "Rayon:";
            // 
            // lblDiametre
            // 
            this.lblDiametre.AutoSize = true;
            this.lblDiametre.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblDiametre.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiametre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblDiametre.Location = new System.Drawing.Point(92, 197);
            this.lblDiametre.Name = "lblDiametre";
            this.lblDiametre.Size = new System.Drawing.Size(0, 15);
            this.lblDiametre.TabIndex = 15;
            // 
            // lblDebit
            // 
            this.lblDebit.AutoSize = true;
            this.lblDebit.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblDebit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDebit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblDebit.Location = new System.Drawing.Point(317, 197);
            this.lblDebit.Name = "lblDebit";
            this.lblDebit.Size = new System.Drawing.Size(0, 15);
            this.lblDebit.TabIndex = 16;
            // 
            // lblVitessVH
            // 
            this.lblVitessVH.AutoSize = true;
            this.lblVitessVH.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblVitessVH.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVitessVH.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblVitessVH.Location = new System.Drawing.Point(92, 226);
            this.lblVitessVH.Name = "lblVitessVH";
            this.lblVitessVH.Size = new System.Drawing.Size(0, 15);
            this.lblVitessVH.TabIndex = 17;
            // 
            // lblVitess_Vh
            // 
            this.lblVitess_Vh.AutoSize = true;
            this.lblVitess_Vh.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblVitess_Vh.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVitess_Vh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblVitess_Vh.Location = new System.Drawing.Point(317, 226);
            this.lblVitess_Vh.Name = "lblVitess_Vh";
            this.lblVitess_Vh.Size = new System.Drawing.Size(0, 15);
            this.lblVitess_Vh.TabIndex = 18;
            // 
            // lblHauteur
            // 
            this.lblHauteur.AutoSize = true;
            this.lblHauteur.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblHauteur.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHauteur.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblHauteur.Location = new System.Drawing.Point(92, 257);
            this.lblHauteur.Name = "lblHauteur";
            this.lblHauteur.Size = new System.Drawing.Size(0, 15);
            this.lblHauteur.TabIndex = 19;
            // 
            // lblsection
            // 
            this.lblsection.AutoSize = true;
            this.lblsection.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblsection.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblsection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblsection.Location = new System.Drawing.Point(176, 293);
            this.lblsection.Name = "lblsection";
            this.lblsection.Size = new System.Drawing.Size(0, 15);
            this.lblsection.TabIndex = 20;
            // 
            // lblRayon
            // 
            this.lblRayon.AutoSize = true;
            this.lblRayon.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblRayon.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRayon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblRayon.Location = new System.Drawing.Point(333, 302);
            this.lblRayon.Name = "lblRayon";
            this.lblRayon.Size = new System.Drawing.Size(0, 15);
            this.lblRayon.TabIndex = 21;
            // 
            // btnCalculer
            // 
            this.btnCalculer.BackColor = System.Drawing.Color.SpringGreen;
            this.btnCalculer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculer.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalculer.Location = new System.Drawing.Point(6, 23);
            this.btnCalculer.Name = "btnCalculer";
            this.btnCalculer.Size = new System.Drawing.Size(99, 42);
            this.btnCalculer.TabIndex = 22;
            this.btnCalculer.Text = "Calculer";
            this.btnCalculer.UseVisualStyleBackColor = false;
            this.btnCalculer.Click += new System.EventHandler(this.btnCalculer_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupBox2.Controls.Add(this.btnEffacer);
            this.groupBox2.Controls.Add(this.btnAnuler);
            this.groupBox2.Controls.Add(this.btnCalculer);
            this.groupBox2.Location = new System.Drawing.Point(356, 13);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(113, 168);
            this.groupBox2.TabIndex = 23;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Opérations";
            // 
            // btnEffacer
            // 
            this.btnEffacer.BackColor = System.Drawing.Color.Red;
            this.btnEffacer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEffacer.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEffacer.Location = new System.Drawing.Point(6, 115);
            this.btnEffacer.Name = "btnEffacer";
            this.btnEffacer.Size = new System.Drawing.Size(99, 44);
            this.btnEffacer.TabIndex = 22;
            this.btnEffacer.Text = "Imprimer";
            this.btnEffacer.UseVisualStyleBackColor = false;
            this.btnEffacer.Click += new System.EventHandler(this.btnEffacer_Click);
            // 
            // btnAnuler
            // 
            this.btnAnuler.BackColor = System.Drawing.Color.Yellow;
            this.btnAnuler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnuler.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAnuler.Location = new System.Drawing.Point(6, 68);
            this.btnAnuler.Name = "btnAnuler";
            this.btnAnuler.Size = new System.Drawing.Size(99, 43);
            this.btnAnuler.TabIndex = 22;
            this.btnAnuler.Text = "Annuler";
            this.btnAnuler.UseVisualStyleBackColor = false;
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // frmTuyau
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(473, 326);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.lblRayon);
            this.Controls.Add(this.lblsection);
            this.Controls.Add(this.lblHauteur);
            this.Controls.Add(this.lblVitess_Vh);
            this.Controls.Add(this.lblVitessVH);
            this.Controls.Add(this.lblDebit);
            this.Controls.Add(this.lblDiametre);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmTuyau";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = ".:. Tuyau .:.";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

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
        private System.Windows.Forms.Button btnEffacer;
        private System.Windows.Forms.Button btnAnuler;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}

