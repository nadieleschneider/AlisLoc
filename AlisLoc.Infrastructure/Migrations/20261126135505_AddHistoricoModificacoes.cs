using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlisLoc.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddHistoricoModificacoes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Contratos_Imoveis_ImovelId",
                table: "Contratos");

            migrationBuilder.DropForeignKey(
                name: "FK_Contratos_Locatarios_LocatarioId",
                table: "Contratos");

            migrationBuilder.DropForeignKey(
                name: "FK_Imoveis_Locadores_LocadorId",
                table: "Imoveis");

            migrationBuilder.CreateTable(
                name: "HistoricoModificacoes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DataHora = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Usuario = table.Column<string>(type: "TEXT", nullable: false),
                    Acao = table.Column<string>(type: "TEXT", nullable: false),
                    Detalhes = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistoricoModificacoes", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Contratos_Imoveis_ImovelId",
                table: "Contratos",
                column: "ImovelId",
                principalTable: "Imoveis",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Contratos_Locatarios_LocatarioId",
                table: "Contratos",
                column: "LocatarioId",
                principalTable: "Locatarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Imoveis_Locadores_LocadorId",
                table: "Imoveis",
                column: "LocadorId",
                principalTable: "Locadores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Contratos_Imoveis_ImovelId",
                table: "Contratos");

            migrationBuilder.DropForeignKey(
                name: "FK_Contratos_Locatarios_LocatarioId",
                table: "Contratos");

            migrationBuilder.DropForeignKey(
                name: "FK_Imoveis_Locadores_LocadorId",
                table: "Imoveis");

            migrationBuilder.DropTable(
                name: "HistoricoModificacoes");

            migrationBuilder.AddForeignKey(
                name: "FK_Contratos_Imoveis_ImovelId",
                table: "Contratos",
                column: "ImovelId",
                principalTable: "Imoveis",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Contratos_Locatarios_LocatarioId",
                table: "Contratos",
                column: "LocatarioId",
                principalTable: "Locatarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Imoveis_Locadores_LocadorId",
                table: "Imoveis",
                column: "LocadorId",
                principalTable: "Locadores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
