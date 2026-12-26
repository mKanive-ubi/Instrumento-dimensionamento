namespace EngenhariaHidraulicaESA
{
    partial class frmTypeActivite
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
            this.btnGarder = new System.Windows.Forms.Button();
            this.btnCanceler = new System.Windows.Forms.Button();
            this.txtDesignation = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtIdActivite = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnGarder
            // 
            this.btnGarder.BackColor = System.Drawing.Color.Green;
            this.btnGarder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGarder.Location = new System.Drawing.Point(215, 117);
            this.btnGarder.Name = "btnGarder";
            this.btnGarder.Size = new System.Drawing.Size(98, 29);
            this.btnGarder.TabIndex = 0;
            this.btnGarder.Text = "Garder";
            this.btnGarder.UseVisualStyleBackColor = false;
            this.btnGarder.Click += new System.EventHandler(this.btnGarder_Click);
            // 
            // btnCanceler
            // 
            this.btnCanceler.BackColor = System.Drawing.Color.Red;
            this.btnCanceler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCanceler.Location = new System.Drawing.Point(319, 117);
            this.btnCanceler.Name = "btnCanceler";
            this.btnCanceler.Size = new System.Drawing.Size(98, 29);
            this.btnCanceler.TabIndex = 0;
            this.btnCanceler.Text = "Canceler";
            this.btnCanceler.UseVisualStyleBackColor = false;
            this.btnCanceler.Click += new System.EventHandler(this.btnCanceler_Click);
            // 
            // txtDesignation
            // 
            this.txtDesignation.Location = new System.Drawing.Point(82, 71);
            this.txtDesignation.Name = "txtDesignation";
            this.txtDesignation.Size = new System.Drawing.Size(319, 20);
            this.txtDesignation.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 74);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Designation:";
            // 
            // txtIdActivite
            // 
            this.txtIdActivite.Location = new System.Drawing.Point(82, 25);
            this.txtIdActivite.Name = "txtIdActivite";
            this.txtIdActivite.ReadOnly = true;
            this.txtIdActivite.Size = new System.Drawing.Size(100, 20);
            this.txtIdActivite.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(58, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(21, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "ID:";
            // 
            // frmTypeActivite
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(422, 157);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtIdActivite);
            this.Controls.Add(this.txtDesignation);
            this.Controls.Add(this.btnCanceler);
            this.Controls.Add(this.btnGarder);
            this.MaximizeBox = false;
            this.Name = "frmTypeActivite";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = ".:. Type Activité .:.";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGarder;
        private System.Windows.Forms.Button btnCanceler;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        public System.Windows.Forms.TextBox txtDesignation;
        public System.Windows.Forms.TextBox txtIdActivite;
    }
}