using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCV_STUDENT_MARKS_AND_EXAMINATION_ELIGIBILITY_MANAGEMENT_SYSTEM.Migrations
{
    /// <inheritdoc />
    public partial class CreateStudentSubjectTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StudentSubject",
                columns: table => new
                {
                    Student_Subject = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Student_ID = table.Column<int>(type: "int", nullable: false),
                    Subject_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentSubject", x => x.Student_Subject);
                    table.ForeignKey(
                        name: "FK_StudentSubject_STUDENTS_Student_ID",
                        column: x => x.Student_ID,
                        principalTable: "STUDENTS",
                        principalColumn: "STUDENT_ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentSubject_Subject_Subject_ID",
                        column: x => x.Subject_ID,
                        principalTable: "Subject",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StudentSubject_Student_ID",
                table: "StudentSubject",
                column: "Student_ID");

            migrationBuilder.CreateIndex(
                name: "IX_StudentSubject_Subject_ID",
                table: "StudentSubject",
                column: "Subject_ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudentSubject");
        }
    }
}
