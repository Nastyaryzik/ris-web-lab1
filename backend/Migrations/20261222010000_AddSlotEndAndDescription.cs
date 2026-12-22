using backend.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261222010000_AddSlotEndAndDescription")]
public partial class AddSlotEndAndDescription : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Старым слотам назначается длительность 30 минут и пустое описание,
        // чтобы миграция не теряла уже сохранённые записи.
        migrationBuilder.AddColumn<DateTime>(
            name: "ends_at",
            table: "slots",
            type: "timestamp with time zone",
            nullable: false,
            defaultValue: new DateTime(2000, 1, 1, 0, 30, 0, DateTimeKind.Utc));

        migrationBuilder.AddColumn<string>(
            name: "description",
            table: "slots",
            type: "character varying(2000)",
            maxLength: 2000,
            nullable: false,
            defaultValue: "");

        migrationBuilder.Sql("UPDATE slots SET ends_at = starts_at + INTERVAL '30 minutes'");

        migrationBuilder.AddCheckConstraint(
            name: "slots_time_range_check",
            table: "slots",
            sql: "ends_at > starts_at");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint(name: "slots_time_range_check", table: "slots");
        migrationBuilder.DropColumn(name: "ends_at", table: "slots");
        migrationBuilder.DropColumn(name: "description", table: "slots");
    }
}
