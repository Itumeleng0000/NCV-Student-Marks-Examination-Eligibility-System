using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace NCV_STUDENT_MARKS_AND_EXAMINATION_ELIGIBILITY_MANAGEMENT_SYSTEM
{
    public  class StudentSubject
    {
        [Key]
        public int Student_Subject {  get; set; }

        //studentid fk
        public int Student_ID { get; set; }

        //subject fk
        public int Subject_ID { get; set; }

        //RELATIONSHIP 
        public STUDENT? Student {  get; set; }

        public SubjectClass? Subject { get; set; }
    }
}
