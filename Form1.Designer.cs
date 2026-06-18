namespace TP1_LSDA
{
    partial class Form1
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.tab = new System.Windows.Forms.TabControl();
            this.tabLieux = new System.Windows.Forms.TabPage();
            this.dgvLieux = new System.Windows.Forms.DataGridView();
            this.btnSaveLieu = new System.Windows.Forms.Button();
            this.btnDeleteLieu = new System.Windows.Forms.Button();
            this.btnAjouterLieu = new System.Windows.Forms.Button();
            this.tabPersonnages = new System.Windows.Forms.TabPage();
            this.btnDeletePerso = new System.Windows.Forms.Button();
            this.btnAjouterPerso = new System.Windows.Forms.Button();
            this.btnSavePerso = new System.Windows.Forms.Button();
            this.dgvPersonnages = new System.Windows.Forms.DataGridView();
            this.tabMissions = new System.Windows.Forms.TabPage();
            this.dtpFin = new System.Windows.Forms.DateTimePicker();
            this.dtpDebut = new System.Windows.Forms.DateTimePicker();
            this.cbPersonnage1 = new System.Windows.Forms.ComboBox();
            this.cbLieu = new System.Windows.Forms.ComboBox();
            this.btnDeleteMission = new System.Windows.Forms.Button();
            this.btnSaveMission = new System.Windows.Forms.Button();
            this.btnAjouterMission = new System.Windows.Forms.Button();
            this.dgvMissions = new System.Windows.Forms.DataGridView();
            this.btnRechercher = new System.Windows.Forms.Button();
            this.tab.SuspendLayout();
            this.tabLieux.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLieux)).BeginInit();
            this.tabPersonnages.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersonnages)).BeginInit();
            this.tabMissions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMissions)).BeginInit();
            this.SuspendLayout();
            // 
            // tab
            // 
            this.tab.Controls.Add(this.tabLieux);
            this.tab.Controls.Add(this.tabPersonnages);
            this.tab.Controls.Add(this.tabMissions);
            this.tab.Location = new System.Drawing.Point(40, 27);
            this.tab.Name = "tab";
            this.tab.SelectedIndex = 0;
            this.tab.Size = new System.Drawing.Size(673, 380);
            this.tab.TabIndex = 0;
            // 
            // tabLieux
            // 
            this.tabLieux.Controls.Add(this.dgvLieux);
            this.tabLieux.Controls.Add(this.btnSaveLieu);
            this.tabLieux.Controls.Add(this.btnDeleteLieu);
            this.tabLieux.Controls.Add(this.btnAjouterLieu);
            this.tabLieux.Location = new System.Drawing.Point(4, 22);
            this.tabLieux.Name = "tabLieux";
            this.tabLieux.Padding = new System.Windows.Forms.Padding(3);
            this.tabLieux.Size = new System.Drawing.Size(384, 317);
            this.tabLieux.TabIndex = 0;
            this.tabLieux.Text = "Lieux";
            this.tabLieux.UseVisualStyleBackColor = true;
            // 
            // dgvLieux
            // 
            this.dgvLieux.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLieux.Location = new System.Drawing.Point(23, 25);
            this.dgvLieux.Name = "dgvLieux";
            this.dgvLieux.Size = new System.Drawing.Size(340, 222);
            this.dgvLieux.TabIndex = 4;
            // 
            // btnSaveLieu
            // 
            this.btnSaveLieu.Location = new System.Drawing.Point(276, 269);
            this.btnSaveLieu.Name = "btnSaveLieu";
            this.btnSaveLieu.Size = new System.Drawing.Size(75, 23);
            this.btnSaveLieu.TabIndex = 3;
            this.btnSaveLieu.Text = "Sauvegarder";
            this.btnSaveLieu.UseVisualStyleBackColor = true;
            this.btnSaveLieu.Click += new System.EventHandler(this.btnSaveLieu_Click);
            // 
            // btnDeleteLieu
            // 
            this.btnDeleteLieu.Location = new System.Drawing.Point(145, 269);
            this.btnDeleteLieu.Name = "btnDeleteLieu";
            this.btnDeleteLieu.Size = new System.Drawing.Size(75, 23);
            this.btnDeleteLieu.TabIndex = 2;
            this.btnDeleteLieu.Text = "Supprimer";
            this.btnDeleteLieu.UseVisualStyleBackColor = true;
            this.btnDeleteLieu.Click += new System.EventHandler(this.btnDeleteLieu_Click);
            // 
            // btnAjouterLieu
            // 
            this.btnAjouterLieu.Location = new System.Drawing.Point(23, 269);
            this.btnAjouterLieu.Name = "btnAjouterLieu";
            this.btnAjouterLieu.Size = new System.Drawing.Size(75, 23);
            this.btnAjouterLieu.TabIndex = 1;
            this.btnAjouterLieu.Text = "Ajouter";
            this.btnAjouterLieu.UseVisualStyleBackColor = true;
            this.btnAjouterLieu.Click += new System.EventHandler(this.btnAjouterLieu_Click);
            // 
            // tabPersonnages
            // 
            this.tabPersonnages.Controls.Add(this.btnDeletePerso);
            this.tabPersonnages.Controls.Add(this.btnAjouterPerso);
            this.tabPersonnages.Controls.Add(this.btnSavePerso);
            this.tabPersonnages.Controls.Add(this.dgvPersonnages);
            this.tabPersonnages.Location = new System.Drawing.Point(4, 22);
            this.tabPersonnages.Name = "tabPersonnages";
            this.tabPersonnages.Padding = new System.Windows.Forms.Padding(3);
            this.tabPersonnages.Size = new System.Drawing.Size(384, 317);
            this.tabPersonnages.TabIndex = 1;
            this.tabPersonnages.Text = "Personnages";
            this.tabPersonnages.UseVisualStyleBackColor = true;
            // 
            // btnDeletePerso
            // 
            this.btnDeletePerso.Location = new System.Drawing.Point(147, 238);
            this.btnDeletePerso.Name = "btnDeletePerso";
            this.btnDeletePerso.Size = new System.Drawing.Size(75, 23);
            this.btnDeletePerso.TabIndex = 3;
            this.btnDeletePerso.Text = "Supprimer";
            this.btnDeletePerso.UseVisualStyleBackColor = true;
            this.btnDeletePerso.Click += new System.EventHandler(this.btnDeletePerso_Click);
            // 
            // btnAjouterPerso
            // 
            this.btnAjouterPerso.Location = new System.Drawing.Point(16, 239);
            this.btnAjouterPerso.Name = "btnAjouterPerso";
            this.btnAjouterPerso.Size = new System.Drawing.Size(75, 23);
            this.btnAjouterPerso.TabIndex = 2;
            this.btnAjouterPerso.Text = "Ajouter";
            this.btnAjouterPerso.UseVisualStyleBackColor = true;
            this.btnAjouterPerso.Click += new System.EventHandler(this.btnAjouterPerso_Click);
            // 
            // btnSavePerso
            // 
            this.btnSavePerso.Location = new System.Drawing.Point(267, 239);
            this.btnSavePerso.Name = "btnSavePerso";
            this.btnSavePerso.Size = new System.Drawing.Size(75, 23);
            this.btnSavePerso.TabIndex = 1;
            this.btnSavePerso.Text = "Sauvegarde";
            this.btnSavePerso.UseVisualStyleBackColor = true;
            this.btnSavePerso.Click += new System.EventHandler(this.btnSavePerso_Click);
            // 
            // dgvPersonnages
            // 
            this.dgvPersonnages.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPersonnages.Location = new System.Drawing.Point(3, 19);
            this.dgvPersonnages.Name = "dgvPersonnages";
            this.dgvPersonnages.Size = new System.Drawing.Size(362, 175);
            this.dgvPersonnages.TabIndex = 0;
            // 
            // tabMissions
            // 
            this.tabMissions.Controls.Add(this.btnRechercher);
            this.tabMissions.Controls.Add(this.dtpFin);
            this.tabMissions.Controls.Add(this.dtpDebut);
            this.tabMissions.Controls.Add(this.cbPersonnage1);
            this.tabMissions.Controls.Add(this.cbLieu);
            this.tabMissions.Controls.Add(this.btnDeleteMission);
            this.tabMissions.Controls.Add(this.btnSaveMission);
            this.tabMissions.Controls.Add(this.btnAjouterMission);
            this.tabMissions.Controls.Add(this.dgvMissions);
            this.tabMissions.Location = new System.Drawing.Point(4, 22);
            this.tabMissions.Name = "tabMissions";
            this.tabMissions.Padding = new System.Windows.Forms.Padding(3);
            this.tabMissions.Size = new System.Drawing.Size(665, 354);
            this.tabMissions.TabIndex = 2;
            this.tabMissions.Text = "Missions";
            this.tabMissions.UseVisualStyleBackColor = true;
            // 
            // dtpFin
            // 
            this.dtpFin.Location = new System.Drawing.Point(307, 3);
            this.dtpFin.Name = "dtpFin";
            this.dtpFin.Size = new System.Drawing.Size(157, 20);
            this.dtpFin.TabIndex = 7;
            // 
            // dtpDebut
            // 
            this.dtpDebut.Location = new System.Drawing.Point(10, 7);
            this.dtpDebut.Name = "dtpDebut";
            this.dtpDebut.Size = new System.Drawing.Size(118, 20);
            this.dtpDebut.TabIndex = 6;
            // 
            // cbPersonnage1
            // 
            this.cbPersonnage1.FormattingEnabled = true;
            this.cbPersonnage1.Location = new System.Drawing.Point(10, 41);
            this.cbPersonnage1.Name = "cbPersonnage1";
            this.cbPersonnage1.Size = new System.Drawing.Size(118, 21);
            this.cbPersonnage1.TabIndex = 5;
            // 
            // cbLieu
            // 
            this.cbLieu.FormattingEnabled = true;
            this.cbLieu.Location = new System.Drawing.Point(307, 29);
            this.cbLieu.Name = "cbLieu";
            this.cbLieu.Size = new System.Drawing.Size(157, 21);
            this.cbLieu.TabIndex = 4;
            // 
            // btnDeleteMission
            // 
            this.btnDeleteMission.Location = new System.Drawing.Point(238, 274);
            this.btnDeleteMission.Name = "btnDeleteMission";
            this.btnDeleteMission.Size = new System.Drawing.Size(75, 23);
            this.btnDeleteMission.TabIndex = 3;
            this.btnDeleteMission.Text = "Supprimer";
            this.btnDeleteMission.UseVisualStyleBackColor = true;
            this.btnDeleteMission.Click += new System.EventHandler(this.btnDeleteMission_Click);
            // 
            // btnSaveMission
            // 
            this.btnSaveMission.Location = new System.Drawing.Point(140, 274);
            this.btnSaveMission.Name = "btnSaveMission";
            this.btnSaveMission.Size = new System.Drawing.Size(83, 23);
            this.btnSaveMission.TabIndex = 2;
            this.btnSaveMission.Text = "Sauvergarder";
            this.btnSaveMission.UseVisualStyleBackColor = true;
            this.btnSaveMission.Click += new System.EventHandler(this.btnSaveMission_Click);
            // 
            // btnAjouterMission
            // 
            this.btnAjouterMission.Location = new System.Drawing.Point(19, 274);
            this.btnAjouterMission.Name = "btnAjouterMission";
            this.btnAjouterMission.Size = new System.Drawing.Size(75, 23);
            this.btnAjouterMission.TabIndex = 1;
            this.btnAjouterMission.Text = "Ajouter";
            this.btnAjouterMission.UseVisualStyleBackColor = true;
            this.btnAjouterMission.Click += new System.EventHandler(this.btnAjouterMission_Click);
            // 
            // dgvMissions
            // 
            this.dgvMissions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMissions.Location = new System.Drawing.Point(6, 68);
            this.dgvMissions.Name = "dgvMissions";
            this.dgvMissions.Size = new System.Drawing.Size(458, 188);
            this.dgvMissions.TabIndex = 0;
            // 
            // btnRechercher
            // 
            this.btnRechercher.Location = new System.Drawing.Point(338, 274);
            this.btnRechercher.Name = "btnRechercher";
            this.btnRechercher.Size = new System.Drawing.Size(75, 23);
            this.btnRechercher.TabIndex = 8;
            this.btnRechercher.Text = "Rechercher";
            this.btnRechercher.UseVisualStyleBackColor = true;
            this.btnRechercher.Click += new System.EventHandler(this.btnRechercher_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tab);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Click += new System.EventHandler(this.btnAjouterLieu_Click);
            this.tab.ResumeLayout(false);
            this.tabLieux.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLieux)).EndInit();
            this.tabPersonnages.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersonnages)).EndInit();
            this.tabMissions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMissions)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tab;
        private System.Windows.Forms.TabPage tabLieux;
        private System.Windows.Forms.TabPage tabPersonnages;
        private System.Windows.Forms.TabPage tabMissions;
        private System.Windows.Forms.DataGridView dgvLieux;
        private System.Windows.Forms.Button btnSaveLieu;
        private System.Windows.Forms.Button btnDeleteLieu;
        private System.Windows.Forms.Button btnAjouterLieu;
        private System.Windows.Forms.DataGridView dgvPersonnages;
        private System.Windows.Forms.Button btnDeletePerso;
        private System.Windows.Forms.Button btnAjouterPerso;
        private System.Windows.Forms.Button btnSavePerso;
        private System.Windows.Forms.Button btnDeleteMission;
        private System.Windows.Forms.Button btnSaveMission;
        private System.Windows.Forms.Button btnAjouterMission;
        private System.Windows.Forms.DataGridView dgvMissions;
        private System.Windows.Forms.ComboBox cbLieu;
        private System.Windows.Forms.ComboBox cbPersonnage1;
        private System.Windows.Forms.DateTimePicker dtpFin;
        private System.Windows.Forms.DateTimePicker dtpDebut;
        private System.Windows.Forms.Button btnRechercher;
    }
}

