using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NZWalks.API.Migrations
{
    /// <inheritdoc />
    public partial class SeeddataforDifficultiesandRegions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RegioId",
                table: "Walks");

            migrationBuilder.InsertData(
                table: "Difficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("8661cd8a-67d6-44d4-b09e-fdcff4af2a21"), "Easy" },
                    { new Guid("d73a0c4e-a7ca-44ff-be01-3725db67a317"), "Hard" },
                    { new Guid("f296144e-6d55-4e74-9b14-3772b2e4ad80"), "Medium" }
                });

            migrationBuilder.InsertData(
                table: "Regions",
                columns: new[] { "Id", "Code", "Name", "RegionImageUrl" },
                values: new object[,]
                {
                    { new Guid("36d66fdd-90df-44c3-8a0f-cfd1b7bb732c"), "CHC", "Christchurch", "https://upload.wikimedia.org/wikipedia/commons/thumb/f/f3/Christchurch_Town_Hall_of_the_Performing_Arts%2C_New_Zealand.jpg/640px-Christchurch_Town_Hall_of_the_Performing_Arts%2C_New_Zealand.jpg" },
                    { new Guid("6db0a588-97d4-499d-aeeb-2c30e20babad"), "AKL", "Auckland", "https://upload.wikimedia.org/wikipedia/commons/thumb/1/1d/Auckland_High_Court.jpg/640px-Auckland_High_Court.jpg" },
                    { new Guid("7f29472b-cac8-48ae-aa8c-4d0b34410ca8"), "NTL", "Northland", "https://upload.wikimedia.org/wikipedia/commons/thumb/5/50/Northland_hills.jpg/640px-Northland_hills.jpg" },
                    { new Guid("d2693f6b-55cf-450d-8155-9eb15fb9a992"), "CANT", "Canterbury", "https://upload.wikimedia.org/wikipedia/commons/thumb/a/a4/River_Stour_in_Canterbury%2C_England_-_May_08.jpg/640px-River_Stour_in_Canterbury%2C_England_-_May_08.jpg" },
                    { new Guid("f45d1221-0bee-4772-896e-f700012e9866"), "WLG", "Wellington", "https://upload.wikimedia.org/wikipedia/commons/thumb/f/f6/Parliament_House%2C_Wellington%2C_New_Zealand_%282010%29.jpg/640px-Parliament_House%2C_Wellington%2C_New_Zealand_%282010%29.jpg" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("8661cd8a-67d6-44d4-b09e-fdcff4af2a21"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("d73a0c4e-a7ca-44ff-be01-3725db67a317"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("f296144e-6d55-4e74-9b14-3772b2e4ad80"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("36d66fdd-90df-44c3-8a0f-cfd1b7bb732c"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("6db0a588-97d4-499d-aeeb-2c30e20babad"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("7f29472b-cac8-48ae-aa8c-4d0b34410ca8"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("d2693f6b-55cf-450d-8155-9eb15fb9a992"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("f45d1221-0bee-4772-896e-f700012e9866"));

            migrationBuilder.AddColumn<Guid>(
                name: "RegioId",
                table: "Walks",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }
    }
}
