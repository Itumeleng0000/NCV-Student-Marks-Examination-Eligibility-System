using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace NCV_STUDENT_MARKS_AND_EXAMINATION_ELIGIBILITY_MANAGEMENT_SYSTEM
{
    public  class StudentMarks
    {
        [Key]
        public int Student_Mark_ID { get; set; }
       //fk
        public int Student_Subject {  get; set; }
        public StudentSubject? StudentSubjectDetails { get; set; }
        public string Assessment_Name { get; set; }=string .Empty;

        public double Mark_Obtained { get; set; }
        public double Total_Marks {  get; set; }
        public double Percentage { get; set; }
        public string Eligiblility_Status { get; set; } =string .Empty;

    }
}
