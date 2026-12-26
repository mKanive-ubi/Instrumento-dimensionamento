namespace EngenhariaHidraulicaESA
{
    partial class frmActiviteDevis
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
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnType = new System.Windows.Forms.Button();
            this.btnCanceler = new System.Windows.Forms.Button();
            this.btnGarder = new System.Windows.Forms.Button();
            this.cmbTypeActivite = new System.Windows.Forms.ComboBox();
            this.txtUnite = new System.Windows.Forms.TextBox();
            this.txtActivite = new System.Windows.Forms.TextBox();
            this.txtIdTypeA = new System.Windows.Forms.TextBox();
            this.txtIdActiv = new System.Windows.Forms.TextBox();
            this.txtPrix = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtObs = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(19, 160);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(27, 13);
            this.label3.TabIndex = 12;
            this.label3.Text = "Prix:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 115);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 13);
            this.label2.TabIndex = 13;
            this.label2.Text = "Activité";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(4, 68);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 13);
            this.label1.TabIndex = 14;
            this.label1.Text = "Type Activité";
            // 
            // btnType
            // 
            this.btnType.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnType.Location = new System.Drawing.Point(372, 65);
            this.btnType.Name = "btnType";
            this.btnType.Size = new System.Drawing.Size(75, 23);
            this.btnType.TabIndex = 11;
            this.btnType.Text = "Type Activ.";
            this.btnType.UseVisualStyleBackColor = false;
            // 
            // btnCanceler
            // 
            this.btnCanceler.BackColor = System.Drawing.Color.Red;
            this.btnCanceler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCanceler.Location = new System.Drawing.Point(364, 278);
            this.btnCanceler.Name = "btnCanceler";
            this.btnCanceler.Size = new System.Drawing.Size(83, 32);
            this.btnCanceler.TabIndex = 9;
            this.btnCanceler.Text = "Canceler";
            this.btnCanceler.UseVisualStyleBackColor = false;
            // 
            // btnGarder
            // 
            this.btnGarder.BackColor = System.Drawing.Color.Green;
            this.btnGarder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGarder.Location = new System.Drawing.Point(275, 278);
            this.btnGarder.Name = "btnGarder";
            this.btnGarder.Size = new System.Drawing.Size(83, 32);
            this.btnGarder.TabIndex = 10;
            this.btnGarder.Text = "Garder";
            this.btnGarder.UseVisualStyleBackColor = false;
            this.btnGarder.Click += new System.EventHandler(this.btnGarder_Click);
            // 
            // cmbTypeActivite
            // 
            this.cmbTypeActivite.FormattingEnabled = true;
            this.cmbTypeActivite.Location = new System.Drawing.Point(79, 65);
            this.cmbTypeActivite.Name = "cmbTypeActivite";
            this.cmbTypeActivite.Size = new System.Drawing.Size(287, 21);
            this.cmbTypeActivite.TabIndex = 8;
            // 
            // txtUnite
            // 
            this.txtUnite.Location = new System.Drawing.Point(324, 153);
            this.txtUnite.Name = "txtUnite";
            this.txtUnite.Size = new System.Drawing.Size(123, 20);
            this.txtUnite.TabIndex = 7;
            // 
            // txtActivite
            // 
            this.txtActivite.Location = new System.Drawing.Point(79, 112);
            this.txtActivite.Name = "txtActivite";
            this.txtActivite.Size = new System.Drawing.Size(368, 20);
            this.txtActivite.TabIndex = 6;
            // 
            // txtIdTypeA
            // 
            this.txtIdTypeA.Location = new System.Drawing.Point(483, 112);
            this.txtIdTypeA.Name = "txtIdTypeA";
            this.txtIdTypeA.ReadOnly = true;
            this.txtIdTypeA.Size = new System.Drawing.Size(65, 20);
            this.txtIdTypeA.TabIndex = 15;
            // 
            // txtIdActiv
            // 
            this.txtIdActiv.Location = new System.Drawing.Point(483, 68);
            this.txtIdActiv.Name = "txtIdActiv";
            this.txtIdActiv.Size = new System.Drawing.Size(65, 20);
            this.txtIdActiv.TabIndex = 16;
            // 
            // txtPrix
            // 
            this.txtPrix.Location = new System.Drawing.Point(79, 153);
            this.txtPrix.Name = "txtPrix";
            this.txtPrix.Size = new System.Drawing.Size(136, 20);
            this.txtPrix.TabIndex = 17;
            this.txtPrix.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(282, 160);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 13);
            this.label4.TabIndex = 12;
            this.label4.Text = "Unité:";
            // 
            // txtObs
            // 
            this.txtObs.Location = new System.Drawing.Point(79, 197);
            this.txtObs.Multiline = true;
            this.txtObs.Name = "txtObs";
            this.txtObs.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtObs.Size = new System.Drawing.Size(368, 75);
            this.txtObs.TabIndex = 17;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 200);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 13);
            this.label5.TabIndex = 12;
            this.label5.Text = "Observation:";
            // 
            // frmActiviteDevis
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(573, 317);
            this.Controls.Add(this.txtObs);
            this.Controls.Add(this.txtPrix);
            this.Controls.Add(this.txtIdTypeA);
            this.Controls.Add(this.txtIdActiv);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnType);
            this.Controls.Add(this.btnCanceler);
            this.Controls.Add(this.btnGarder);
            this.Controls.Add(this.cmbTypeActivite);
            this.Controls.Add(this.txtUnite);
            this.Controls.Add(this.txtActivite);
            this.MaximizeBox = false;
            this.Name = "frmActiviteDevis";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = ".:. Activité Dévis .:.";
            this.Load += new System.EventHandler(this.frmActiviteDevis_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnType;
        private System.Windows.Forms.Button btnCanceler;
        private System.Windows.Forms.Button btnGarder;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        public System.Windows.Forms.ComboBox cmbTypeActivite;
        public System.Windows.Forms.TextBox txtUnite;
        public System.Windows.Forms.TextBox txtActivite;
        public System.Windows.Forms.TextBox txtPrix;
        public System.Windows.Forms.TextBox txtObs;
        public System.Windows.Forms.TextBox txtIdTypeA;
        public System.Windows.Forms.TextBox txtIdActiv;
    }
}