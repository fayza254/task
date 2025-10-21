using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T_Management.model
{
    public class Users
    {
        [Key]
        public int UID { get; set; }
        public string Uname { get; set; }
        public string Upassword { get; set; }
        public string Uemail { get; set; }
        public string Urole { get; set; }
    }
}
