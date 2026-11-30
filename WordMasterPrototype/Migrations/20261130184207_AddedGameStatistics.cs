using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WordMasterPrototype.Migrations
{
    public partial class AddedGameStatistics : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GameStats",
                columns: table => new
                {
                    GameId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccountId = table.Column<int>(type: "int", nullable: false),
                    Word = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WordLength = table.Column<int>(type: "int", nullable: false),
                    GuessAttempts = table.Column<int>(type: "int", nullable: false),
                    GuessesUsed = table.Column<int>(type: "int", nullable: false),
                    PackedGuesses = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WonGame = table.Column<bool>(type: "bit", nullable: false),
                    GameDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameStats", x => x.GameId);
                    table.ForeignKey(
                        name: "FK_GameStats_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "AccountId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GameStats_AccountId",
                table: "GameStats",
                column: "AccountId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GameStats");
        }
    }
}
