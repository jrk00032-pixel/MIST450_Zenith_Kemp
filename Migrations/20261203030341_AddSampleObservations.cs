using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Zenith.Migrations
{
    /// <inheritdoc />
    public partial class AddSampleObservations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Observations",
                columns: new[] { "ObservationId", "City", "Description", "Name", "ObservationDate", "ObservationType", "State" },
                values: new object[,]
                {
                    { 101, "Morgantown", "Observe Jupiter and its largest moons.", "Jupiter Observation", new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Planetary", "WV" },
                    { 102, "Charleston", "Observe the Orion Nebula using a telescope.", "Orion Nebula", new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Deep Space", "WV" },
                    { 103, "Pittsburgh", "Watch for meteors away from city lights.", "Geminid Meteor Shower", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Meteor Shower", "PA" },
                    { 104, "Denver", "Capture detailed photographs of the lunar surface.", "Moon Photography", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Astrophotography", "CO" },
                    { 105, "Flagstaff", "Observe the Andromeda Galaxy under dark skies.", "Andromeda Galaxy", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Deep Space", "AZ" },
                    { 106, "Phoenix", "Attempt to observe Saturn and its rings.", "Saturn Observation", new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Planetary", "AZ" },
                    { 107, "Seattle", "Identify prominent winter constellations.", "Winter Constellations", new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stargazing", "WA" },
                    { 108, "Salt Lake City", "Capture wide-angle photographs of the night sky.", "Night Sky Photography", new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Astrophotography", "UT" },
                    { 109, "Albuquerque", "Observe the Seven Sisters star cluster.", "Pleiades Star Cluster", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Deep Space", "NM" },
                    { 110, "Morgantown", "Practice identifying stars and constellations.", "Beginner Stargazing", new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stargazing", "WV" },
                    { 111, "Miami", "Identify lunar craters and surface features.", "Lunar Surface Study", new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lunar", "FL" },
                    { 112, "Charleston", "Practice telescope alignment and focusing.", "Telescope Practice Session", new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stargazing", "WV" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Observations",
                keyColumn: "ObservationId",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Observations",
                keyColumn: "ObservationId",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Observations",
                keyColumn: "ObservationId",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Observations",
                keyColumn: "ObservationId",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Observations",
                keyColumn: "ObservationId",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Observations",
                keyColumn: "ObservationId",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Observations",
                keyColumn: "ObservationId",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Observations",
                keyColumn: "ObservationId",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Observations",
                keyColumn: "ObservationId",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Observations",
                keyColumn: "ObservationId",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Observations",
                keyColumn: "ObservationId",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Observations",
                keyColumn: "ObservationId",
                keyValue: 112);
        }
    }
}
