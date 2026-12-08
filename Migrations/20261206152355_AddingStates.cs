using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace todo.Migrations;

/// <inheritdoc />
public partial class _20261206152355_AddingStates : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "States",
            table: "Todos",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "States",
            table: "Todos");
    }
}
