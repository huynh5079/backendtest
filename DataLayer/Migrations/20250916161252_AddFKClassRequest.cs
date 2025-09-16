using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddFKClassRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EducationLevelId",
                table: "ClassRequest",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClassRequest_EducationLevelId",
                table: "ClassRequest",
                column: "EducationLevelId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClassRequest_EducationLevel_EducationLevelId",
                table: "ClassRequest",
                column: "EducationLevelId",
                principalTable: "EducationLevel",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClassRequest_EducationLevel_EducationLevelId",
                table: "ClassRequest");

            migrationBuilder.DropIndex(
                name: "IX_ClassRequest_EducationLevelId",
                table: "ClassRequest");

            migrationBuilder.DropColumn(
                name: "EducationLevelId",
                table: "ClassRequest");
        }
    }
}
