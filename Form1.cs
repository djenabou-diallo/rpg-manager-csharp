using System;
using System.Data;
using System.Windows.Forms;
using TP1_LSDA.Repositories;

namespace TP1_LSDA
{
    public partial class Form1 : Form
    {
        //  Lieux
        private LieuRepository lieuRepo = new LieuRepository();
        private DataTable dtLieux;

        //  Personnages
        private PersonnageRepository persoRepo = new PersonnageRepository();
        private DataTable dtPerso;

        //  Missions
        private MissionRepository missionRepo = new MissionRepository();
        private DataTable dtMissions;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load; 
        }

        //  Chargement
        private void Form1_Load(object sender, EventArgs e)
        {
            // Lieux
            dtLieux = lieuRepo.GetDataTable();
            dgvLieux.DataSource = dtLieux;

            // Personnages
            dtPerso = persoRepo.GetDataTable();
            dgvPersonnages.DataSource = dtPerso;

            // Missions
            dtMissions = missionRepo.GetDataTable();
            dgvMissions.DataSource = dtMissions;

            

            // ComboBox Lieux
            cbLieu.DataSource = dtLieux;
            cbLieu.DisplayMember = "NomLieu";
            cbLieu.ValueMember = "Id";

            // ComboBox Personnages
            cbPersonnage1.DataSource = dtPerso;
            cbPersonnage1.DisplayMember = "Nom";
            cbPersonnage1.ValueMember = "Id";
        }

        // =====================
        //  LIEUX
        // =====================

        private void btnAjouterLieu_Click(object sender, EventArgs e)
        {
            if (dtLieux == null) return;

            DataRow row = dtLieux.NewRow();
            row["NomLieu"] = "Nouveau";
            row["Royaume"] = "Royaume";
            row["Dangerosite"] = 1;

            dtLieux.Rows.Add(row);
        }

        private void btnSaveLieu_Click(object sender, EventArgs e)
        {
            lieuRepo.SaveChanges(dtLieux);
            MessageBox.Show("Lieux sauvegardés !");
        }

        private void btnDeleteLieu_Click(object sender, EventArgs e)
        {
            if (dgvLieux.SelectedRows.Count > 0)
                dgvLieux.Rows.RemoveAt(dgvLieux.SelectedRows[0].Index);
        }
        
        // =====================
        //  PERSONNAGES
        // =====================

        private void btnAjouterPerso_Click(object sender, EventArgs e)
        {
            if (dtPerso == null) return;

            DataRow row = dtPerso.NewRow();
            row["Nom"] = "Nom";
            row["Race"] = "Race";
            row["Faction"] = "Faction";

            dtPerso.Rows.Add(row);
        }

        private void btnSavePerso_Click(object sender, EventArgs e)
        {
            persoRepo.SaveChanges(dtPerso);
            MessageBox.Show("Personnages sauvegardés !");
        }

        private void btnDeletePerso_Click(object sender, EventArgs e)
        {
            if (dgvPersonnages.SelectedRows.Count > 0)
                dgvPersonnages.Rows.RemoveAt(dgvPersonnages.SelectedRows[0].Index);
        }


        // =====================
        //  MISSIONS
        // =====================

        private void btnAjouterMission_Click(object sender, EventArgs e)
        {
            if (dtMissions == null) return;

            int lieuId = Convert.ToInt32(cbLieu.SelectedValue);
            int persoId = Convert.ToInt32(cbPersonnage1.SelectedValue);

            DateTime debut = dtpDebut.Value.Date;
            DateTime fin = dtpFin.Value.Date;

          
            if (fin <= debut)
            {
                MessageBox.Show("La date de fin doit être après la date de début !");
                return;
            }

         
            if (missionRepo.HasConflict(lieuId, debut, fin))
            {
                MessageBox.Show("Conflit : mission déjà prévue à ce lieu !");
                return;
            }

            DataRow row = dtMissions.NewRow();

            row["LieuId"] = lieuId;
            row["PersonnageId"] = persoId;
            row["DateDebut"] = debut;
            row["DateFin"] = fin;

            dtMissions.Rows.Add(row);
        }



        private void btnSaveMission_Click(object sender, EventArgs e)
        {
            missionRepo.SaveChanges(dtMissions);

            dtMissions = missionRepo.GetDataTable();

            dgvMissions.DataSource = missionRepo.GetDataTableWithNames();

            MessageBox.Show("Missions sauvegardées !");
        }
        private void btnRechercher_Click(object sender, EventArgs e)
        {
            DateTime debut = dtpDebut.Value.Date;
            DateTime fin = dtpFin.Value.Date;

            dgvMissions.DataSource = missionRepo.SearchByDate(debut, fin);
        }


        private void btnDeleteMission_Click(object sender, EventArgs e)
        {
            if (dgvMissions.SelectedRows.Count > 0)
                dgvMissions.Rows.RemoveAt(dgvMissions.SelectedRows[0].Index);
        }
        
    }
}