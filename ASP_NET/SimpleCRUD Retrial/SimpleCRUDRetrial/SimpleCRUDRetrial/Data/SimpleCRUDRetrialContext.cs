using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SimpleCRUDRetrial.Models;

namespace SimpleCRUDRetrial.Data
{
    public class SimpleCRUDRetrialContext : DbContext
    {
        public SimpleCRUDRetrialContext (DbContextOptions<SimpleCRUDRetrialContext> options)
            : base(options)
        {
        }

        public DbSet<SimpleCRUDRetrial.Models.Users> Users { get; set; } = default!;
    }
}
