using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace FidelidadeService.Data.Migrations
{
    public partial class Iniciando : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CHAVE_LOJA",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Chave = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CodigoLoja = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CHAVE_LOJA", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "CHAVE_LOJA",
                columns: new[] { "Id", "Chave", "CodigoLoja" },
                values: new object[] { new Guid("442d87a0-0534-4071-9784-4ebd79bec74c"), "4B335B6F-9C4D-47F7-B798-C46FFBC4881A", "1" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CHAVE_LOJA");
        }
    }
}
