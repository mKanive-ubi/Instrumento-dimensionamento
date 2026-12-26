namespace EngenhariaHidraulicaESA
{
    partial class frmDevis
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
            this.txtIdDevis = new System.Windows.Forms.TextBox();
            this.txtPU = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtQte = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnAddicionner = new System.Windows.Forms.Button();
            this.btnRetirer = new System.Windows.Forms.Button();
            this.gdvItens = new System.Windows.Forms.DataGridView();
            this.iddevis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quantite = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.activite = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ida = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnGarder = new System.Windows.Forms.Button();
            this.btnCanceler = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtActivite = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.txtIdActivite = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.gdvItens)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtIdDevis
            // 
            this.txtIdDevis.Location = new System.Drawing.Point(51, 12);
            this.txtIdDevis.Name = "txtIdDevis";
            this.txtIdDevis.ReadOnly = true;
            this.txtIdDevis.Size = new System.Drawing.Size(162, 20);
            this.txtIdDevis.TabIndex = 0;
            // 
            // txtPU
            // 
            this.txtPU.Location = new System.Drawing.Point(74, 45);
            this.txtPU.Name = "txtPU";
            this.txtPU.Size = new System.Drawing.Size(166, 20);
            this.txtPU.TabIndex = 0;
            this.txtPU.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 15);
            this.label1.TabIndex = 2;
            this.label1.Text = "Prix Unit.:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(39, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "Code:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(266, 45);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 15);
            this.label3.TabIndex = 2;
            this.label3.Text = "Quantité:";
            // 
            // txtQte
            // 
            this.txtQte.Location = new System.Drawing.Point(330, 45);
            this.txtQte.Name = "txtQte";
            this.txtQte.Size = new System.Drawing.Size(133, 20);
            this.txtQte.TabIndex = 0;
            this.txtQte.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(9, 22);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(47, 15);
            this.label4.TabIndex = 2;
            this.label4.Text = "Activité:";
            // 
            // btnAddicionner
            // 
            this.btnAddicionner.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddicionner.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddicionner.ForeColor = System.Drawing.Color.Green;
            this.btnAddicionner.Location = new System.Drawing.Point(376, 71);
            this.btnAddicionner.Name = "btnAddicionner";
            this.btnAddicionner.Size = new System.Drawing.Size(87, 23);
            this.btnAddicionner.TabIndex = 3;
            this.btnAddicionner.Text = "Addicionner";
            this.btnAddicionner.UseVisualStyleBackColor = true;
            this.btnAddicionner.Click += new System.EventHandler(this.btnAddicionner_Click);
            // 
            // btnRetirer
            // 
            this.btnRetirer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRetirer.ForeColor = System.Drawing.Color.Red;
            this.btnRetirer.Location = new System.Drawing.Point(309, 71);
            this.btnRetirer.Name = "btnRetirer";
            this.btnRetirer.Size = new System.Drawing.Size(61, 23);
            this.btnRetirer.TabIndex = 3;
            this.btnRetirer.Text = "Retirer";
            this.btnRetirer.UseVisualStyleBackColor = true;
            // 
            // gdvItens
            // 
            this.gdvItens.AllowUserToAddRows = false;
            this.gdvItens.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gdvItens.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.iddevis,
            this.quantite,
            this.activite,
            this.pu,
            this.ida});
            this.gdvItens.Location = new System.Drawing.Point(12, 149);
            this.gdvItens.Name = "gdvItens";
            this.gdvItens.Size = new System.Drawing.Size(466, 182);
            this.gdvItens.TabIndex = 4;
            // 
            // iddevis
            // 
            this.iddevis.HeaderText = "ID DÉVIS";
            this.iddevis.Name = "iddevis";
            // 
            // quantite
            // 
            this.quantite.HeaderText = "QUANT.";
            this.quantite.Name = "quantite";
            // 
            // activite
            // 
            this.activite.HeaderText = "ACTIVITÉ";
            this.activite.Name = "activite";
            // 
            // pu
            // 
            this.pu.HeaderText = "P. UNIT.";
            this.pu.Name = "pu";
            // 
            // ida
            // 
            this.ida.HeaderText = "ID ACTIV.";
            this.ida.Name = "ida";
            // 
            // btnGarder
            // 
            this.btnGarder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGarder.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGarder.ForeColor = System.Drawing.Color.Green;
            this.btnGarder.Location = new System.Drawing.Point(332, 337);
            this.btnGarder.Name = "btnGarder";
            this.btnGarder.Size = new System.Drawing.Size(70, 23);
            this.btnGarder.TabIndex = 3;
            this.btnGarder.Text = "Garder";
            this.btnGarder.UseVisualStyleBackColor = true;
            // 
            // btnCanceler
            // 
            this.btnCanceler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCanceler.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCanceler.ForeColor = System.Drawing.Color.Red;
            this.btnCanceler.Location = new System.Drawing.Point(408, 337);
            this.btnCanceler.Name = "btnCanceler";
            this.btnCanceler.Size = new System.Drawing.Size(70, 23);
            this.btnCanceler.TabIndex = 3;
            this.btnCanceler.Text = "Canceler";
            this.btnCanceler.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(300, 9);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(36, 15);
            this.label8.TabIndex = 2;
            this.label8.Text = "Date:";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker1.Location = new System.Drawing.Point(339, 6);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(139, 20);
            this.dateTimePicker1.TabIndex = 5;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txtActivite);
            this.groupBox1.Controls.Add(this.txtPU);
            this.groupBox1.Controls.Add(this.btnRetirer);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtQte);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.btnAddicionner);
            this.groupBox1.Location = new System.Drawing.Point(9, 38);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(469, 105);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Activité";
            // 
            // txtActivite
            // 
            this.txtActivite.Location = new System.Drawing.Point(74, 19);
            this.txtActivite.Name = "txtActivite";
            this.txtActivite.Size = new System.Drawing.Size(304, 20);
            this.txtActivite.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Green;
            this.button1.Location = new System.Drawing.Point(384, 17);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(79, 23);
            this.button1.TabIndex = 3;
            this.button1.Text = "Trouver";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnAddicionner_Click);
            // 
            // txtIdActivite
            // 
            this.txtIdActivite.Location = new System.Drawing.Point(494, 216);
            this.txtIdActivite.Name = "txtIdActivite";
            this.txtIdActivite.ReadOnly = true;
            this.txtIdActivite.Size = new System.Drawing.Size(51, 20);
            this.txtIdActivite.TabIndex = 4;
            this.txtIdActivite.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // frmDevis
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(689, 362);
            this.Controls.Add(this.txtIdActivite);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.gdvItens);
            this.Controls.Add(this.btnCanceler);
            this.Controls.Add(this.btnGarder);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtIdDevis);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmDevis";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = ".:. DEVIS .:.";
            this.Activated += new System.EventHandler(this.frmDevis_Activated);
            this.Load += new System.EventHandler(this.frmConsCompteur_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gdvItens)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtIdDevis;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtQte;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnAddicionner;
        private System.Windows.Forms.Button btnRetirer;
        private System.Windows.Forms.DataGridView gdvItens;
        private System.Windows.Forms.Button btnGarder;
        private System.Windows.Forms.Button btnCanceler;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridViewTextBoxColumn iddevis;
        private System.Windows.Forms.DataGridViewTextBoxColumn quantite;
        private System.Windows.Forms.DataGridViewTextBoxColumn activite;
        private System.Windows.Forms.DataGridViewTextBoxColumn pu;
        private System.Windows.Forms.DataGridViewTextBoxColumn ida;
        public System.Windows.Forms.TextBox txtPU;
        public System.Windows.Forms.TextBox txtActivite;
        public System.Windows.Forms.TextBox txtIdActivite;

    }
}