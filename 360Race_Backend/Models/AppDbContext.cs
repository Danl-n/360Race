using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace _360Race_Backend.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("name=AppDbContext")
            {
            }
        public DbSet<Carrera> Carreras { get; set; }
        public DbSet<Equipo> Equipos { get; set; }
        public DbSet<Piloto> Pilotos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<RankingPiloto> RankingPilotos { get; set; }
        public DbSet<RankingEquipo> RankingEquipos { get; set; }
    }
}