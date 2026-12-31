using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PaStudy.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueAttemptsAndIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Duplicates would break the unique indexes. The oldest row is the one the application has been using.
            migrationBuilder.Sql("""
                WITH attempts AS (
                    SELECT Status, ROW_NUMBER() OVER (PARTITION BY UserId, QuizId ORDER BY Id) AS Number
                    FROM QuizAttempt
                    WHERE Status = N'InProgress')
                UPDATE attempts SET Status = N'Expired' WHERE Number > 1;

                WITH answers AS (
                    SELECT ROW_NUMBER() OVER (PARTITION BY QuizAttemptId, QuestionId ORDER BY Id) AS Number
                    FROM QuizAttemptAnswer)
                DELETE FROM answers WHERE Number > 1;
                """);

            migrationBuilder.DropIndex(
                name: "IX_QuizAttemptAnswer_QuizAttemptId",
                table: "QuizAttemptAnswer");

            migrationBuilder.DropIndex(
                name: "IX_Notification_Recipient_IsRead",
                table: "Notification");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "QuizAttempt",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_QuizAttemptAnswer_QuizAttemptId_QuestionId",
                table: "QuizAttemptAnswer",
                columns: new[] { "QuizAttemptId", "QuestionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QuizAttempt_InProgress",
                table: "QuizAttempt",
                columns: new[] { "UserId", "QuizId" },
                unique: true,
                filter: "[Status] = 'InProgress'");

            migrationBuilder.CreateIndex(
                name: "IX_QuizAttempt_UserId_QuizId",
                table: "QuizAttempt",
                columns: new[] { "UserId", "QuizId" })
                .Annotation("SqlServer:Include", new[] { "Status", "TotalScore", "SubmittedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Notification_Recipient_Id",
                table: "Notification",
                columns: new[] { "RecipientUserId", "Id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_QuizAttemptAnswer_QuizAttemptId_QuestionId",
                table: "QuizAttemptAnswer");

            migrationBuilder.DropIndex(
                name: "IX_QuizAttempt_InProgress",
                table: "QuizAttempt");

            migrationBuilder.DropIndex(
                name: "IX_QuizAttempt_UserId_QuizId",
                table: "QuizAttempt");

            migrationBuilder.DropIndex(
                name: "IX_Notification_Recipient_Id",
                table: "Notification");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "QuizAttempt",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450);

            migrationBuilder.CreateIndex(
                name: "IX_QuizAttemptAnswer_QuizAttemptId",
                table: "QuizAttemptAnswer",
                column: "QuizAttemptId");

            migrationBuilder.CreateIndex(
                name: "IX_Notification_Recipient_IsRead",
                table: "Notification",
                columns: new[] { "RecipientUserId", "IsRead" },
                filter: "[RecipientUserId] IS NOT NULL");
        }
    }
}
