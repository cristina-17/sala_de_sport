using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using sala_de_sport.Models;

namespace sala_de_sport.Data
{
    public class sala_de_sportContext : IdentityDbContext
    {
        public sala_de_sportContext (DbContextOptions<sala_de_sportContext> options)
            : base(options)
        {
        }

        public DbSet<sala_de_sport.Models.Member> Member { get; set; } = default!;
        public DbSet<sala_de_sport.Models.Trainer> Trainer { get; set; } = default!;
        public DbSet<sala_de_sport.Models.Studio> Studio { get; set; } = default!;
        public DbSet<sala_de_sport.Models.GymClass> GymClass { get; set; } = default!;
        public DbSet<sala_de_sport.Models.Booking> Booking { get; set; } = default!;
    }
}
