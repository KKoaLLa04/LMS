using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCourseContentManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "content_size_bytes",
                table: "lessons",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "content_type",
                table: "lessons",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "content_url",
                table: "lessons",
                type: "nvarchar(1024)",
                maxLength: 1024,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "description",
                table: "lessons",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "course_versions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    course_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    version_number = table.Column<int>(type: "int", nullable: false),
                    snapshot = table.Column<string>(type: "text", nullable: false),
                    change_notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    created_by_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_course_versions", x => x.id);
                    table.ForeignKey(
                        name: "FK_course_versions_courses_course_id",
                        column: x => x.course_id,
                        principalTable: "courses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_course_versions_users_created_by_id",
                        column: x => x.created_by_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "lesson_prerequisites",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    lesson_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    prerequisite_lesson_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lesson_prerequisites", x => x.id);
                    table.CheckConstraint("chk_no_self_prerequisite", "lesson_id <> prerequisite_lesson_id");
                    table.ForeignKey(
                        name: "FK_lesson_prerequisites_lessons_lesson_id",
                        column: x => x.lesson_id,
                        principalTable: "lessons",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_lesson_prerequisites_lessons_prerequisite_lesson_id",
                        column: x => x.prerequisite_lesson_id,
                        principalTable: "lessons",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "shared_resources",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    name = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    file_url = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false),
                    file_type = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    file_size_bytes = table.Column<long>(type: "bigint", nullable: false),
                    mime_type = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    tags = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false),
                    uploaded_by_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_shared_resources", x => x.id);
                    table.ForeignKey(
                        name: "FK_shared_resources_users_uploaded_by_id",
                        column: x => x.uploaded_by_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "lesson_shared_resources",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    lesson_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    shared_resource_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lesson_shared_resources", x => x.id);
                    table.ForeignKey(
                        name: "FK_lesson_shared_resources_lessons_lesson_id",
                        column: x => x.lesson_id,
                        principalTable: "lessons",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_lesson_shared_resources_shared_resources_shared_resource_id",
                        column: x => x.shared_resource_id,
                        principalTable: "shared_resources",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_course_versions_course_id_version_number",
                table: "course_versions",
                columns: new[] { "course_id", "version_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_course_versions_created_by_id",
                table: "course_versions",
                column: "created_by_id");

            migrationBuilder.CreateIndex(
                name: "IX_lesson_prerequisites_lesson_id_prerequisite_lesson_id",
                table: "lesson_prerequisites",
                columns: new[] { "lesson_id", "prerequisite_lesson_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_lesson_prerequisites_prerequisite_lesson_id",
                table: "lesson_prerequisites",
                column: "prerequisite_lesson_id");

            migrationBuilder.CreateIndex(
                name: "IX_lesson_shared_resources_lesson_id_shared_resource_id",
                table: "lesson_shared_resources",
                columns: new[] { "lesson_id", "shared_resource_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_lesson_shared_resources_shared_resource_id",
                table: "lesson_shared_resources",
                column: "shared_resource_id");

            migrationBuilder.CreateIndex(
                name: "IX_shared_resources_file_type",
                table: "shared_resources",
                column: "file_type");

            migrationBuilder.CreateIndex(
                name: "IX_shared_resources_uploaded_by_id",
                table: "shared_resources",
                column: "uploaded_by_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "course_versions");

            migrationBuilder.DropTable(
                name: "lesson_prerequisites");

            migrationBuilder.DropTable(
                name: "lesson_shared_resources");

            migrationBuilder.DropTable(
                name: "shared_resources");

            migrationBuilder.DropColumn(
                name: "content_size_bytes",
                table: "lessons");

            migrationBuilder.DropColumn(
                name: "content_type",
                table: "lessons");

            migrationBuilder.DropColumn(
                name: "content_url",
                table: "lessons");

            migrationBuilder.DropColumn(
                name: "description",
                table: "lessons");
        }
    }
}
