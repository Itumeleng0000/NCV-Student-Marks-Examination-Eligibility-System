using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace NCV_STUDENT_MARKS_AND_EXAMINATION_ELIGIBILITY_MANAGEMENT_SYSTEM
{
    public  class STUDENT
    {
        [Key]
        public int STUDENT_ID { get; set; }
        public string STUDENT_NUMBER { get; set; } = string.Empty;
        public string STUDENT_NAME { get; set; } = string.Empty;

        public string STUDENT_SURNAME  { get; set; } = string.Empty;

        public string STUDENT_GENDER { get; set; } = string.Empty;

        public DateTime DATE_OF_BIRTH { get; set; }

        public string STUDENT_CONTACT_NUMBER { get; set; } = string.Empty;
    }
}
