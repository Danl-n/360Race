namespace _360Race_Backend.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Carreras",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Fecha = c.DateTime(nullable: false),
                        NumeroCarrera = c.Int(nullable: false),
                        NombreCircuito = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Equipoes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false),
                        Nacionalidad = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Pilotoes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false),
                        Equipo = c.String(nullable: false),
                        Nacionalidad = c.String(),
                        FechaNacimiento = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.RankingEquipoes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Temporada = c.Int(nullable: false),
                        Posicion = c.Int(nullable: false),
                        Puntaje = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.RankingPilotoes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Temporada = c.Int(nullable: false),
                        IdPiloto = c.Int(nullable: false),
                        Posición = c.Int(nullable: false),
                        Puntaje = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Usuarios",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NombreUsuario = c.String(nullable: false),
                        Password = c.String(nullable: false),
                        Rol = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Usuarios");
            DropTable("dbo.RankingPilotoes");
            DropTable("dbo.RankingEquipoes");
            DropTable("dbo.Pilotoes");
            DropTable("dbo.Equipoes");
            DropTable("dbo.Carreras");
        }
    }
}
