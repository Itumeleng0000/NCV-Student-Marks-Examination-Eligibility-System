using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCV_STUDENT_MARKS_AND_EXAMINATION_ELIGIBILITY_MANAGEMENT_SYSTEM.Migrations
{
    /// <inheritdoc />
    public partial class CreateStudentMarksTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StudentMarks",
                columns: table => new
                {
                    Student_Mark_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Student_Subject = table.Column<int>(type: "int", nullable: false),
                    Assessment_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mark_Obtained = table.Column<double>(type: "float", nullable: false),
                    Total_Marks = table.Column<double>(type: "float", nullable: false),
                    Percentage = table.Column<double>(type: "float", nullable: false),
                    Eligiblility_Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentMarks", x => x.Student_Mark_ID);
                    table.ForeignKey(
                        name: "FK_StudentMarks_StudentSubject_Student_Subject",
                        column: x => x.Student_Subject,
                        principalTable: "StudentSubject",
                        principalColumn: "Student_Subject",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StudentMarks_Student_Subject",
                table: "StudentMarks",
                column: "Student_Subject");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudentMarks");
        }
    }
}
