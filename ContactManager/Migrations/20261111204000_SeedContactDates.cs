using ContactManager.Models;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContactManager.Migrations
{
    [DbContext(typeof(ContactContext))]
    [Migration("20261111204000_SeedContactDates")]
    public partial class SeedContactDates : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE Contacts SET DateAdded = '2022-09-27T14:30:00' WHERE ContactId = 1 AND DateAdded = '0001-01-01T00:00:00'");
            migrationBuilder.Sql("UPDATE Contacts SET DateAdded = '2022-09-27T13:20:00' WHERE ContactId = 2 AND DateAdded = '0001-01-01T00:00:00'");
            migrationBuilder.Sql("UPDATE Contacts SET DateAdded = '2022-09-27T15:45:00' WHERE ContactId = 3 AND DateAdded = '0001-01-01T00:00:00'");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE Contacts SET DateAdded = '0001-01-01T00:00:00' WHERE ContactId = 1 AND DateAdded = '2022-09-27T14:30:00'");
            migrationBuilder.Sql("UPDATE Contacts SET DateAdded = '0001-01-01T00:00:00' WHERE ContactId = 2 AND DateAdded = '2022-09-27T13:20:00'");
            migrationBuilder.Sql("UPDATE Contacts SET DateAdded = '0001-01-01T00:00:00' WHERE ContactId = 3 AND DateAdded = '2022-09-27T15:45:00'");
        }
    }
}
