using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VeterinerKlinik.Veri.Migrations
{
    /// <inheritdoc />
    public partial class OrnekVeri : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Klinikler",
                columns: new[] { "Id", "Ad", "Adres", "Telefon" },
                values: new object[,]
                {
                    { 1, "VetKlinik Serdivan", "Kemalpaşa Mah. Üniversite Cad. No: 24, Serdivan / Sakarya", "0264 555 10 20" },
                    { 2, "VetKlinik Adapazarı", "Tığcılar Mah. Atatürk Bulvarı No: 112, Adapazarı / Sakarya", "0264 555 30 40" }
                });

            migrationBuilder.InsertData(
                table: "UzmanlikAlanlari",
                columns: new[] { "Id", "Ad" },
                values: new object[,]
                {
                    { 1, "Küçük hayvan" },
                    { 2, "Egzotik hayvan" },
                    { 3, "Cerrahi" },
                    { 4, "Dermatoloji" }
                });

            migrationBuilder.InsertData(
                table: "CalismaSaatleri",
                columns: new[] { "Id", "AcilisSaati", "Gun", "KapanisSaati", "KlinikId" },
                values: new object[,]
                {
                    { 1, new TimeOnly(9, 0, 0), 1, new TimeOnly(18, 0, 0), 1 },
                    { 2, new TimeOnly(9, 0, 0), 2, new TimeOnly(18, 0, 0), 1 },
                    { 3, new TimeOnly(9, 0, 0), 3, new TimeOnly(18, 0, 0), 1 },
                    { 4, new TimeOnly(9, 0, 0), 4, new TimeOnly(18, 0, 0), 1 },
                    { 5, new TimeOnly(9, 0, 0), 5, new TimeOnly(18, 0, 0), 1 },
                    { 6, new TimeOnly(10, 0, 0), 6, new TimeOnly(14, 0, 0), 1 },
                    { 7, new TimeOnly(8, 30, 0), 1, new TimeOnly(17, 30, 0), 2 },
                    { 8, new TimeOnly(8, 30, 0), 2, new TimeOnly(17, 30, 0), 2 },
                    { 9, new TimeOnly(8, 30, 0), 3, new TimeOnly(17, 30, 0), 2 },
                    { 10, new TimeOnly(8, 30, 0), 4, new TimeOnly(17, 30, 0), 2 },
                    { 11, new TimeOnly(8, 30, 0), 5, new TimeOnly(17, 30, 0), 2 },
                    { 12, new TimeOnly(9, 0, 0), 6, new TimeOnly(13, 0, 0), 2 }
                });

            migrationBuilder.InsertData(
                table: "Hizmetler",
                columns: new[] { "Id", "Ad", "KlinikId", "SureDakika", "Ucret" },
                values: new object[,]
                {
                    { 1, "Genel muayene", 1, 30, 750m },
                    { 2, "Aşı uygulaması", 1, 15, 450m },
                    { 3, "Kısırlaştırma", 1, 120, 6500m },
                    { 4, "Diş temizliği", 1, 60, 2400m },
                    { 5, "Tıraş ve bakım", 1, 60, 1200m },
                    { 6, "Genel muayene", 2, 30, 700m },
                    { 7, "Aşı uygulaması", 2, 15, 400m },
                    { 8, "Kısırlaştırma", 2, 90, 6000m },
                    { 9, "Diş temizliği", 2, 45, 2200m },
                    { 10, "Tıraş ve bakım", 2, 45, 1000m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CalismaSaatleri",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "CalismaSaatleri",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "CalismaSaatleri",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "CalismaSaatleri",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "CalismaSaatleri",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "CalismaSaatleri",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "CalismaSaatleri",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "CalismaSaatleri",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "CalismaSaatleri",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "CalismaSaatleri",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "CalismaSaatleri",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "CalismaSaatleri",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Hizmetler",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Hizmetler",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Hizmetler",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Hizmetler",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Hizmetler",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Hizmetler",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Hizmetler",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Hizmetler",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Hizmetler",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Hizmetler",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "UzmanlikAlanlari",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "UzmanlikAlanlari",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "UzmanlikAlanlari",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "UzmanlikAlanlari",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Klinikler",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Klinikler",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
