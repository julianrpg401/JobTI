using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AlignCascadePaths : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RecruiterFollow_Recruiter_RecruiterId",
                table: "RecruiterFollow");

            migrationBuilder.DropForeignKey(
                name: "FK_RecruiterRating_Recruiter_RecruiterId",
                table: "RecruiterRating");

            migrationBuilder.AddForeignKey(
                name: "FK_RecruiterFollow_Recruiter_RecruiterId",
                table: "RecruiterFollow",
                column: "RecruiterId",
                principalTable: "Recruiter",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RecruiterRating_Recruiter_RecruiterId",
                table: "RecruiterRating",
                column: "RecruiterId",
                principalTable: "Recruiter",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RecruiterFollow_Recruiter_RecruiterId",
                table: "RecruiterFollow");

            migrationBuilder.DropForeignKey(
                name: "FK_RecruiterRating_Recruiter_RecruiterId",
                table: "RecruiterRating");

            migrationBuilder.AddForeignKey(
                name: "FK_RecruiterFollow_Recruiter_RecruiterId",
                table: "RecruiterFollow",
                column: "RecruiterId",
                principalTable: "Recruiter",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RecruiterRating_Recruiter_RecruiterId",
                table: "RecruiterRating",
                column: "RecruiterId",
                principalTable: "Recruiter",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
