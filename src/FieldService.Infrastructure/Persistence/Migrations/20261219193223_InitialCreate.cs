using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FieldService.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261219193223_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "jobs",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                site_id = table.Column<Guid>(type: "uuid", nullable: false),
                title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                estimated_duration = table.Column<TimeSpan>(type: "interval", nullable: false),
                requested_window_end = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                requested_window_start = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_jobs", x => x.id);
                table.CheckConstraint("ck_jobs_estimated_duration", "estimated_duration > interval '0'");
                table.CheckConstraint("ck_jobs_requested_window", "requested_window_end > requested_window_start");
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "jobs");
    }
}
