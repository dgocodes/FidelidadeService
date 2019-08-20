using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace FidelidadeService.Data.Migrations
{
    public partial class Addsaldo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CHAVE_LOJA",
                keyColumn: "Id",
                keyValue: new Guid("442d87a0-0534-4071-9784-4ebd79bec74c"));

            migrationBuilder.CreateTable(
                name: "SALDO_HISTORICO",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Cliente = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    SaldoPontos = table.Column<int>(type: "int", nullable: false),
                    SaldoReais = table.Column<decimal>(type: "decimal(15,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SALDO_HISTORICO", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "CHAVE_LOJA",
                columns: new[] { "Id", "Chave", "CodigoLoja" },
                values: new object[] { new Guid("8f2f7104-dbd7-4bba-8de6-b7e737e91729"), "4B335B6F-9C4D-47F7-B798-C46FFBC4881A", "1" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SALDO_HISTORICO");

            migrationBuilder.DeleteData(
                table: "CHAVE_LOJA",
                keyColumn: "Id",
                keyValue: new Guid("8f2f7104-dbd7-4bba-8de6-b7e737e91729"));

            migrationBuilder.InsertData(
                table: "CHAVE_LOJA",
                columns: new[] { "Id", "Chave", "CodigoLoja" },
                values: new object[] { new Guid("442d87a0-0534-4071-9784-4ebd79bec74c"), "4B335B6F-9C4D-47F7-B798-C46FFBC4881A", "1" });
        }
    }
}
