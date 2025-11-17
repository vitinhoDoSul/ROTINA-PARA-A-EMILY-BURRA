using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Rotinaa17.Models;

namespace Rotinaa17.Context
{
    public class AgendaContext : DbContext
    {
        public AgendaContext(DbContextOptions<AgendaContext> options)
            : base (options) { }

            public DbSet<Contato> Contatos {get; set;}
    }
}