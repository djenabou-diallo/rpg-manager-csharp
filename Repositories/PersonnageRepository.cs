using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using TP1_LSDA.Domain;

namespace TP1_LSDA.Repositories
{
    public class PersonnageRepository : RepositoryBase<Personnage>
    {
        public override IEnumerable<Personnage> GetAll()
        {
            var list = new List<Personnage>();

            using (var cn = GetConnection())
            {
                var cmd = new SqlCommand("SELECT * FROM Personnage", cn);
                cn.Open();

                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Personnage
                        {
                            Id = (int)r["Id"],
                            Nom = r["Nom"].ToString(),
                            Race = r["Race"].ToString(),
                            Faction = r["Faction"].ToString()
                        });
                    }
                }
            }

            return list;
        }

        public override DataTable GetDataTable()
        {
            var dt = new DataTable();

            using (var da = new SqlDataAdapter("SELECT * FROM Personnage", GetConnection()))
            {
                new SqlCommandBuilder(da);
                da.Fill(dt);
            }

            return dt;
        }

        public override void SaveChanges(DataTable table)
        {
            using (var da = new SqlDataAdapter("SELECT * FROM Personnage", GetConnection()))
            {
                new SqlCommandBuilder(da);
                da.Update(table);
            }
        }
    }
}