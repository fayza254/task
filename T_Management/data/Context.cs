using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using T_Management.model;
using Microsoft.EntityFrameworkCore;
namespace T_Management.data
{
    public class Context : DbContext
    {
        public DbSet<Users> Users { get; set; }
        public DbSet<Tasks> Tasks { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=COM165-LAB3\\SQLEXPRESS;Initial Catalog=Management;Integrated Security=True");
        }
    }
}
