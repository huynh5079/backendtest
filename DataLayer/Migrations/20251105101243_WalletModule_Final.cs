using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataLayer.Migrations
{
    /// <inheritdoc />
    public partial class WalletModule_Final : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__Class__Education__09A971A2",
                table: "Class");

            migrationBuilder.DropForeignKey(
                name: "FK__Class__SubjectId__08B54D69",
                table: "Class");

            migrationBuilder.DropForeignKey(
                name: "FK_ClassRequest_EducationLevel_EducationLevelId",
                table: "ClassRequest");

            migrationBuilder.DropForeignKey(
                name: "FK__ClassRequ__Subje__0C85DE4D",
                table: "ClassRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_ClassSchedule_Class",
                table: "ClassSchedule");

            migrationBuilder.DropForeignKey(
                name: "FK__StudentPr__Educa__03F0984C",
                table: "StudentProfile");

            migrationBuilder.DropForeignKey(
                name: "FK__Transacti__Walle__1CBC4616",
                table: "Transaction");

            migrationBuilder.DropForeignKey(
                name: "FK__Wallet__UserId__1BC821DD",
                table: "Wallet");

            migrationBuilder.DropTable(
                name: "EducationLevel");

            migrationBuilder.DropTable(
                name: "RecurringSchedule");

            migrationBuilder.DropTable(
                name: "Subject");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Wallet__84D4F90EC6481D7E",
                table: "Wallet");

            migrationBuilder.DropIndex(
                name: "IX_Wallet_UserId",
                table: "Wallet");

            migrationBuilder.DropIndex(
                name: "UQ__User__A9D105343AB23C97",
                table: "User");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Transact__55433A6BD42E289E",
                table: "Transaction");

            migrationBuilder.DropIndex(
                name: "IX_StudentProfile_EducationLevelId",
                table: "StudentProfile");

            migrationBuilder.DropIndex(
                name: "IX_ClassRequest_EducationLevelId",
                table: "ClassRequest");

            migrationBuilder.DropIndex(
                name: "IX_ClassRequest_SubjectId",
                table: "ClassRequest");

            migrationBuilder.DropIndex(
                name: "IX_Class_EducationLevelId",
                table: "Class");

            migrationBuilder.DropIndex(
                name: "IX_Class_SubjectId",
                table: "Class");

            migrationBuilder.DropColumn(
                name: "EducationLevelId",
                table: "StudentProfile");

            migrationBuilder.DropColumn(
                name: "Session",
                table: "ClassSchedule");

            migrationBuilder.DropColumn(
                name: "Slot",
                table: "ClassSchedule");

            migrationBuilder.DropColumn(
                name: "EducationLevelId",
                table: "ClassRequest");

            migrationBuilder.DropColumn(
                name: "SessionCount",
                table: "ClassRequest");

            migrationBuilder.DropColumn(
                name: "EducationLevelId",
                table: "Class");

            migrationBuilder.DropColumn(
                name: "SubjectId",
                table: "Class");

            migrationBuilder.DropColumn(
                name: "TotalSessions",
                table: "Class");

            migrationBuilder.RenameColumn(
                name: "ClassId",
                table: "ClassSchedule",
                newName: "ClassID");

            migrationBuilder.RenameIndex(
                name: "IX_ClassSchedule_ClassId",
                table: "ClassSchedule",
                newName: "IX_ClassSchedule_ClassID");

            migrationBuilder.RenameColumn(
                name: "SubjectId",
                table: "ClassRequest",
                newName: "EducationLevel");

            migrationBuilder.RenameColumn(
                name: "TeachingFormat",
                table: "Class",
                newName: "OnlineStudyLink");

            migrationBuilder.RenameColumn(
                name: "Address",
                table: "Class",
                newName: "Mode");

            migrationBuilder.AlterColumn<decimal>(
                name: "Balance",
                table: "Wallet",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,0)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Currency",
                table: "Wallet",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "VND");

            migrationBuilder.AddColumn<bool>(
                name: "IsFrozen",
                table: "Wallet",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "Wallet",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "Transaction",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Transaction",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Amount",
                table: "Transaction",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,0)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CounterpartyUserId",
                table: "Transaction",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "Transaction",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EducationLevel",
                table: "StudentProfile",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "ClassSchedule",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "(getdate())");

            migrationBuilder.AlterColumn<TimeOnly>(
                name: "StartTime",
                table: "ClassSchedule",
                type: "time",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<TimeOnly>(
                name: "EndTime",
                table: "ClassSchedule",
                type: "time",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<byte>(
                name: "DayOfWeek",
                table: "ClassSchedule",
                type: "tinyint",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "ClassSchedule",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "(getdate())");

            migrationBuilder.AlterColumn<TimeSpan>(
                name: "StartTime",
                table: "ClassRequestSchedule",
                type: "time",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<TimeSpan>(
                name: "EndTime",
                table: "ClassRequestSchedule",
                type: "time",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<byte>(
                name: "DayOfWeek",
                table: "ClassRequestSchedule",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ClassStartDate",
                table: "ClassRequest",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OnlineStudyLink",
                table: "ClassRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Subject",
                table: "ClassRequest",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ClassStartDate",
                table: "Class",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EducationLevel",
                table: "Class",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "Class",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Subject",
                table: "Class",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK__Wallet__84D4F90E",
                table: "Wallet",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Transact__55433A6B",
                table: "Transaction",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "TutorApplication",
                columns: table => new
                {
                    ApplicationId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClassRequestId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    TutorId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Pending"),
                    AppliedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    Id = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TutorApp__C93A4C990407478F", x => x.ApplicationId);
                    table.ForeignKey(
                        name: "FK_Application_Request",
                        column: x => x.ClassRequestId,
                        principalTable: "ClassRequest",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Application_Tutor",
                        column: x => x.TutorId,
                        principalTable: "TutorProfile",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "UQ_Wallet_UserId",
                table: "Wallet",
                column: "UserId",
                unique: true,
                filter: "[UserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UQ__User__A9D105343AB23C97",
                table: "User",
                column: "Email",
                unique: true,
                filter: "([Email] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_TutorApplication_ClassRequestId",
                table: "TutorApplication",
                column: "ClassRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_TutorApplication_TutorId",
                table: "TutorApplication",
                column: "TutorId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClassSchedule_Class",
                table: "ClassSchedule",
                column: "ClassID",
                principalTable: "Class",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Transaction_Wallet",
                table: "Transaction",
                column: "WalletId",
                principalTable: "Wallet",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Wallet_User",
                table: "Wallet",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClassSchedule_Class",
                table: "ClassSchedule");

            migrationBuilder.DropForeignKey(
                name: "FK_Transaction_Wallet",
                table: "Transaction");

            migrationBuilder.DropForeignKey(
                name: "FK_Wallet_User",
                table: "Wallet");

            migrationBuilder.DropTable(
                name: "TutorApplication");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Wallet__84D4F90E",
                table: "Wallet");

            migrationBuilder.DropIndex(
                name: "UQ_Wallet_UserId",
                table: "Wallet");

            migrationBuilder.DropIndex(
                name: "UQ__User__A9D105343AB23C97",
                table: "User");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Transact__55433A6B",
                table: "Transaction");

            migrationBuilder.DropColumn(
                name: "Currency",
                table: "Wallet");

            migrationBuilder.DropColumn(
                name: "IsFrozen",
                table: "Wallet");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "Wallet");

            migrationBuilder.DropColumn(
                name: "CounterpartyUserId",
                table: "Transaction");

            migrationBuilder.DropColumn(
                name: "Note",
                table: "Transaction");

            migrationBuilder.DropColumn(
                name: "EducationLevel",
                table: "StudentProfile");

            migrationBuilder.DropColumn(
                name: "DayOfWeek",
                table: "ClassRequestSchedule");

            migrationBuilder.DropColumn(
                name: "ClassStartDate",
                table: "ClassRequest");

            migrationBuilder.DropColumn(
                name: "OnlineStudyLink",
                table: "ClassRequest");

            migrationBuilder.DropColumn(
                name: "Subject",
                table: "ClassRequest");

            migrationBuilder.DropColumn(
                name: "ClassStartDate",
                table: "Class");

            migrationBuilder.DropColumn(
                name: "EducationLevel",
                table: "Class");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "Class");

            migrationBuilder.DropColumn(
                name: "Subject",
                table: "Class");

            migrationBuilder.RenameColumn(
                name: "ClassID",
                table: "ClassSchedule",
                newName: "ClassId");

            migrationBuilder.RenameIndex(
                name: "IX_ClassSchedule_ClassID",
                table: "ClassSchedule",
                newName: "IX_ClassSchedule_ClassId");

            migrationBuilder.RenameColumn(
                name: "EducationLevel",
                table: "ClassRequest",
                newName: "SubjectId");

            migrationBuilder.RenameColumn(
                name: "OnlineStudyLink",
                table: "Class",
                newName: "TeachingFormat");

            migrationBuilder.RenameColumn(
                name: "Mode",
                table: "Class",
                newName: "Address");

            migrationBuilder.AlterColumn<decimal>(
                name: "Balance",
                table: "Wallet",
                type: "decimal(18,0)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldDefaultValue: 0m);

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "Transaction",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(32)",
                oldMaxLength: 32,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Transaction",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(32)",
                oldMaxLength: 32,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Amount",
                table: "Transaction",
                type: "decimal(18,0)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<string>(
                name: "EducationLevelId",
                table: "StudentProfile",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "ClassSchedule",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "(getdate())",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "StartTime",
                table: "ClassSchedule",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(TimeOnly),
                oldType: "time");

            migrationBuilder.AlterColumn<string>(
                name: "EndTime",
                table: "ClassSchedule",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(TimeOnly),
                oldType: "time");

            migrationBuilder.AlterColumn<string>(
                name: "DayOfWeek",
                table: "ClassSchedule",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "ClassSchedule",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "(getdate())",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<string>(
                name: "Session",
                table: "ClassSchedule",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Slot",
                table: "ClassSchedule",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<DateTime>(
                name: "StartTime",
                table: "ClassRequestSchedule",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(TimeSpan),
                oldType: "time");

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndTime",
                table: "ClassRequestSchedule",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(TimeSpan),
                oldType: "time");

            migrationBuilder.AddColumn<string>(
                name: "EducationLevelId",
                table: "ClassRequest",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SessionCount",
                table: "ClassRequest",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EducationLevelId",
                table: "Class",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SubjectId",
                table: "Class",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TotalSessions",
                table: "Class",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK__Wallet__84D4F90EC6481D7E",
                table: "Wallet",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Transact__55433A6BD42E289E",
                table: "Transaction",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "EducationLevel",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LevelName = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Educatio__6F6237CDB26778B5", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RecurringSchedule",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClassID = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DayOfWeek = table.Column<byte>(type: "tinyint", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecurringSchedule", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecurringSchedule_Class",
                        column: x => x.ClassID,
                        principalTable: "Class",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Subject",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SubjectName = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Subject__AC1BA3A8ED7AD384", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Wallet_UserId",
                table: "Wallet",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "UQ__User__A9D105343AB23C97",
                table: "User",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_StudentProfile_EducationLevelId",
                table: "StudentProfile",
                column: "EducationLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassRequest_EducationLevelId",
                table: "ClassRequest",
                column: "EducationLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassRequest_SubjectId",
                table: "ClassRequest",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_Class_EducationLevelId",
                table: "Class",
                column: "EducationLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_Class_SubjectId",
                table: "Class",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_RecurringSchedule_ClassID",
                table: "RecurringSchedule",
                column: "ClassID");

            migrationBuilder.AddForeignKey(
                name: "FK__Class__Education__09A971A2",
                table: "Class",
                column: "EducationLevelId",
                principalTable: "EducationLevel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK__Class__SubjectId__08B54D69",
                table: "Class",
                column: "SubjectId",
                principalTable: "Subject",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ClassRequest_EducationLevel_EducationLevelId",
                table: "ClassRequest",
                column: "EducationLevelId",
                principalTable: "EducationLevel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK__ClassRequ__Subje__0C85DE4D",
                table: "ClassRequest",
                column: "SubjectId",
                principalTable: "Subject",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ClassSchedule_Class",
                table: "ClassSchedule",
                column: "ClassId",
                principalTable: "Class",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__StudentPr__Educa__03F0984C",
                table: "StudentProfile",
                column: "EducationLevelId",
                principalTable: "EducationLevel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK__Transacti__Walle__1CBC4616",
                table: "Transaction",
                column: "WalletId",
                principalTable: "Wallet",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK__Wallet__UserId__1BC821DD",
                table: "Wallet",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id");
        }
    }
}
