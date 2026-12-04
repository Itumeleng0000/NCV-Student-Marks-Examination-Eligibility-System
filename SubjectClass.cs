using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace NCV_STUDENT_MARKS_AND_EXAMINATION_ELIGIBILITY_MANAGEMENT_SYSTEM
{
    public class SubjectClass
    {
        [Key]
        public int SubjectId { get; set; }

        public string Subject_Code { get; set; } = string.Empty;

        public string Subject_Name { get; set; } = string.Empty;

        // Foreign key
        public int Course_ID { get; set; }

        // Navigation property
        public CourseClass? Course { get; set; }

    }
}
