using System.Collections.Generic;
using System.Data;

namespace TP1_LSDA.Repositories
{
    public interface IRepository<T>
    {
        IEnumerable<T> GetAll();          // connecté
        DataTable GetDataTable();         // déconnecté
        void SaveChanges(DataTable table);// déconnecté
    }
}