using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SimpleCRUDRetrialPart2.Models;

namespace SimpleCRUDRetrialPart2.Data
{
    public class SimpleCRUDRetrialPart2Context : DbContext
    {
        public SimpleCRUDRetrialPart2Context (DbContextOptions<SimpleCRUDRetrialPart2Context> options)
            : base(options)
        {
        }

        public DbSet<SimpleCRUDRetrialPart2.Models.Users> Users { get; set; } = default!;
    }
}
