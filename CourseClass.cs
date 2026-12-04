using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace NCV_STUDENT_MARKS_AND_EXAMINATION_ELIGIBILITY_MANAGEMENT_SYSTEM
{
    public  class CourseClass
    {
        [Key]
        public int Course_ID { get; set; }

        public string Course_Code { get; set; } = string.Empty;

        public string Course_Name { get; set; } = string.Empty;

        public string Course_Level { get; set; } = string.Empty;

        public ICollection<SubjectClass> Subject { get; set; } = new List<SubjectClass>();

    }
}
