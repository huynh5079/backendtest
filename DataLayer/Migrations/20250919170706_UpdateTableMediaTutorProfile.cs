using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataLayer.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTableMediaTutorProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Certificates",
                table: "TutorProfile");

            migrationBuilder.DropColumn(
                name: "QualityScore",
                table: "Media");

            migrationBuilder.DropColumn(
                name: "Summary",
                table: "Media");

            migrationBuilder.DropColumn(
                name: "Transcript",
                table: "Media");

            migrationBuilder.RenameColumn(
                name: "Experience",
                table: "TutorProfile",
                newName: "ExperienceDetails");

            migrationBuilder.AddColumn<string>(
                name: "EducationLevel",
                table: "TutorProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Major",
                table: "TutorProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialSkills",
                table: "TutorProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TeachingExperienceYears",
                table: "TutorProfile",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TeachingLevel",
                table: "TutorProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TeachingSubjects",
                table: "TutorProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "University",
                table: "TutorProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RoleName",
                table: "Role",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "MediaType",
                table: "Media",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FileUrl",
                table: "Media",
                type: "nvarchar(1024)",
                maxLength: 1024,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Context",
                table: "Media",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "Media",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<long>(
                name: "FileSize",
                table: "Media",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "OwnerUserId",
                table: "Media",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ProviderPublicId",
                table: "Media",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TutorProfileId",
                table: "Media",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Media_OwnerUserId",
                table: "Media",
                column: "OwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Media_TutorProfileId",
                table: "Media",
                column: "TutorProfileId");

            migrationBuilder.AddForeignKey(
                name: "FK_Media_TutorProfile_TutorProfileId",
                table: "Media",
                column: "TutorProfileId",
                principalTable: "TutorProfile",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Media_User_OwnerUserId",
                table: "Media",
                column: "OwnerUserId",
                principalTable: "User",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Media_TutorProfile_TutorProfileId",
                table: "Media");

            migrationBuilder.DropForeignKey(
                name: "FK_Media_User_OwnerUserId",
                table: "Media");

            migrationBuilder.DropIndex(
                name: "IX_Media_OwnerUserId",
                table: "Media");

            migrationBuilder.DropIndex(
                name: "IX_Media_TutorProfileId",
                table: "Media");

            migrationBuilder.DropColumn(
                name: "EducationLevel",
                table: "TutorProfile");

            migrationBuilder.DropColumn(
                name: "Major",
                table: "TutorProfile");

            migrationBuilder.DropColumn(
                name: "SpecialSkills",
                table: "TutorProfile");

            migrationBuilder.DropColumn(
                name: "TeachingExperienceYears",
                table: "TutorProfile");

            migrationBuilder.DropColumn(
                name: "TeachingLevel",
                table: "TutorProfile");

            migrationBuilder.DropColumn(
                name: "TeachingSubjects",
                table: "TutorProfile");

            migrationBuilder.DropColumn(
                name: "University",
                table: "TutorProfile");

            migrationBuilder.DropColumn(
                name: "Context",
                table: "Media");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "Media");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "Media");

            migrationBuilder.DropColumn(
                name: "OwnerUserId",
                table: "Media");

            migrationBuilder.DropColumn(
                name: "ProviderPublicId",
                table: "Media");

            migrationBuilder.DropColumn(
                name: "TutorProfileId",
                table: "Media");

            migrationBuilder.RenameColumn(
                name: "ExperienceDetails",
                table: "TutorProfile",
                newName: "Experience");

            migrationBuilder.AddColumn<string>(
                name: "Certificates",
                table: "TutorProfile",
                type: "text",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RoleName",
                table: "Role",
                type: "int",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "MediaType",
                table: "Media",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "FileUrl",
                table: "Media",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1024)",
                oldMaxLength: 1024);

            migrationBuilder.AddColumn<double>(
                name: "QualityScore",
                table: "Media",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Summary",
                table: "Media",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Transcript",
                table: "Media",
                type: "text",
                nullable: true);
        }
    }
}
