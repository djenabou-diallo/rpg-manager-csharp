using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using TP1_LSDA.Domain;

namespace TP1_LSDA.Repositories
{
    public class LieuRepository : RepositoryBase<Lieu>
    {
        public override IEnumerable<Lieu> GetAll()
        {
            var list = new List<Lieu>();

            using (var cn = GetConnection())
            {
                var cmd = new SqlCommand("SELECT * FROM Lieu", cn);
                cn.Open();

                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Lieu
                        {
                            Id = (int)r["Id"],
                            NomLieu = r["NomLieu"].ToString(),
                            Royaume = r["Royaume"].ToString(),
                            Dangerosite = (int)r["Dangerosite"]
                        });
                    }
                }
            }

            return list;
        }

        public override DataTable GetDataTable()
        {
            var dt = new DataTable();

            using (var da = new SqlDataAdapter("SELECT * FROM Lieu", GetConnection()))
            {
                new SqlCommandBuilder(da);
                da.Fill(dt);
            }

            return dt;
        }

        public override void SaveChanges(DataTable table)
        {
            using (var da = new SqlDataAdapter("SELECT * FROM Lieu", GetConnection()))
            {
                new SqlCommandBuilder(da);
                da.Update(table);
            }
        }
    }
}