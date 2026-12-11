using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpsPulse.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddIncidentResolvedAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ResolvedAtUtc",
                table: "Incidents",
                type: "datetimeoffset",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResolvedAtUtc",
                table: "Incidents");
        }
    }
}
