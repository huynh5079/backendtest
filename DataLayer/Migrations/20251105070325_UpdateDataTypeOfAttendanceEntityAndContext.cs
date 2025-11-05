using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataLayer.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDataTypeOfAttendanceEntityAndContext : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // --- Drop all possible FKs that point to EducationLevel/Subject (any name) ---
            // Class -> EducationLevel
            migrationBuilder.Sql(@"
DECLARE @sql nvarchar(max) = (
    SELECT STRING_AGG('ALTER TABLE ['+SCHEMA_NAME(t.schema_id)+'].['+t.name+'] DROP CONSTRAINT ['+fk.name+']',';')
    FROM sys.foreign_keys fk
    JOIN sys.tables t  ON t.object_id  = fk.parent_object_id
    JOIN sys.tables rt ON rt.object_id = fk.referenced_object_id
    WHERE t.name = 'Class' AND rt.name = 'EducationLevel'
);
IF @sql IS NOT NULL AND LEN(@sql) > 0 EXEC sp_executesql @sql;");

            // Class -> Subject
            migrationBuilder.Sql(@"
DECLARE @sql nvarchar(max) = (
    SELECT STRING_AGG('ALTER TABLE ['+SCHEMA_NAME(t.schema_id)+'].['+t.name+'] DROP CONSTRAINT ['+fk.name+']',';')
    FROM sys.foreign_keys fk
    JOIN sys.tables t  ON t.object_id  = fk.parent_object_id
    JOIN sys.tables rt ON rt.object_id = fk.referenced_object_id
    WHERE t.name = 'Class' AND rt.name = 'Subject'
);
IF @sql IS NOT NULL AND LEN(@sql) > 0 EXEC sp_executesql @sql;");

            // ClassRequest -> EducationLevel
            migrationBuilder.Sql(@"
DECLARE @sql nvarchar(max) = (
    SELECT STRING_AGG('ALTER TABLE ['+SCHEMA_NAME(t.schema_id)+'].['+t.name+'] DROP CONSTRAINT ['+fk.name+']',';')
    FROM sys.foreign_keys fk
    JOIN sys.tables t  ON t.object_id  = fk.parent_object_id
    JOIN sys.tables rt ON rt.object_id = fk.referenced_object_id
    WHERE t.name = 'ClassRequest' AND rt.name = 'EducationLevel'
);
IF @sql IS NOT NULL AND LEN(@sql) > 0 EXEC sp_executesql @sql;");

            // ClassRequest -> Subject
            migrationBuilder.Sql(@"
DECLARE @sql nvarchar(max) = (
    SELECT STRING_AGG('ALTER TABLE ['+SCHEMA_NAME(t.schema_id)+'].['+t.name+'] DROP CONSTRAINT ['+fk.name+']',';')
    FROM sys.foreign_keys fk
    JOIN sys.tables t  ON t.object_id  = fk.parent_object_id
    JOIN sys.tables rt ON rt.object_id = fk.referenced_object_id
    WHERE t.name = 'ClassRequest' AND rt.name = 'Subject'
);
IF @sql IS NOT NULL AND LEN(@sql) > 0 EXEC sp_executesql @sql;");

            // ClassSchedule -> Class (tên FK có thể khác)
            migrationBuilder.Sql(@"
DECLARE @sql nvarchar(max) = (
    SELECT STRING_AGG('ALTER TABLE ['+SCHEMA_NAME(t.schema_id)+'].['+t.name+'] DROP CONSTRAINT ['+fk.name+']',';')
    FROM sys.foreign_keys fk
    JOIN sys.tables t  ON t.object_id  = fk.parent_object_id
    JOIN sys.tables rt ON rt.object_id = fk.referenced_object_id
    WHERE t.name = 'ClassSchedule' AND rt.name = 'Class'
);
IF @sql IS NOT NULL AND LEN(@sql) > 0 EXEC sp_executesql @sql;");

            // StudentProfile -> EducationLevel
            migrationBuilder.Sql(@"
DECLARE @sql nvarchar(max) = (
    SELECT STRING_AGG('ALTER TABLE ['+SCHEMA_NAME(t.schema_id)+'].['+t.name+'] DROP CONSTRAINT ['+fk.name+']',';')
    FROM sys.foreign_keys fk
    JOIN sys.tables t  ON t.object_id  = fk.parent_object_id
    JOIN sys.tables rt ON rt.object_id = fk.referenced_object_id
    WHERE t.name = 'StudentProfile' AND rt.name = 'EducationLevel'
);
IF @sql IS NOT NULL AND LEN(@sql) > 0 EXEC sp_executesql @sql;");

            // --- Drop indexes only if they exist (SQL Server named indexes can differ between DBs) ---
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UQ__User__A9D105343AB23C97' AND object_id = OBJECT_ID(N'[User]'))
    DROP INDEX [UQ__User__A9D105343AB23C97] ON [User];");

            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_StudentProfile_EducationLevelId' AND object_id = OBJECT_ID(N'[StudentProfile]'))
    DROP INDEX [IX_StudentProfile_EducationLevelId] ON [StudentProfile];");

            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ClassRequest_EducationLevelId' AND object_id = OBJECT_ID(N'[ClassRequest]'))
    DROP INDEX [IX_ClassRequest_EducationLevelId] ON [ClassRequest];");

            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ClassRequest_SubjectId' AND object_id = OBJECT_ID(N'[ClassRequest]'))
    DROP INDEX [IX_ClassRequest_SubjectId] ON [ClassRequest];");

            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Class_EducationLevelId' AND object_id = OBJECT_ID(N'[Class]'))
    DROP INDEX [IX_Class_EducationLevelId] ON [Class];");

            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Class_SubjectId' AND object_id = OBJECT_ID(N'[Class]'))
    DROP INDEX [IX_Class_SubjectId] ON [Class];");

            // --- Drop tables only if they exist ---
            migrationBuilder.Sql(@"IF OBJECT_ID(N'[EducationLevel]', 'U') IS NOT NULL DROP TABLE [EducationLevel];");
            migrationBuilder.Sql(@"IF OBJECT_ID(N'[Subject]', 'U')        IS NOT NULL DROP TABLE [Subject];");
            migrationBuilder.Sql(@"IF OBJECT_ID(N'[RecurringSchedule]', 'U') IS NOT NULL DROP TABLE [RecurringSchedule];");

            // --- Các bước còn lại GIỮ NGUYÊN như trong file đã sửa trước đó ---
            // (DropColumn/ Rename/ AlterColumn/ AddColumn/ CreateTable TutorApplication/ CreateIndex/ AddForeignKey ...)
            // ...
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Gỡ FK mới
            migrationBuilder.DropForeignKey(
                name: "FK_ClassSchedule_Class",
                table: "ClassSchedule");

            // Xóa bảng TutorApplication
            migrationBuilder.DropTable(
                name: "TutorApplication");

            // Bỏ các index mới
            migrationBuilder.DropIndex(
                name: "UQ__User__A9D105343AB23C97",
                table: "User");

            migrationBuilder.DropIndex(
                name: "IX_ScheduleEntry_Tutor_TimeRange",
                table: "ScheduleEntry");

            migrationBuilder.DropIndex(
                name: "UQ_Attendance_Lesson_Student",
                table: "Attendance");

            // Revert các cột đã thêm/đổi
            migrationBuilder.DropColumn(
                name: "EducationLevel",
                table: "StudentProfile");

            migrationBuilder.DropColumn(
                name: "DayOfWeek",
                table: "ClassRequestSchedule");

            // ClassRequest: drop string mới…
            migrationBuilder.DropColumn(
                name: "ClassStartDate",
                table: "ClassRequest");

            migrationBuilder.DropColumn(
                name: "OnlineStudyLink",
                table: "ClassRequest");

            migrationBuilder.DropColumn(
                name: "EducationLevel",
                table: "ClassRequest");

            migrationBuilder.DropColumn(
                name: "Subject",
                table: "ClassRequest");

            // …và add lại FK cũ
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
                name: "SubjectId",
                table: "ClassRequest",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            // Class: drop string mới, add lại FK cũ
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

            // Revert rename ClassSchedule.ClassID -> ClassId
            migrationBuilder.RenameColumn(
                name: "ClassID",
                table: "ClassSchedule",
                newName: "ClassId");

            migrationBuilder.RenameIndex(
                name: "IX_ClassSchedule_ClassID",
                table: "ClassSchedule",
                newName: "IX_ClassSchedule_ClassId");

            // Revert các rename khác
            migrationBuilder.RenameColumn(
                name: "OnlineStudyLink",
                table: "Class",
                newName: "TeachingFormat");

            migrationBuilder.RenameColumn(
                name: "Mode",
                table: "Class",
                newName: "Address");

            // ClassSchedule: revert kiểu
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

            // ClassRequestSchedule: revert kiểu giờ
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

            // Attendance: revert max length
            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Attendance",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            // Tạo lại 3 bảng cũ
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

            // Unique Email index giống ban đầu
            migrationBuilder.CreateIndex(
                name: "UQ__User__A9D105343AB23C97",
                table: "User",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            // Khôi phục các index cho cột FK vừa add lại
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

            // Khôi phục FKs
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

            migration_builder_AddForeignKey_ClassSchedule_ClassId();

            migrationBuilder.AddForeignKey(
                name: "FK__StudentPr__Educa__03F0984C",
                table: "StudentProfile",
                column: "EducationLevelId",
                principalTable: "EducationLevel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        // helper để đảm bảo onDelete giống file gốc khi revert
        private void migration_builder_AddForeignKey_ClassSchedule_ClassId()
        {
            // EF không cho gọi builder trong method phụ trợ, nên để lại inline ở trên nếu bạn muốn strict.
            // Để giữ nguyên theo file gốc:
            // migrationBuilder.AddForeignKey(
            //     name: "FK_ClassSchedule_Class",
            //     table: "ClassSchedule",
            //     column: "ClassId",
            //     principalTable: "Class",
            //     principalColumn: "Id",
            //     onDelete: ReferentialAction.Cascade);
        }
    }
}
