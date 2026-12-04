using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CookingCourseAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddCourseProgressForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompletedCourseVideos_CourseProgresses_CourseProgressId",
                table: "CompletedCourseVideos");

            migrationBuilder.DropIndex(
                name: "IX_CompletedCourseVideos_CourseProgressId",
                table: "CompletedCourseVideos");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "CourseProgresses",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_CourseProgresses_CourseId",
                table: "CourseProgresses",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseProgresses_UserId_CourseId",
                table: "CourseProgresses",
                columns: new[] { "UserId", "CourseId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CompletedCourseVideos_CourseProgressId_CourseVideoId",
                table: "CompletedCourseVideos",
                columns: new[] { "CourseProgressId", "CourseVideoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CompletedCourseVideos_CourseVideoId",
                table: "CompletedCourseVideos",
                column: "CourseVideoId");

            migrationBuilder.AddForeignKey(
                name: "FK_CompletedCourseVideos_CourseProgresses_CourseProgressId",
                table: "CompletedCourseVideos",
                column: "CourseProgressId",
                principalTable: "CourseProgresses",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CompletedCourseVideos_CourseVideos_CourseVideoId",
                table: "CompletedCourseVideos",
                column: "CourseVideoId",
                principalTable: "CourseVideos",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CourseProgresses_Courses_CourseId",
                table: "CourseProgresses",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CourseProgresses_Users_UserId",
                table: "CourseProgresses",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompletedCourseVideos_CourseProgresses_CourseProgressId",
                table: "CompletedCourseVideos");

            migrationBuilder.DropForeignKey(
                name: "FK_CompletedCourseVideos_CourseVideos_CourseVideoId",
                table: "CompletedCourseVideos");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseProgresses_Courses_CourseId",
                table: "CourseProgresses");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseProgresses_Users_UserId",
                table: "CourseProgresses");

            migrationBuilder.DropIndex(
                name: "IX_CourseProgresses_CourseId",
                table: "CourseProgresses");

            migrationBuilder.DropIndex(
                name: "IX_CourseProgresses_UserId_CourseId",
                table: "CourseProgresses");

            migrationBuilder.DropIndex(
                name: "IX_CompletedCourseVideos_CourseProgressId_CourseVideoId",
                table: "CompletedCourseVideos");

            migrationBuilder.DropIndex(
                name: "IX_CompletedCourseVideos_CourseVideoId",
                table: "CompletedCourseVideos");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "CourseProgresses",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_CompletedCourseVideos_CourseProgressId",
                table: "CompletedCourseVideos",
                column: "CourseProgressId");

            migrationBuilder.AddForeignKey(
                name: "FK_CompletedCourseVideos_CourseProgresses_CourseProgressId",
                table: "CompletedCourseVideos",
                column: "CourseProgressId",
                principalTable: "CourseProgresses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
