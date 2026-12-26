namespace EngenhariaHidraulicaESA
{
    partial class frmActivite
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
            this.txtActivite = new System.Windows.Forms.TextBox();
            this.txtUnite = new System.Windows.Forms.TextBox();
            this.cmbTypeActivite = new System.Windows.Forms.ComboBox();
            this.btnGarder = new System.Windows.Forms.Button();
            this.btnCanceler = new System.Windows.Forms.Button();
            this.btnType = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.IDActiv = new System.Windows.Forms.TextBox();
            this.IDTypeA = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // txtActivite
            // 
            this.txtActivite.Location = new System.Drawing.Point(1, 113);
            this.txtActivite.Margin = new System.Windows.Forms.Padding(4);
            this.txtActivite.Name = "txtActivite";
            this.txtActivite.Size = new System.Drawing.Size(550, 24);
            this.txtActivite.TabIndex = 0;
            // 
            // txtUnite
            // 
            this.txtUnite.Location = new System.Drawing.Point(1, 180);
            this.txtUnite.Margin = new System.Windows.Forms.Padding(4);
            this.txtUnite.Name = "txtUnite";
            this.txtUnite.Size = new System.Drawing.Size(550, 24);
            this.txtUnite.TabIndex = 1;
            // 
            // cmbTypeActivite
            // 
            this.cmbTypeActivite.FormattingEnabled = true;
            this.cmbTypeActivite.Location = new System.Drawing.Point(1, 44);
            this.cmbTypeActivite.Margin = new System.Windows.Forms.Padding(4);
            this.cmbTypeActivite.Name = "cmbTypeActivite";
            this.cmbTypeActivite.Size = new System.Drawing.Size(428, 26);
            this.cmbTypeActivite.TabIndex = 2;
            // 
            // btnGarder
            // 
            this.btnGarder.BackColor = System.Drawing.Color.GreenYellow;
            this.btnGarder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGarder.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGarder.Location = new System.Drawing.Point(280, 217);
            this.btnGarder.Margin = new System.Windows.Forms.Padding(4);
            this.btnGarder.Name = "btnGarder";
            this.btnGarder.Size = new System.Drawing.Size(125, 43);
            this.btnGarder.TabIndex = 3;
            this.btnGarder.Text = "Garder";
            this.btnGarder.UseVisualStyleBackColor = false;
            this.btnGarder.Click += new System.EventHandler(this.btnGarder_Click);
            // 
            // btnCanceler
            // 
            this.btnCanceler.BackColor = System.Drawing.Color.Red;
            this.btnCanceler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCanceler.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCanceler.Location = new System.Drawing.Point(426, 217);
            this.btnCanceler.Margin = new System.Windows.Forms.Padding(4);
            this.btnCanceler.Name = "btnCanceler";
            this.btnCanceler.Size = new System.Drawing.Size(125, 43);
            this.btnCanceler.TabIndex = 3;
            this.btnCanceler.Text = "Annuler";
            this.btnCanceler.UseVisualStyleBackColor = false;
            this.btnCanceler.Click += new System.EventHandler(this.btnCanceler_Click);
            // 
            // btnType
            // 
            this.btnType.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnType.Location = new System.Drawing.Point(441, 43);
            this.btnType.Margin = new System.Windows.Forms.Padding(4);
            this.btnType.Name = "btnType";
            this.btnType.Size = new System.Drawing.Size(112, 28);
            this.btnType.TabIndex = 4;
            this.btnType.Text = "Type Activ.";
            this.btnType.UseVisualStyleBackColor = false;
            this.btnType.Click += new System.EventHandler(this.btnType_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1, 18);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 18);
            this.label1.TabIndex = 5;
            this.label1.Text = "Type Activité:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(1, 91);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 18);
            this.label2.TabIndex = 5;
            this.label2.Text = "Activité:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(1, 158);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 18);
            this.label3.TabIndex = 5;
            this.label3.Text = "Unité:";
            // 
            // IDActiv
            // 
            this.IDActiv.Location = new System.Drawing.Point(836, 88);
            this.IDActiv.Margin = new System.Windows.Forms.Padding(4);
            this.IDActiv.Name = "IDActiv";
            this.IDActiv.Size = new System.Drawing.Size(95, 24);
            this.IDActiv.TabIndex = 6;
            // 
            // IDTypeA
            // 
            this.IDTypeA.Location = new System.Drawing.Point(836, 148);
            this.IDTypeA.Margin = new System.Windows.Forms.Padding(4);
            this.IDTypeA.Name = "IDTypeA";
            this.IDTypeA.ReadOnly = true;
            this.IDTypeA.Size = new System.Drawing.Size(95, 24);
            this.IDTypeA.TabIndex = 6;
            // 
            // frmActivite
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(560, 266);
            this.Controls.Add(this.IDTypeA);
            this.Controls.Add(this.IDActiv);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnType);
            this.Controls.Add(this.btnCanceler);
            this.Controls.Add(this.btnGarder);
            this.Controls.Add(this.cmbTypeActivite);
            this.Controls.Add(this.txtUnite);
            this.Controls.Add(this.txtActivite);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "frmActivite";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = ".:. Activité .:.";
            this.Load += new System.EventHandler(this.frmActivite_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtActivite;
        private System.Windows.Forms.TextBox txtUnite;
        private System.Windows.Forms.ComboBox cmbTypeActivite;
        private System.Windows.Forms.Button btnGarder;
        private System.Windows.Forms.Button btnCanceler;
        private System.Windows.Forms.Button btnType;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox IDActiv;
        private System.Windows.Forms.TextBox IDTypeA;
    }
}