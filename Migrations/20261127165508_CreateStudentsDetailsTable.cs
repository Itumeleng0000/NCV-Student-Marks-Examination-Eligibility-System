using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCV_STUDENT_MARKS_AND_EXAMINATION_ELIGIBILITY_MANAGEMENT_SYSTEM.Migrations
{
    /// <inheritdoc />
    public partial class CreateStudentsDetailsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "STUDENTS",
                columns: table => new
                {
                    STUDENT_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    STUDENT_NUMBER = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    STUDENT_NAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    STUDENT_SURNAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    STUDENT_GENDER = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DATE_OF_BIRTH = table.Column<DateTime>(type: "datetime2", nullable: false),
                    STUDENT_CONTACT_NUMBER = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_STUDENTS", x => x.STUDENT_ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "STUDENTS");
        }
    }
}
