using ContactManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Infrastructure;

#nullable disable

namespace ContactManager.Infrastructure.Persistence.Migrations;

[DbContext(typeof(ContactDbContext))]
[Migration("20260720000000_InitialCreate")]
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Contacts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                BirthDate = table.Column<DateOnly>(type: "date", nullable: false),
                Gender = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Contacts", x => x.Id));

        migrationBuilder.CreateIndex(
            name: "IX_Contacts_IsActive",
            table: "Contacts",
            column: "IsActive");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Contacts");
    }
}
