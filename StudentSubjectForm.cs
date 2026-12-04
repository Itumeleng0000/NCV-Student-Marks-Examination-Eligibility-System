using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Windows.Forms;

namespace NCV_STUDENT_MARKS_AND_EXAMINATION_ELIGIBILITY_MANAGEMENT_SYSTEM
{
    public partial class StudentSubjectForm : Form
    {
        //used when updating 
        int selectedStudentSubject = 0;
        public StudentSubjectForm()
        {
            InitializeComponent();
        }

        //sub procedure to ensure that the SQL Server table appears in datagridview1
        public void LoadData()
        {
            using (AppDBContext dbContext = new AppDBContext())
            {
                var records = (from ss in dbContext.StudentSubject

                               join st in dbContext.STUDENTS
                               on ss.Student_ID equals st.STUDENT_ID

                               join sub in dbContext.Subject
                               on ss.Subject_ID equals sub.SubjectId

                               select new
                               {
                                   ss.Student_Subject,
                                   ss.Student_ID,

                                   StudentName = st.STUDENT_NAME,
                                   StudentSurname = st.STUDENT_SURNAME,

                                   ss.Subject_ID,

                                   SubjectName = sub.Subject_Name,
                                   SubjectCode = sub.Subject_Code
                               }).ToList();

                dataGridView1.DataSource = records;
            }
        }

        //load students name to combo box 1
        public void LoadStudentsName()
        {
            using (AppDBContext ctx = new AppDBContext())
            {
                var students = ctx.STUDENTS.Select(p => new { p.STUDENT_ID, studentdetails = p.STUDENT_NAME + " " + p.STUDENT_SURNAME }).ToList();

                comboBox1.DataSource = students;
                comboBox1.DisplayMember = "studentdetails";
                comboBox1.ValueMember = "STUDENT_ID";
            }
        }

        //load subjects into combobox2 
        public void LoadSubjects()
        {
            using (AppDBContext context = new AppDBContext())
            {
                var subjects = context.Subject.Select(p => new
                {
                    p.SubjectId,
                    subdetails = p.Subject_Name + " - " + p.Subject_Code
                }).ToList();

                comboBox2.DataSource = subjects;
                comboBox2.DisplayMember = "subdetails";
                comboBox2.ValueMember = "SubjectId";
            }
        }

