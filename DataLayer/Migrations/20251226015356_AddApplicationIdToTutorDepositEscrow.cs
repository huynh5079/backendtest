using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddApplicationIdToTutorDepositEscrow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ClassId",
                table: "TutorDepositEscrow",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450);

            migrationBuilder.AddColumn<string>(
                name: "ApplicationId",
                table: "TutorDepositEscrow",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TutorDepositEscrow_ApplicationId",
                table: "TutorDepositEscrow",
                column: "ApplicationId");

            migrationBuilder.AddForeignKey(
                name: "FK_TutorDepositEscrow_TutorApplication_ApplicationId",
                table: "TutorDepositEscrow",
                column: "ApplicationId",
                principalTable: "TutorApplication",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TutorDepositEscrow_TutorApplication_ApplicationId",
                table: "TutorDepositEscrow");

            migrationBuilder.DropIndex(
                name: "IX_TutorDepositEscrow_ApplicationId",
                table: "TutorDepositEscrow");

            migrationBuilder.DropColumn(
                name: "ApplicationId",
                table: "TutorDepositEscrow");

            migrationBuilder.AlterColumn<string>(
                name: "ClassId",
                table: "TutorDepositEscrow",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450,
                oldNullable: true);
        }
    }
}
