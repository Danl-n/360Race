namespace _360Race_Backend.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateModels : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.RankingEquipoes", "Nombre", c => c.String());
            AddColumn("dbo.RankingPilotoes", "Piloto", c => c.String());
            DropColumn("dbo.RankingEquipoes", "Temporada");
            DropColumn("dbo.RankingPilotoes", "Temporada");
            DropColumn("dbo.RankingPilotoes", "IdPiloto");
        }
        
        public override void Down()
        {
            AddColumn("dbo.RankingPilotoes", "IdPiloto", c => c.Int(nullable: false));
            AddColumn("dbo.RankingPilotoes", "Temporada", c => c.Int(nullable: false));
            AddColumn("dbo.RankingEquipoes", "Temporada", c => c.Int(nullable: false));
            DropColumn("dbo.RankingPilotoes", "Piloto");
            DropColumn("dbo.RankingEquipoes", "Nombre");
        }
    }
}
