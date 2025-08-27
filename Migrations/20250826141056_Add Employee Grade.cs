using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnDemandTest.Migrations
{
    /// <inheritdoc />
    public partial class AddEmployeeGrade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Grade",
                table: "Employee",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Grade",
                table: "Employee");
        }
    }
}
