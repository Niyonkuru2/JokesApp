using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JokesApp.Models;

namespace JokingApp.Data
{
    public class JokesAppContext : DbContext
    {
        public JokesAppContext (DbContextOptions<JokesAppContext> options)
            : base(options)
        {
        }

        public DbSet<JokesApp.Models.Joking> Joking { get; set; } = default!;
    }
}
