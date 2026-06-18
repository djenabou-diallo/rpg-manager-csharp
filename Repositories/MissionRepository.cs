using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using TP1_LSDA.Domain;

namespace TP1_LSDA.Repositories
{
    public class MissionRepository : RepositoryBase<Mission>
    {
        public override IEnumerable<Mission> GetAll()
        {
            var list = new List<Mission>();

            using (var cn = GetConnection())
            {
                var cmd = new SqlCommand("SELECT * FROM Mission", cn);
                cn.Open();

                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Mission
                        {
                            Id = (int)r["Id"],
                            LieuId = (int)r["LieuId"],
                            PersonnageId = (int)r["PersonnageId"],
                            DateDebut = (DateTime)r["DateDebut"],
                            DateFin = (DateTime)r["DateFin"]
                        });
                    }
                }
            }

            return list;
        }

        
        public override DataTable GetDataTable()
        {
            var dt = new DataTable();

            using (var da = new SqlDataAdapter("SELECT * FROM Mission", GetConnection()))
            {
                new SqlCommandBuilder(da);
                da.Fill(dt);
            }

            return dt;
        }

        public DataTable GetDataTableWithNames()
        {
            var dt = new DataTable();

            string sql = @"
                SELECT 
                    m.Id,
                    l.NomLieu,
                    p.Nom AS NomPersonnage,
                    m.DateDebut,
                    m.DateFin
                FROM Mission m
                JOIN Lieu l ON m.LieuId = l.Id
                JOIN Personnage p ON m.PersonnageId = p.Id
            ";

            using (var da = new SqlDataAdapter(sql, GetConnection()))
            {
                da.Fill(dt);
            }

            return dt;
        }

        public override void SaveChanges(DataTable table)
        {
            using (var da = new SqlDataAdapter("SELECT * FROM Mission", GetConnection()))
            {
                new SqlCommandBuilder(da);
                da.Update(table);
            }
        }

        public bool HasConflict(int lieuId, DateTime debut, DateTime fin)
        {
            using (var cn = GetConnection())
            {
                string sql = @"SELECT COUNT(*) FROM Mission
                               WHERE LieuId=@Lieu
                               AND DateDebut < @Fin
                               AND DateFin > @Debut";

                var cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@Lieu", lieuId);
                cmd.Parameters.AddWithValue("@Debut", debut);
                cmd.Parameters.AddWithValue("@Fin", fin);

                cn.Open();
                int count = (int)cmd.ExecuteScalar();

                return count > 0;
            }
        }
            public DataTable SearchByDate(DateTime debut, DateTime fin)
        {
            var dt = new DataTable();

            string sql = @"
        SELECT 
            m.Id,
            l.NomLieu,
            p.Nom AS NomPersonnage,
            m.DateDebut,
            m.DateFin
        FROM Mission m
        JOIN Lieu l ON m.LieuId = l.Id
        JOIN Personnage p ON m.PersonnageId = p.Id
        WHERE m.DateDebut >= @Debut AND m.DateFin <= @Fin
    ";

            using (var cn = GetConnection())
            {
                var cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@Debut", debut);
                cmd.Parameters.AddWithValue("@Fin", fin);

                var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            return dt;
        }
    }
    }
