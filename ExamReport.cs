using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;

namespace NCV_STUDENT_MARKS_AND_EXAMINATION_ELIGIBILITY_MANAGEMENT_SYSTEM
{
    public partial class ExamReport : Form
    {
        public ExamReport()
        {
            InitializeComponent();
        }

        //sub procedure to load examination eligibility report
        public void LoadData()
        {
            //getting selected eligibility status
            string status = comboBox1.Text;

            using (AppDBContext ctx = new AppDBContext())
            {
                var records = (from marks in ctx.StudentMarks

                               join ss in ctx.StudentSubject
                               on marks.Student_Subject equals ss.Student_Subject

                               join st in ctx.STUDENTS
                               on ss.Student_ID equals st.STUDENT_ID

                               join sub in ctx.Subject
                               on ss.Subject_ID equals sub.SubjectId

                               join course in ctx.Courses
                               on sub.Course_ID equals course.Course_ID

                               //filtering students according to eligibility
                               where status == "ALL STUDENTS" ||
                                     marks.Eligiblility_Status == status

                               select new
                               {
                                   st.STUDENT_NUMBER,
                                   st.STUDENT_NAME,
                                   st.STUDENT_SURNAME,

                                   course.Course_Name,
                                   course.Course_Level,

                                   sub.Subject_Name,

                                   marks.Assessment_Name,
                                   marks.Mark_Obtained,
                                   marks.Total_Marks,
                                   marks.Percentage,
                                   marks.Eligiblility_Status

                               }).ToList();

                dataGridView1.DataSource = records;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //to go back to main form (dashboard)
            MAIN_DASHBOARD MAINDASH = new MAIN_DASHBOARD();

            MAINDASH.FormClosed += (s, args) => this.Show();

            this.Hide();
            MAINDASH.Show();
        }

        private void ExamReport_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();

            comboBox1.Items.Add("ALL STUDENTS");
            comboBox1.Items.Add("ELIGIBLE");
            comboBox1.Items.Add("NOT ELIGIBLE");

            comboBox1.SelectedIndex = 0;

            LoadData();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadData();

            MessageBox.Show ("REPORT HAS BEEN REFRESHED SUCCESSFULLY!","REFRESHED",MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
