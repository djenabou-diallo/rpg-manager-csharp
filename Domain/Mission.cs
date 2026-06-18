using System;

namespace TP1_LSDA.Domain
{
    public class Mission
    {
        public int Id { get; set; }
        public int LieuId { get; set; }
        public int PersonnageId { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
    }
}