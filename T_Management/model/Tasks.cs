using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T_Management.model
{
    public class Tasks
    {
        [Key]
        public int TID { get; set; }
        public string Title { get; set; }
        public string Tdes { get; set; }
        public string Tstatus { get; set; }
        public DateTime Tdate { get; set; }
        public int id_user { get; set; }

        [NotMapped]
        public string EmployeeName { get; set; }
    }
}
