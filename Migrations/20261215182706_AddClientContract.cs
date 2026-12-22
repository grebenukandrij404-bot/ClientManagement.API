using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientManagement.API.Migrations;

public partial class _20261215182706_AddClientContract : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "ContractFileName",
            table: "Clients",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ContractOriginalName",
            table: "Clients",
            type: "nvarchar(max)",
            nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ContractFileName",
            table: "Clients");

        migrationBuilder.DropColumn(
            name: "ContractOriginalName",
            table: "Clients");
    }
}
