using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace NCV_STUDENT_MARKS_AND_EXAMINATION_ELIGIBILITY_MANAGEMENT_SYSTEM
{
    public partial class StudentMarksForm : Form
    {
        //used when updating/deleting
        int selectedStudentMarksId = 0;
        public StudentMarksForm()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        //sub procedure to calculate percentage and eligibility
        public void CalculateResults()
        {
            double mark = Convert.ToDouble(numericUpDown1.Value);
            double total = Convert.ToDouble(numericUpDown2.Value);

            if (total <= 0)
            {
                label9.Text = "0%";
                label10.Text = "NOT CALCULATED";
                return;
            }

            double percentage = (mark / total) * 100;

            label9.Text = percentage.ToString("0.00") + "%";

            if (percentage >= 50)
            {
                label10.Text = "ELIGIBLE";
            }
            else
            {
                label10.Text = "NOT ELIGIBLE";
            }
        }

        //sub procedure to load student marks into datagridview
        public void LoadData()
        {
            using (AppDBContext ctx = new AppDBContext())
            {
                var records = (from marks in ctx.StudentMarks

                               join ss in ctx.StudentSubject
                               on marks.Student_Subject equals ss.Student_Subject

                               join st in ctx.STUDENTS
                               on ss.Student_ID equals st.STUDENT_ID

                               join sub in ctx.Subject
                               on ss.Subject_ID equals sub.SubjectId

                               select new
                               {
                                   marks.Student_Mark_ID,
                                   marks.Student_Subject,

                                   StudentName = st.STUDENT_NAME + " " + st.STUDENT_SURNAME,

                                   SubjectName = sub.Subject_Name,

                                   marks.Assessment_Name,
                                   marks.Mark_Obtained,
                                   marks.Total_Marks,
                                   marks.Percentage,
                                   marks.Eligiblility_Status
                               }).ToList();

                dataGridView1.DataSource = records;
            }
        }

        //sub procedure to load registered students and subjects
        public void LoadStudentsSubjects()
        {
            using (AppDBContext ctx = new AppDBContext())
            {
                var registrations = (from ss in ctx.StudentSubject

                                     join st in ctx.STUDENTS
                                     on ss.Student_ID equals st.STUDENT_ID

                                     join sub in ctx.Subject
                                     on ss.Subject_ID equals sub.SubjectId

                                     select new
                                     {
                                         ss.Student_Subject,

                                         StudentDetails = st.STUDENT_NAME + " " +
                                                          st.STUDENT_SURNAME + " - " +
                                                          sub.Subject_Name + " (" +
                                                          sub.Subject_Code + ")"
                                     }).ToList();

                comboBox1.DataSource = registrations;
                comboBox1.DisplayMember = "StudentDetails";
                comboBox1.ValueMember = "Student_Subject";

                comboBox1.SelectedIndex = -1;
            }
        }

        //sub procedure to add student marks
        public void AddingStudentMarks()
        {
            /*VALIDATION OF INPUTS*/

            //check student and subject
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("PLEASE SELECT A STUDENT AND SUBJECT", "REGISTRATION REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.DroppedDown = true;
                return;
            }

            //check assessment name
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("PLEASE ENTER ASSESSMENT NAME", "ASSESSMENT REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            //check total marks
            if (numericUpDown2.Value <= 0)
            {
                MessageBox.Show("TOTAL MARKS MUST BE GREATER THAN ZERO");
                numericUpDown2.Focus();
                return;
            }

            //check mark obtained
            if (numericUpDown1.Value > numericUpDown2.Value)
            {
                MessageBox.Show("MARK OBTAINED CANNOT BE GREATER THAN TOTAL MARKS");
                numericUpDown1.Focus();
                return;
            }

            try
            {
                //calculate percentage and eligibility
                CalculateResults();

                using (AppDBContext ctx = new AppDBContext())
                {
                    StudentMarks marks = new StudentMarks();

                    marks.Student_Subject = Convert.ToInt32(comboBox1.SelectedValue);

                    marks.Assessment_Name = textBox1.Text.Trim();

                    marks.Mark_Obtained = Convert.ToDouble(numericUpDown1.Value);

                    marks.Total_Marks = Convert.ToDouble(numericUpDown2.Value);

                    marks.Percentage = (marks.Mark_Obtained / marks.Total_Marks) * 100;

                    marks.Eligiblility_Status = marks.Percentage >= 50
                        ? "ELIGIBLE"
                        : "NOT ELIGIBLE";

                    ctx.StudentMarks.Add(marks);

                    ctx.SaveChanges();
                }

                LoadData();

                MessageBox.Show("STUDENT MARKS HAVE BEEN ADDED SUCCESSFULLY!", "ADDED", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //clear controls
                comboBox1.SelectedIndex = -1;
                textBox1.Clear();
                numericUpDown1.Value = 0;
                numericUpDown2.Value = 0;
                label9.Text = "";
                label10.Text = "";
            }
            catch (Exception ib)
            {
                MessageBox.Show(ib.Message);
            }
        }

        //sub procedure to update student marks
        public void UpdatingStudentMarks()
        {
            /*VALIDATION OF INPUTS*/

            if (selectedStudentMarksId == 0)
            {
                MessageBox.Show("PLEASE SELECT A MARKS RECORD TO UPDATE",
                    "UPDATING",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("PLEASE SELECT A STUDENT AND SUBJECT");
                comboBox1.DroppedDown = true;
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("PLEASE ENTER ASSESSMENT NAME");
                textBox1.Focus();
                return;
            }

            if (numericUpDown2.Value <= 0)
            {
                MessageBox.Show("TOTAL MARKS MUST BE GREATER THAN ZERO");
                return;
            }

            if (numericUpDown1.Value > numericUpDown2.Value)
            {
                MessageBox.Show("MARK OBTAINED CANNOT BE GREATER THAN TOTAL MARKS");
                return;
            }

            try
            {
                using (AppDBContext ctx = new AppDBContext())
                {
                    StudentMarks? marks = ctx.StudentMarks.FirstOrDefault(
                        p => p.Student_Mark_ID == selectedStudentMarksId);

                    if (marks == null)
                    {
                        MessageBox.Show("MARKS RECORD NOT FOUND");
                        return;
                    }

                    //UPDATING
                    marks.Student_Subject = Convert.ToInt32(comboBox1.SelectedValue);
                    marks.Assessment_Name = textBox1.Text.Trim();
                    marks.Mark_Obtained = Convert.ToDouble(numericUpDown1.Value);
                    marks.Total_Marks = Convert.ToDouble(numericUpDown2.Value);

                    marks.Percentage = (marks.Mark_Obtained / marks.Total_Marks) * 100;

                    marks.Eligiblility_Status = marks.Percentage >= 50
                        ? "ELIGIBLE"
                        : "NOT ELIGIBLE";

                    ctx.SaveChanges();
                }

                LoadData();

                MessageBox.Show("STUDENT MARKS UPDATED SUCCESSFULLY!", "UPDATED", MessageBoxButtons.OK, MessageBoxIcon.Information);


                clearing();
                selectedStudentMarksId = 0;

            }
            catch (Exception ib)
            {
                MessageBox.Show(ib.Message);
            }
        }

        //sub procedure to delete student marks
        public void DeletingStudentMarks()
        {
            //check if a record was selected
            if (selectedStudentMarksId == 0)
            {
                MessageBox.Show("PLEASE SELECT A MARKS RECORD TO DELETE", "DELETING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //confirm deletion
            DialogResult result = MessageBox.Show("ARE YOU SURE YOU WANT TO DELETE THIS MARKS RECORD?", "CONFIRM DELETION", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                return;
            }

            try
            {
                using (AppDBContext ctx = new AppDBContext())
                {
                    StudentMarks? marks = ctx.StudentMarks.FirstOrDefault(p => p.Student_Mark_ID == selectedStudentMarksId);

                    if (marks == null)
                    {
                        MessageBox.Show("MARKS RECORD NOT FOUND");
                        return;
                    }

                    ctx.StudentMarks.Remove(marks);
                    ctx.SaveChanges();
                }

                LoadData();

                MessageBox.Show("STUDENT MARKS DELETED SUCCESSFULLY!");

                clearing();
                selectedStudentMarksId = 0;
            }
            catch (Exception ib)
            {
                MessageBox.Show(ib.Message);
            }
        }


        //sub procedure to search student marks
        public void SearchStudentMarks()
        {
            string search = textBox2.Text.Trim();

            using (AppDBContext ctx = new AppDBContext())
            {
                var records = (from marks in ctx.StudentMarks

                               join ss in ctx.StudentSubject
                               on marks.Student_Subject equals ss.Student_Subject

                               join st in ctx.STUDENTS
                               on ss.Student_ID equals st.STUDENT_ID

                               join sub in ctx.Subject
                               on ss.Subject_ID equals sub.SubjectId

                               where st.STUDENT_NAME.Contains(search) ||
                                     st.STUDENT_SURNAME.Contains(search) ||
                                     sub.Subject_Name.Contains(search) ||
                                     marks.Assessment_Name.Contains(search) ||
                                     marks.Eligiblility_Status.Contains(search)

                               select new
                               {
                                   marks.Student_Mark_ID,
                                   marks.Student_Subject,

                                   StudentName = st.STUDENT_NAME + " " +
                                                 st.STUDENT_SURNAME,

                                   SubjectName = sub.Subject_Name,

                                   marks.Assessment_Name,
                                   marks.Mark_Obtained,
                                   marks.Total_Marks,
                                   marks.Percentage,
                                   marks.Eligiblility_Status
                               }).ToList();

                dataGridView1.DataSource = records;
            }
        }

        //sub procedure to clear
        public void clearing()
        {
            //clear controls
            comboBox1.SelectedIndex = -1;
            textBox1.Clear();
            numericUpDown1.Value = 0;
            numericUpDown2.Value = 0;
            label9.Text = "";
            label10.Text = "";
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //used to take bck records to controls

            //selecting records from datagridview
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                //getting primary key
                selectedStudentMarksId = Convert.ToInt32(row.Cells["Student_Mark_ID"].Value);

                //getting student and subject registration
                comboBox1.SelectedValue = Convert.ToInt32(row.Cells["Student_Subject"].Value);

                //getting assessment name
                textBox1.Text = row.Cells["Assessment_Name"].Value?.ToString() ?? "";

                //getting marks obtained
                numericUpDown1.Value = Convert.ToDecimal(row.Cells["Mark_Obtained"].Value);

                //getting total marks
                numericUpDown2.Value = Convert.ToDecimal(row.Cells["Total_Marks"].Value);

                //getting percentage
                label9.Text = row.Cells["Percentage"].Value?.ToString() ?? "";

                //getting eligibility status
                label10.Text = row.Cells["Eligiblility_Status"].Value?.ToString() ?? "";
            }

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            CalculateResults();
        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {
            CalculateResults();
        }

        private void StudentMarksForm_Load(object sender, EventArgs e)
        {
            //calling sub procedure to load students and subject marks
            LoadStudentsSubjects();

            LoadData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //calling the sub procedure for adding
            AddingStudentMarks();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //calling the sub procedure for adding
            UpdatingStudentMarks();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DeletingStudentMarks();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SearchStudentMarks();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //sub procedure for clearing
            clearing();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            MAIN_DASHBOARD dash=new MAIN_DASHBOARD();

            dash.FormClosed += (s, args) => this.Show();

            this .Hide ();
            dash .Show ();
        }

        //the end
    }
}