        //sub procedure of updating students nd their subjects
        public void UpdatingStudSubj()
        {
            /*validation of inputs*/

            //for student name
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("PLEASE SELECT A STUDENT", "STUDENT NAME IS REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.DroppedDown = true;
                return;
            }

            //for subject name and code
            if (comboBox2.SelectedIndex == -1)
            {
                MessageBox.Show("PLEASE SELECT A SUBJECT", "SUBJECT NAME IS REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox2.DroppedDown = true;
                return;
            }

            try
            {
                using (AppDBContext ctx = new AppDBContext())
                {
                    StudentSubject? studsub = ctx.StudentSubject.FirstOrDefault(c => c.Student_Subject == selectedStudentSubject);

                    if (studsub == null)
                    {
                        MessageBox.Show("PLEASE SELECT A REGISTRATION TO UPDATE", "UPDATING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    //UPDATING
                    studsub.Student_ID = Convert.ToInt32(comboBox1.SelectedValue);
                    studsub.Subject_ID = Convert.ToInt32(comboBox2.SelectedValue);

                    ctx.SaveChanges();
                }

                LoadData();

                MessageBox.Show("STUDENT RECORD HAS BEEN UPDATED SUCCESSFULLY!", "UPDATED", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Clearing();

                selectedStudentSubject = 0;
            }
            catch (Exception ib)
            {
                MessageBox.Show(ib.Message);
            }
        }

        //now we add student with course doing
        public void addingStudSubj()
        {
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("PLEASE SELECT A STUDENT", "STUDENT NAME IS REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.DroppedDown = true;
                return;
            }

            if (comboBox2.SelectedIndex == -1)
            {
                MessageBox.Show("PLEASE SELECT A SUBJECT", "SUBJECT NAME IS REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox2.DroppedDown = true;
                return;
            }

            try
            {
                using (AppDBContext ctx = new AppDBContext())
                {
                    int studentId = Convert.ToInt32(comboBox1.SelectedValue);
                    int subjectId = Convert.ToInt32(comboBox2.SelectedValue);


                    //here we check if the student has been assigned to that subject already or not
                    bool alreadyRegistered = ctx.StudentSubject.Any(p => p.Student_ID == studentId && p.Subject_ID == subjectId);

                    if (alreadyRegistered)
                    {
                        MessageBox.Show("THIS STUDENT IS ALREADY REGISTERED FOR THIS SUBJECT");
                        return;
                    }

                    StudentSubject studsub = new StudentSubject();

                    studsub.Student_ID = studentId;
                    studsub.Subject_ID = subjectId;

                    ctx.StudentSubject.Add(studsub);
                    ctx.SaveChanges();
                }

                LoadData();
                Clearing();

                MessageBox.Show("STUDENT HAS BEEN REGISTERED SUCCESSFULLY!", "ADDED", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ib)
            {
                MessageBox.Show(ib.Message);
            }
        }

        //sub procedure for deleting student record
        public void DeletingStudSubj()
        {
            //check if registration is selected
            if (selectedStudentSubject == 0)
            {
                MessageBox.Show("PLEASE SELECT A REGISTRATION TO DELETE", "DELETING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (AppDBContext ctx = new AppDBContext())
                {
                    StudentSubject? studsub = ctx.StudentSubject.FirstOrDefault(c => c.Student_Subject == selectedStudentSubject);

                    if (studsub == null)
                    {
                        MessageBox.Show("REGISTRATION NOT FOUND", "DELETING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    //CONFIRM DELETION
                    DialogResult answer = MessageBox.Show("ARE YOU SURE YOU WANT TO DELETE THIS REGISTRATION?", "CONFIRM DELETION", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (answer == DialogResult.No)
                    {
                        return;
                    }

                    //DELETING
                    ctx.StudentSubject.Remove(studsub);
                    ctx.SaveChanges();
                }

                LoadData();

                MessageBox.Show("STUDENT REGISTRATION HAS BEEN DELETED SUCCESSFULLY!", "DELETED", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Clearing();

                selectedStudentSubject = 0;
            }
            catch (Exception ib)
            {
                MessageBox.Show(ib.Message);
            }
        }

        //sub procedure to search student using name or subject (using linq-filter)
        public void SearchingStudSubj()
        {
            using (AppDBContext ctx = new AppDBContext())
            {
                string search = textBox1.Text.Trim();

                var records = (from ss in ctx.StudentSubject

                               join st in ctx.STUDENTS
                               on ss.Student_ID equals st.STUDENT_ID

                               join sub in ctx.Subject
                               on ss.Subject_ID equals sub.SubjectId

                               select new
                               {
                                   ss.Student_Subject,
                                   ss.Student_ID,

                                   StudentName = st.STUDENT_NAME,
                                   StudentSurname = st.STUDENT_SURNAME,

                                   ss.Subject_ID,

                                   SubjectName = sub.Subject_Name,
                                   SubjectCode = sub.Subject_Code
                               })
                               .Where(p => p.StudentName.Contains(search) ||
                                           p.StudentSurname.Contains(search) ||
                                           p.SubjectName.Contains(search))
                               .ToList();

                dataGridView1.DataSource = records;
            }
        }


        //sub procedure to clear inputs
        public void Clearing()
        {
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
        }


        private void button6_Click(object sender, EventArgs e)
        {
            MAIN_DASHBOARD formDash = new MAIN_DASHBOARD();

            formDash.FormClosed += (s, args) => this.Show();

            this.Hide();
            formDash.Show();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //is used when updating/deleting meaning it takes bck records into controls 

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                selectedStudentSubject = Convert.ToInt32(row.Cells["Student_Subject"].Value);

                comboBox1.SelectedValue = Convert.ToInt32(row.Cells["Student_ID"].Value);

                comboBox2.SelectedValue = Convert.ToInt32(row.Cells["Subject_ID"].Value);
            }
        }

        private void StudentSubjectForm_Load(object sender, EventArgs e)
        {
            //call the loading of the table 
            LoadData();

            LoadStudentsName();

            LoadSubjects();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            addingStudSubj();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //calling sub procedure to clear inputs
            Clearing();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //sub procedure for updating
            UpdatingStudSubj();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //sub procedure for deleting
            DeletingStudSubj();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //sub procedure to search student using name or subject name
            SearchingStudSubj();

        }

        /*THE END!*/
    }
}
