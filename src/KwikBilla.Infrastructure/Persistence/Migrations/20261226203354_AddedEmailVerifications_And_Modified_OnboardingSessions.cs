using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KwikBilla.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddedEmailVerifications_And_Modified_OnboardingSessions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AccountName",
                schema: "kwikbilla_v1",
                table: "OnboardingSessions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AccountNumber",
                schema: "kwikbilla_v1",
                table: "OnboardingSessions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BankCode",
                schema: "kwikbilla_v1",
                table: "OnboardingSessions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BusinessName",
                schema: "kwikbilla_v1",
                table: "OnboardingSessions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "kwikbilla_v1",
                table: "OnboardingSessions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                schema: "kwikbilla_v1",
                table: "OnboardingSessions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                schema: "kwikbilla_v1",
                table: "OnboardingSessions",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EmailVerifications",
                schema: "kwikbilla_v1",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ConversationId = table.Column<Guid>(type: "uuid", nullable: false),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    CodeHash = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Attempts = table.Column<int>(type: "integer", nullable: false),
                    VerifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailVerifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmailVerifications_Conversations_ConversationId",
                        column: x => x.ConversationId,
                        principalSchema: "kwikbilla_v1",
                        principalTable: "Conversations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmailVerifications_ConversationId",
                schema: "kwikbilla_v1",
                table: "EmailVerifications",
                column: "ConversationId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmailVerifications",
                schema: "kwikbilla_v1");

            migrationBuilder.DropColumn(
                name: "AccountName",
                schema: "kwikbilla_v1",
                table: "OnboardingSessions");

            migrationBuilder.DropColumn(
                name: "AccountNumber",
                schema: "kwikbilla_v1",
                table: "OnboardingSessions");

            migrationBuilder.DropColumn(
                name: "BankCode",
                schema: "kwikbilla_v1",
                table: "OnboardingSessions");

            migrationBuilder.DropColumn(
                name: "BusinessName",
                schema: "kwikbilla_v1",
                table: "OnboardingSessions");

            migrationBuilder.DropColumn(
                name: "Email",
                schema: "kwikbilla_v1",
                table: "OnboardingSessions");

            migrationBuilder.DropColumn(
                name: "FirstName",
                schema: "kwikbilla_v1",
                table: "OnboardingSessions");

            migrationBuilder.DropColumn(
                name: "LastName",
                schema: "kwikbilla_v1",
                table: "OnboardingSessions");
        }
    }
}
