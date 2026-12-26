namespace EngenhariaHidraulicaESA
{
    partial class frmFiltre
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
            this.cmbEtage = new System.Windows.Forms.ComboBox();
            this.txtNbreEquivHab = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtLame = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtDebitJournalier = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtRatio = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtDensitePlantRos = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.groupBoxVertical = new System.Windows.Forms.GroupBox();
            this.lblNbreRosFiltre = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.lblVolumeUnit = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.lblSurfaceTot = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.lblDebitAlim = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.lblNbreBacheJournalier = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.lblChargeHydraulique = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.lblSurfaceUnit = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.groupBoxHorizontal = new System.Windows.Forms.GroupBox();
            this.lblHNbreRosFiltre = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblHSurfaceTot = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.lblHSurfaceUnit = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBoxVertical.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.groupBoxHorizontal.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupBox1.Controls.Add(this.cmbEtage);
            this.groupBox1.Controls.Add(this.txtNbreEquivHab);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.txtLame);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.txtDebitJournalier);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.txtRatio);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txtDensitePlantRos);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(3, 16);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(797, 194);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Données";
            // 
            // cmbEtage
            // 
            this.cmbEtage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEtage.FormattingEnabled = true;
            this.cmbEtage.Items.AddRange(new object[] {
            "Étage 1 Vertical",
            "Étage 2 Vertical",
            "Étage 2 Horizontal"});
            this.cmbEtage.Location = new System.Drawing.Point(159, 40);
            this.cmbEtage.Margin = new System.Windows.Forms.Padding(4);
            this.cmbEtage.Name = "cmbEtage";
            this.cmbEtage.Size = new System.Drawing.Size(211, 26);
            this.cmbEtage.TabIndex = 1;
            this.cmbEtage.Text = "Selectionner Étage....";
            this.cmbEtage.SelectedIndexChanged += new System.EventHandler(this.cmbEtage_SelectedIndexChanged);
            // 
            // txtNbreEquivHab
            // 
            this.txtNbreEquivHab.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNbreEquivHab.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNbreEquivHab.Location = new System.Drawing.Point(152, 126);
            this.txtNbreEquivHab.Margin = new System.Windows.Forms.Padding(4);
            this.txtNbreEquivHab.Name = "txtNbreEquivHab";
            this.txtNbreEquivHab.Size = new System.Drawing.Size(218, 24);
            this.txtNbreEquivHab.TabIndex = 9;
            this.txtNbreEquivHab.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(0, 132);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(154, 18);
            this.label13.TabIndex = 8;
            this.label13.Text = "Nbre Equiv. Habitants:";
            // 
            // txtLame
            // 
            this.txtLame.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLame.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLame.Location = new System.Drawing.Point(541, 126);
            this.txtLame.Margin = new System.Windows.Forms.Padding(4);
            this.txtLame.Name = "txtLame";
            this.txtLame.Size = new System.Drawing.Size(218, 24);
            this.txtLame.TabIndex = 11;
            this.txtLame.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(447, 132);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(88, 18);
            this.label11.TabIndex = 10;
            this.label11.Text = "Lame d\'eau:";
            // 
            // txtDebitJournalier
            // 
            this.txtDebitJournalier.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDebitJournalier.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDebitJournalier.Location = new System.Drawing.Point(541, 83);
            this.txtDebitJournalier.Margin = new System.Windows.Forms.Padding(4);
            this.txtDebitJournalier.Name = "txtDebitJournalier";
            this.txtDebitJournalier.Size = new System.Drawing.Size(218, 24);
            this.txtDebitJournalier.TabIndex = 7;
            this.txtDebitJournalier.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(423, 87);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(115, 18);
            this.label10.TabIndex = 6;
            this.label10.Text = "Débit Journalier:";
            // 
            // txtRatio
            // 
            this.txtRatio.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRatio.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRatio.Location = new System.Drawing.Point(541, 39);
            this.txtRatio.Margin = new System.Windows.Forms.Padding(4);
            this.txtRatio.Name = "txtRatio";
            this.txtRatio.Size = new System.Drawing.Size(218, 24);
            this.txtRatio.TabIndex = 3;
            this.txtRatio.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(487, 45);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(47, 18);
            this.label7.TabIndex = 2;
            this.label7.Text = "Ratio:";
            // 
            // txtDensitePlantRos
            // 
            this.txtDensitePlantRos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDensitePlantRos.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDensitePlantRos.Location = new System.Drawing.Point(152, 83);
            this.txtDensitePlantRos.Margin = new System.Windows.Forms.Padding(4);
            this.txtDensitePlantRos.Name = "txtDensitePlantRos";
            this.txtDensitePlantRos.Size = new System.Drawing.Size(218, 24);
            this.txtDensitePlantRos.TabIndex = 5;
            this.txtDensitePlantRos.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(0, 87);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(155, 18);
            this.label6.TabIndex = 4;
            this.label6.Text = "Dens. Plant. Roseaux:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(105, 46);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Type:";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Yellow;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(11, 24);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(93, 49);
            this.button1.TabIndex = 0;
            this.button1.Text = "Calculer";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupBox2.Controls.Add(this.button3);
            this.groupBox2.Controls.Add(this.button2);
            this.groupBox2.Controls.Add(this.button1);
            this.groupBox2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(808, 17);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(111, 193);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Opérations";
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Chartreuse;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(9, 138);
            this.button3.Margin = new System.Windows.Forms.Padding(4);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(93, 45);
            this.button3.TabIndex = 1;
            this.button3.Text = "Imprimer";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Red;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(11, 81);
            this.button2.Margin = new System.Windows.Forms.Padding(4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(93, 50);
            this.button2.TabIndex = 2;
            this.button2.Text = "Annuler";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // groupBoxVertical
            // 
            this.groupBoxVertical.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupBoxVertical.Controls.Add(this.label4);
            this.groupBoxVertical.Controls.Add(this.label2);
            this.groupBoxVertical.Controls.Add(this.lblNbreRosFiltre);
            this.groupBoxVertical.Controls.Add(this.label24);
            this.groupBoxVertical.Controls.Add(this.lblVolumeUnit);
            this.groupBoxVertical.Controls.Add(this.label22);
            this.groupBoxVertical.Controls.Add(this.lblSurfaceTot);
            this.groupBoxVertical.Controls.Add(this.label20);
            this.groupBoxVertical.Controls.Add(this.lblDebitAlim);
            this.groupBoxVertical.Controls.Add(this.label18);
            this.groupBoxVertical.Controls.Add(this.lblNbreBacheJournalier);
            this.groupBoxVertical.Controls.Add(this.label16);
            this.groupBoxVertical.Controls.Add(this.lblChargeHydraulique);
            this.groupBoxVertical.Controls.Add(this.label14);
            this.groupBoxVertical.Controls.Add(this.lblSurfaceUnit);
            this.groupBoxVertical.Controls.Add(this.label12);
            this.groupBoxVertical.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.groupBoxVertical.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxVertical.Location = new System.Drawing.Point(62, 214);
            this.groupBoxVertical.Margin = new System.Windows.Forms.Padding(4);
            this.groupBoxVertical.Name = "groupBoxVertical";
            this.groupBoxVertical.Padding = new System.Windows.Forms.Padding(4);
            this.groupBoxVertical.Size = new System.Drawing.Size(861, 189);
            this.groupBoxVertical.TabIndex = 3;
            this.groupBoxVertical.TabStop = false;
            this.groupBoxVertical.Text = "Résultats";
            // 
            // lblNbreRosFiltre
            // 
            this.lblNbreRosFiltre.AutoSize = true;
            this.lblNbreRosFiltre.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNbreRosFiltre.ForeColor = System.Drawing.Color.Green;
            this.lblNbreRosFiltre.Location = new System.Drawing.Point(643, 117);
            this.lblNbreRosFiltre.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNbreRosFiltre.Name = "lblNbreRosFiltre";
            this.lblNbreRosFiltre.Size = new System.Drawing.Size(113, 18);
            this.lblNbreRosFiltre.TabIndex = 11;
            this.lblNbreRosFiltre.Text = "NbreRosFiltre";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(491, 117);
            this.label24.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(139, 18);
            this.label24.TabIndex = 12;
            this.label24.Text = "NbreRoseaux/Filtre:";
            // 
            // lblVolumeUnit
            // 
            this.lblVolumeUnit.AutoSize = true;
            this.lblVolumeUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVolumeUnit.ForeColor = System.Drawing.Color.Green;
            this.lblVolumeUnit.Location = new System.Drawing.Point(643, 78);
            this.lblVolumeUnit.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblVolumeUnit.Name = "lblVolumeUnit";
            this.lblVolumeUnit.Size = new System.Drawing.Size(94, 18);
            this.lblVolumeUnit.TabIndex = 9;
            this.lblVolumeUnit.Text = "VolumeUnit";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(515, 78);
            this.label22.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(116, 18);
            this.label22.TabIndex = 10;
            this.label22.Text = "Volume Unitaire:";
            // 
            // lblSurfaceTot
            // 
            this.lblSurfaceTot.AutoSize = true;
            this.lblSurfaceTot.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSurfaceTot.ForeColor = System.Drawing.Color.Green;
            this.lblSurfaceTot.Location = new System.Drawing.Point(643, 38);
            this.lblSurfaceTot.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSurfaceTot.Name = "lblSurfaceTot";
            this.lblSurfaceTot.Size = new System.Drawing.Size(91, 18);
            this.lblSurfaceTot.TabIndex = 7;
            this.lblSurfaceTot.Text = "SurfaceTot";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(528, 38);
            this.label20.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(100, 18);
            this.label20.TabIndex = 8;
            this.label20.Text = "Surface Total:";
            // 
            // lblDebitAlim
            // 
            this.lblDebitAlim.AutoSize = true;
            this.lblDebitAlim.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDebitAlim.ForeColor = System.Drawing.Color.Green;
            this.lblDebitAlim.Location = new System.Drawing.Point(148, 152);
            this.lblDebitAlim.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDebitAlim.Name = "lblDebitAlim";
            this.lblDebitAlim.Size = new System.Drawing.Size(79, 18);
            this.lblDebitAlim.TabIndex = 5;
            this.lblDebitAlim.Text = "DebitAlim";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(19, 152);
            this.label18.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(130, 18);
            this.label18.TabIndex = 6;
            this.label18.Text = "Débit Alimentation:";
            // 
            // lblNbreBacheJournalier
            // 
            this.lblNbreBacheJournalier.AutoSize = true;
            this.lblNbreBacheJournalier.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNbreBacheJournalier.ForeColor = System.Drawing.Color.Green;
            this.lblNbreBacheJournalier.Location = new System.Drawing.Point(148, 117);
            this.lblNbreBacheJournalier.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNbreBacheJournalier.Name = "lblNbreBacheJournalier";
            this.lblNbreBacheJournalier.Size = new System.Drawing.Size(166, 18);
            this.lblNbreBacheJournalier.TabIndex = 3;
            this.lblNbreBacheJournalier.Text = "NbreBacheJournalier";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(1, 117);
            this.label16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(148, 18);
            this.label16.TabIndex = 4;
            this.label16.Text = "Nbre. Bachée Journ.:";
            // 
            // lblChargeHydraulique
            // 
            this.lblChargeHydraulique.AutoSize = true;
            this.lblChargeHydraulique.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChargeHydraulique.ForeColor = System.Drawing.Color.Green;
            this.lblChargeHydraulique.Location = new System.Drawing.Point(148, 78);
            this.lblChargeHydraulique.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblChargeHydraulique.Name = "lblChargeHydraulique";
            this.lblChargeHydraulique.Size = new System.Drawing.Size(150, 18);
            this.lblChargeHydraulique.TabIndex = 1;
            this.lblChargeHydraulique.Text = "ChargeHydraulique";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(8, 78);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(141, 18);
            this.label14.TabIndex = 2;
            this.label14.Text = "Charge Hydraulique:";
            // 
            // lblSurfaceUnit
            // 
            this.lblSurfaceUnit.AutoSize = true;
            this.lblSurfaceUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSurfaceUnit.ForeColor = System.Drawing.Color.Green;
            this.lblSurfaceUnit.Location = new System.Drawing.Point(148, 38);
            this.lblSurfaceUnit.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSurfaceUnit.Name = "lblSurfaceUnit";
            this.lblSurfaceUnit.Size = new System.Drawing.Size(96, 18);
            this.lblSurfaceUnit.TabIndex = 0;
            this.lblSurfaceUnit.Text = "SurfaceUnit";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(49, 38);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(97, 18);
            this.label12.TabIndex = 0;
            this.label12.Text = "Surface Unit.:";
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // groupBoxHorizontal
            // 
            this.groupBoxHorizontal.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupBoxHorizontal.Controls.Add(this.lblHNbreRosFiltre);
            this.groupBoxHorizontal.Controls.Add(this.label3);
            this.groupBoxHorizontal.Controls.Add(this.lblHSurfaceTot);
            this.groupBoxHorizontal.Controls.Add(this.label9);
            this.groupBoxHorizontal.Controls.Add(this.label15);
            this.groupBoxHorizontal.Controls.Add(this.label17);
            this.groupBoxHorizontal.Controls.Add(this.lblHSurfaceUnit);
            this.groupBoxHorizontal.Controls.Add(this.label27);
            this.groupBoxHorizontal.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.groupBoxHorizontal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxHorizontal.Location = new System.Drawing.Point(6, 218);
            this.groupBoxHorizontal.Margin = new System.Windows.Forms.Padding(4);
            this.groupBoxHorizontal.Name = "groupBoxHorizontal";
            this.groupBoxHorizontal.Padding = new System.Windows.Forms.Padding(4);
            this.groupBoxHorizontal.Size = new System.Drawing.Size(916, 95);
            this.groupBoxHorizontal.TabIndex = 3;
            this.groupBoxHorizontal.TabStop = false;
            this.groupBoxHorizontal.Text = "Résultats";
            this.groupBoxHorizontal.Visible = false;
            // 
            // lblHNbreRosFiltre
            // 
            this.lblHNbreRosFiltre.AutoSize = true;
            this.lblHNbreRosFiltre.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHNbreRosFiltre.ForeColor = System.Drawing.Color.Green;
            this.lblHNbreRosFiltre.Location = new System.Drawing.Point(643, 70);
            this.lblHNbreRosFiltre.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHNbreRosFiltre.Name = "lblHNbreRosFiltre";
            this.lblHNbreRosFiltre.Size = new System.Drawing.Size(113, 18);
            this.lblHNbreRosFiltre.TabIndex = 11;
            this.lblHNbreRosFiltre.Text = "NbreRosFiltre";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(491, 70);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(139, 18);
            this.label3.TabIndex = 12;
            this.label3.Text = "NbreRoseaux/Filtre:";
            // 
            // lblHSurfaceTot
            // 
            this.lblHSurfaceTot.AutoSize = true;
            this.lblHSurfaceTot.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHSurfaceTot.ForeColor = System.Drawing.Color.Green;
            this.lblHSurfaceTot.Location = new System.Drawing.Point(643, 38);
            this.lblHSurfaceTot.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHSurfaceTot.Name = "lblHSurfaceTot";
            this.lblHSurfaceTot.Size = new System.Drawing.Size(91, 18);
            this.lblHSurfaceTot.TabIndex = 7;
            this.lblHSurfaceTot.Text = "SurfaceTot";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(528, 38);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(100, 18);
            this.label9.TabIndex = 8;
            this.label9.Text = "Surface Total:";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.Green;
            this.label15.Location = new System.Drawing.Point(148, 70);
            this.label15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(75, 18);
            this.label15.TabIndex = 5;
            this.label15.Text = "Continue";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(53, 70);
            this.label17.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(92, 18);
            this.label17.TabIndex = 6;
            this.label17.Text = "Alimentation:";
            // 
            // lblHSurfaceUnit
            // 
            this.lblHSurfaceUnit.AutoSize = true;
            this.lblHSurfaceUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHSurfaceUnit.ForeColor = System.Drawing.Color.Green;
            this.lblHSurfaceUnit.Location = new System.Drawing.Point(148, 38);
            this.lblHSurfaceUnit.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHSurfaceUnit.Name = "lblHSurfaceUnit";
            this.lblHSurfaceUnit.Size = new System.Drawing.Size(96, 18);
            this.lblHSurfaceUnit.TabIndex = 0;
            this.lblHSurfaceUnit.Text = "SurfaceUnit";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label27.Location = new System.Drawing.Point(48, 38);
            this.label27.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(97, 18);
            this.label27.TabIndex = 0;
            this.label27.Text = "Surface Unit.:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(538, 152);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 18);
            this.label2.TabIndex = 12;
            this.label2.Text = "Alimentation:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Green;
            this.label4.Location = new System.Drawing.Point(643, 152);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(69, 18);
            this.label4.TabIndex = 11;
            this.label4.Text = "Alternée";
            // 
            // frmFiltre
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(925, 430);
            this.Controls.Add(this.groupBoxVertical);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBoxHorizontal);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmFiltre";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = ".:. FILTRE .:.";
            this.Load += new System.EventHandler(this.frmFiltre_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBoxVertical.ResumeLayout(false);
            this.groupBoxVertical.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.groupBoxHorizontal.ResumeLayout(false);
            this.groupBoxHorizontal.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtLame;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtDebitJournalier;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtRatio;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtDensitePlantRos;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.GroupBox groupBoxVertical;
        private System.Windows.Forms.Label lblNbreRosFiltre;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label lblVolumeUnit;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label lblSurfaceTot;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label lblDebitAlim;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label lblNbreBacheJournalier;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label lblChargeHydraulique;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label lblSurfaceUnit;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtNbreEquivHab;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox cmbEtage;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.GroupBox groupBoxHorizontal;
        private System.Windows.Forms.Label lblHNbreRosFiltre;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblHSurfaceTot;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label lblHSurfaceUnit;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
    }
}