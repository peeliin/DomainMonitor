using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DomainMonitor.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddStartDates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DomainRegistrationDate",
                table: "MonitoredDomains",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SslStartDate",
                table: "MonitoredDomains",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DomainRegistrationDate",
                table: "MonitoredDomains");

            migrationBuilder.DropColumn(
                name: "SslStartDate",
                table: "MonitoredDomains");
        }
    }
}
