using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TcpFakeApiServer.Entities;

namespace TcpFakeApiServer.DataAcsess
{
    public class StepDBContext:DbContext
    {
        public DbSet<Product> Products { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .UseSqlServer("Data Source=(localdb)\\ProjectModels;Initial Catalog=TCPFakeApiDB;Integrated Security=True;Trust Server Certificate=False;");
        }
    }
}
