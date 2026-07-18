using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bakabase.InsideWorld.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddBangumiReservedProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AirDate",
                table: "ReservedPropertyValues",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "BangumiSubjectId",
                table: "ReservedPropertyValues",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BangumiSubjectType",
                table: "ReservedPropertyValues",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "EpisodeCount",
                table: "ReservedPropertyValues",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AirDate",
                table: "ReservedPropertyValues");

            migrationBuilder.DropColumn(
                name: "BangumiSubjectId",
                table: "ReservedPropertyValues");

            migrationBuilder.DropColumn(
                name: "BangumiSubjectType",
                table: "ReservedPropertyValues");

            migrationBuilder.DropColumn(
                name: "EpisodeCount",
                table: "ReservedPropertyValues");
        }
    }
}
