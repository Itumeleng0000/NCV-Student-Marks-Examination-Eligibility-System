using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace NCV_STUDENT_MARKS_AND_EXAMINATION_ELIGIBILITY_MANAGEMENT_SYSTEM
{
    public partial class MAIN_DASHBOARD : Form
    {
        public MAIN_DASHBOARD()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        /*===== theres buttons here open their appropriate forms ====*/

        private void button1_Click(object sender, EventArgs e)
        {
            //to open form 1 which is for student registration
            Form1 frm = new Form1();

            frm.FormClosed += (s, args) => this.Show();

            this.Hide();
            frm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CourseManagement form = new CourseManagement();

            form.FormClosed += (s, args) => this.Show();

            this.Hide();
            form.Show();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            //to open subject management form 
            SubjectManagement formSub = new SubjectManagement();

            formSub.FormClosed += (s, args) => this.Show();

            this.Hide();
            formSub.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            StudentSubjectForm fromStud = new StudentSubjectForm();

            fromStud.FormClosed += (s, args) => this.Show();

            this.Hide();
            fromStud.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            StudentMarksForm frmStud = new StudentMarksForm();

            frmStud.FormClosed += (s, args) => this.Show();

            this.Hide();
            frmStud.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ExamReport Ex = new ExamReport();

            Ex.FormClosed += (s, args) => this.Show();

            this .Hide ();
            Ex .Show ();
        }
    }
}
