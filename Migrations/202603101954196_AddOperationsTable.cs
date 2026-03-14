namespace MaterialManagementAuth.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class AddOperationsTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Operations",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    Type = c.String(nullable: false, maxLength: 20),
                    Quantity = c.Int(nullable: false),
                    Date = c.DateTime(nullable: false),
                    MaterialId = c.Int(nullable: false),
                    UserId = c.String(maxLength: 128),
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.tb_Materials", t => t.MaterialId, cascadeDelete: true)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .Index(t => t.MaterialId)
                .Index(t => t.UserId);
        }

        public override void Down()
        {
            DropForeignKey("dbo.Operations", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.Operations", "MaterialId", "dbo.tb_Materials");
            DropIndex("dbo.Operations", new[] { "UserId" });
            DropIndex("dbo.Operations", new[] { "MaterialId" });
            DropTable("dbo.Operations");
        }
    }
}