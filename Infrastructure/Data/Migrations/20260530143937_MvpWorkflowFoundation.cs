using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class MvpWorkflowFoundation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Resume_CandidateId",
                table: "Resume");

            migrationBuilder.DropIndex(
                name: "IX_JobOfferSkill_JobOfferId",
                table: "JobOfferSkill");

            migrationBuilder.DropIndex(
                name: "IX_JobOffer_RecruiterId",
                table: "JobOffer");

            migrationBuilder.DropIndex(
                name: "IX_JobApplication_CandidateId",
                table: "JobApplication");

            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "Resume",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "application/pdf");

            migrationBuilder.AddColumn<long>(
                name: "FileSizeBytes",
                table: "Resume",
                type: "bigint",
                nullable: false,
                defaultValue: 1L);

            migrationBuilder.AddColumn<decimal>(
                name: "AverageRating",
                table: "Recruiter",
                type: "decimal(4,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProfilePhotoPath",
                table: "Recruiter",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RatingCount",
                table: "Recruiter",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "WorkMode",
                table: "JobOffer",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<DateTime>(
                name: "CvViewedAt",
                table: "JobApplication",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastRecruiterActionAt",
                table: "JobApplication",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "JobApplication",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Applied");

            migrationBuilder.AddColumn<DateTime>(
                name: "StatusChangedAt",
                table: "JobApplication",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.CreateTable(
                name: "ApplicationStatusHistory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JobApplicationId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsSystemChange = table.Column<bool>(type: "bit", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PublicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationStatusHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApplicationStatusHistory_JobApplication_JobApplicationId",
                        column: x => x.JobApplicationId,
                        principalTable: "JobApplication",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Notification",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    JobApplicationId = table.Column<int>(type: "int", nullable: true),
                    Type = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    ReadAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PublicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notification_JobApplication_JobApplicationId",
                        column: x => x.JobApplicationId,
                        principalTable: "JobApplication",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Notification_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RecruiterFollow",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CandidateId = table.Column<int>(type: "int", nullable: false),
                    RecruiterId = table.Column<int>(type: "int", nullable: false),
                    FollowedAt = table.Column<DateOnly>(type: "date", nullable: false),
                    PublicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecruiterFollow", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecruiterFollow_Candidate_CandidateId",
                        column: x => x.CandidateId,
                        principalTable: "Candidate",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RecruiterFollow_Recruiter_RecruiterId",
                        column: x => x.RecruiterId,
                        principalTable: "Recruiter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RecruiterRating",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CandidateId = table.Column<int>(type: "int", nullable: false),
                    RecruiterId = table.Column<int>(type: "int", nullable: false),
                    JobApplicationId = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RatedAt = table.Column<DateOnly>(type: "date", nullable: false),
                    PublicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecruiterRating", x => x.Id);
                    table.CheckConstraint("CK_RecruiterRating_Score", "[Score] BETWEEN 1 AND 10");
                    table.ForeignKey(
                        name: "FK_RecruiterRating_Candidate_CandidateId",
                        column: x => x.CandidateId,
                        principalTable: "Candidate",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RecruiterRating_JobApplication_JobApplicationId",
                        column: x => x.JobApplicationId,
                        principalTable: "JobApplication",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RecruiterRating_Recruiter_RecruiterId",
                        column: x => x.RecruiterId,
                        principalTable: "Recruiter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Skill_Name",
                table: "Skill",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Resume_CandidateId_IsPreferred",
                table: "Resume",
                columns: new[] { "CandidateId", "IsPreferred" },
                unique: true,
                filter: "[IsPreferred] = 1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Resume_FileSizeBytes",
                table: "Resume",
                sql: "[FileSizeBytes] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Resume_PdfOnly",
                table: "Resume",
                sql: "[ContentType] = 'application/pdf'");

            migrationBuilder.CreateIndex(
                name: "IX_JobOfferSkill_JobOfferId_SkillId",
                table: "JobOfferSkill",
                columns: new[] { "JobOfferId", "SkillId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobOffer_RecruiterId_EndDate",
                table: "JobOffer",
                columns: new[] { "RecruiterId", "EndDate" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_JobOffer_DateRange",
                table: "JobOffer",
                sql: "[StartDate] <= [EndDate]");

            migrationBuilder.CreateIndex(
                name: "IX_JobApplication_CandidateId_JobOfferId",
                table: "JobApplication",
                columns: new[] { "CandidateId", "JobOfferId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobApplication_Status_StatusChangedAt",
                table: "JobApplication",
                columns: new[] { "Status", "StatusChangedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationStatusHistory_JobApplicationId_ChangedAt",
                table: "ApplicationStatusHistory",
                columns: new[] { "JobApplicationId", "ChangedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Notification_JobApplicationId",
                table: "Notification",
                column: "JobApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_Notification_UserId_IsRead_Created",
                table: "Notification",
                columns: new[] { "UserId", "IsRead", "Created" });

            migrationBuilder.CreateIndex(
                name: "IX_RecruiterFollow_CandidateId_RecruiterId",
                table: "RecruiterFollow",
                columns: new[] { "CandidateId", "RecruiterId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RecruiterFollow_RecruiterId",
                table: "RecruiterFollow",
                column: "RecruiterId");

            migrationBuilder.CreateIndex(
                name: "IX_RecruiterRating_CandidateId_RecruiterId_JobApplicationId",
                table: "RecruiterRating",
                columns: new[] { "CandidateId", "RecruiterId", "JobApplicationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RecruiterRating_JobApplicationId",
                table: "RecruiterRating",
                column: "JobApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_RecruiterRating_RecruiterId",
                table: "RecruiterRating",
                column: "RecruiterId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApplicationStatusHistory");

            migrationBuilder.DropTable(
                name: "Notification");

            migrationBuilder.DropTable(
                name: "RecruiterFollow");

            migrationBuilder.DropTable(
                name: "RecruiterRating");

            migrationBuilder.DropIndex(
                name: "IX_Skill_Name",
                table: "Skill");

            migrationBuilder.DropIndex(
                name: "IX_Resume_CandidateId_IsPreferred",
                table: "Resume");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Resume_FileSizeBytes",
                table: "Resume");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Resume_PdfOnly",
                table: "Resume");

            migrationBuilder.DropIndex(
                name: "IX_JobOfferSkill_JobOfferId_SkillId",
                table: "JobOfferSkill");

            migrationBuilder.DropIndex(
                name: "IX_JobOffer_RecruiterId_EndDate",
                table: "JobOffer");

            migrationBuilder.DropCheckConstraint(
                name: "CK_JobOffer_DateRange",
                table: "JobOffer");

            migrationBuilder.DropIndex(
                name: "IX_JobApplication_CandidateId_JobOfferId",
                table: "JobApplication");

            migrationBuilder.DropIndex(
                name: "IX_JobApplication_Status_StatusChangedAt",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "Resume");

            migrationBuilder.DropColumn(
                name: "FileSizeBytes",
                table: "Resume");

            migrationBuilder.DropColumn(
                name: "AverageRating",
                table: "Recruiter");

            migrationBuilder.DropColumn(
                name: "ProfilePhotoPath",
                table: "Recruiter");

            migrationBuilder.DropColumn(
                name: "RatingCount",
                table: "Recruiter");

            migrationBuilder.DropColumn(
                name: "CvViewedAt",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "LastRecruiterActionAt",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "StatusChangedAt",
                table: "JobApplication");

            migrationBuilder.AlterColumn<string>(
                name: "WorkMode",
                table: "JobOffer",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.CreateIndex(
                name: "IX_Resume_CandidateId",
                table: "Resume",
                column: "CandidateId");

            migrationBuilder.CreateIndex(
                name: "IX_JobOfferSkill_JobOfferId",
                table: "JobOfferSkill",
                column: "JobOfferId");

            migrationBuilder.CreateIndex(
                name: "IX_JobOffer_RecruiterId",
                table: "JobOffer",
                column: "RecruiterId");

            migrationBuilder.CreateIndex(
                name: "IX_JobApplication_CandidateId",
                table: "JobApplication",
                column: "CandidateId");
        }
    }
}
