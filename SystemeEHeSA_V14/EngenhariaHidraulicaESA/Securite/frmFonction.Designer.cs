namespace EngenhariaHidraulicaESA
{
    partial class frmFonction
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
            this.btnCanceler = new System.Windows.Forms.Button();
            this.btnGarder = new System.Windows.Forms.Button();
            this.txtNomeFonction = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtIdF = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnCanceler
            // 
            this.btnCanceler.BackColor = System.Drawing.Color.Red;
            this.btnCanceler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCanceler.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCanceler.Location = new System.Drawing.Point(401, 124);
            this.btnCanceler.Margin = new System.Windows.Forms.Padding(4);
            this.btnCanceler.Name = "btnCanceler";
            this.btnCanceler.Size = new System.Drawing.Size(111, 41);
            this.btnCanceler.TabIndex = 4;
            this.btnCanceler.Text = "Annuler";
            this.btnCanceler.UseVisualStyleBackColor = false;
            this.btnCanceler.Click += new System.EventHandler(this.btnCanceler_Click);
            // 
            // btnGarder
            // 
            this.btnGarder.BackColor = System.Drawing.Color.GreenYellow;
            this.btnGarder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGarder.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGarder.Location = new System.Drawing.Point(259, 124);
            this.btnGarder.Margin = new System.Windows.Forms.Padding(4);
            this.btnGarder.Name = "btnGarder";
            this.btnGarder.Size = new System.Drawing.Size(111, 41);
            this.btnGarder.TabIndex = 5;
            this.btnGarder.Text = "Garder";
            this.btnGarder.UseVisualStyleBackColor = false;
            this.btnGarder.Click += new System.EventHandler(this.btnGarder_Click);
            // 
            // txtNomeFonction
            // 
            this.txtNomeFonction.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNomeFonction.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNomeFonction.Location = new System.Drawing.Point(11, 92);
            this.txtNomeFonction.Margin = new System.Windows.Forms.Padding(4);
            this.txtNomeFonction.Name = "txtNomeFonction";
            this.txtNomeFonction.Size = new System.Drawing.Size(494, 24);
            this.txtNomeFonction.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(16, 66);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 18);
            this.label1.TabIndex = 7;
            this.label1.Text = "Fonction:";
            // 
            // txtIdF
            // 
            this.txtIdF.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIdF.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIdF.Location = new System.Drawing.Point(11, 33);
            this.txtIdF.Margin = new System.Windows.Forms.Padding(4);
            this.txtIdF.Name = "txtIdF";
            this.txtIdF.ReadOnly = true;
            this.txtIdF.Size = new System.Drawing.Size(81, 24);
            this.txtIdF.TabIndex = 6;
            this.txtIdF.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(19, 5);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(26, 18);
            this.label2.TabIndex = 7;
            this.label2.Text = "ID:";
            // 
            // frmFonction
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(513, 170);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtIdF);
            this.Controls.Add(this.txtNomeFonction);
            this.Controls.Add(this.btnCanceler);
            this.Controls.Add(this.btnGarder);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "frmFonction";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = ".:. Fonction .:.";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCanceler;
        private System.Windows.Forms.Button btnGarder;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        public System.Windows.Forms.TextBox txtNomeFonction;
        public System.Windows.Forms.TextBox txtIdF;
    }
}