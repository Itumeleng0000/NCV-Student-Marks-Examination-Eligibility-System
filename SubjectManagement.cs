using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace NCV_STUDENT_MARKS_AND_EXAMINATION_ELIGIBILITY_MANAGEMENT_SYSTEM
{
    public partial class SubjectManagement : Form
    {
        //used when updating 
        int selectSubjectId = 0;
        public SubjectManagement()
        {
            InitializeComponent();

            LoadCoursesCombobox();

            LoadSubjects();

            TotalSubjects();
        }

        //sub procedure to loadcourses into combo box
        public void LoadCoursesCombobox()
        {
            using (AppDBContext dbContext = new AppDBContext())
            {

                var courses = dbContext.Courses.Select(c => new
                {
                    c.Course_ID,
                    CourseDetails = c.Course_Name + " - " + c.Course_Level
                }).ToList();


                comboBox1.DataSource = courses;

                comboBox1.DisplayMember = "CourseDetails";
                comboBox1.ValueMember = "Course_ID";
            }
        }

        //sub procedure to addSubjects
        public void AddSubject()
        {
            /*validation of inputs*/

            //for subject code
            if (textBox1.Text.Trim() == "")
            {
                MessageBox.Show("PLEASE ENTER SUBJECT CODE", "CODE IS REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }
            if (!textBox1.Text.All(c => char.IsLetterOrDigit(c) || c == ' '))
            {
                MessageBox.Show("PLEASE ENTER CORRECT SUBJECT CODE", "INVALID CODE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus();
                return;
            }

            //for subject name
            if (textBox2.Text.Trim() == "")
            {
                MessageBox.Show("PLEASE ENTER SUBJECT NAME", "NAME IS REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return;
            }
            if (!textBox2.Text.All(c => char.IsLetter(c) || c == ' '))
            {
                MessageBox.Show("PLEASE ENTER CORRECT SUBJECT NAME", "INVALID SUB-NAME", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox2.Focus();
                return;
            }

            //for course name nd level
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("PLEASE SELECT COURSE NAME AND LEVEL", "COURSE IS REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.DroppedDown = true;
                return;
            }

            try
            {
                SubjectClass subjects = new SubjectClass();

                using (AppDBContext dbContext = new AppDBContext())
                {
                    subjects.Subject_Code = textBox1.Text;
                    subjects.Subject_Name = textBox2.Text;
                    subjects.Course_ID = Convert.ToInt32(comboBox1.SelectedValue);

                    dbContext.Subject.Add(subjects);

                    dbContext.SaveChanges();

                    TotalSubjects();

                    LoadSubjects();
                }

                MessageBox.Show("SUBJECT HAS BEEN ADDED", "ADDED SUCCESSFULLY", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //CLEAR CONTROL
                textBox1.Clear();
                textBox2.Text = "";
                comboBox1.SelectedIndex = -1;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        //sub procedure to show table in datagridview
        public void LoadSubjects()
        {
            using (AppDBContext dbContext = new AppDBContext())
            {
                var subjects = dbContext.Subject
                    .Select(s => new
                    {
                        s.SubjectId,
                        s.Subject_Code,
                        s.Subject_Name,
                        s.Course_ID,
                        CourseName = s.Course.Course_Name,
                        CourseLevel = s.Course.Course_Level
                    }).ToList();

                dataGridView1.DataSource = subjects;
            }
        }

        //sub procedure to udate subject
        public void updatingSubject()
        {
            if (selectSubjectId == 0)
            {
                MessageBox.Show("PLEASE SELECT A SUBJECT TO UPDATE", "SELECT SUBJECT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            /*VALIDATION*/
            //for subject code
            if (textBox1.Text.Trim() == "")
            {
                MessageBox.Show("PLEASE ENTER SUBJECT CODE", "CODE IS REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }
            if (!textBox1.Text.All(c => char.IsLetterOrDigit(c) || c == ' '))
            {
                MessageBox.Show("PLEASE ENTER CORRECT SUBJECT CODE", "INVALID CODE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus();
                return;
            }

            //for subject name
            if (textBox2.Text.Trim() == "")
            {
                MessageBox.Show("PLEASE ENTER SUBJECT NAME", "NAME IS REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return;
            }
            if (!textBox2.Text.All(c => char.IsLetter(c) || c == ' '))
            {
                MessageBox.Show("PLEASE ENTER CORRECT SUBJECT NAME", "INVALID SUB-NAME", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox2.Focus();
                return;
            }

            //for course name nd level
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("PLEASE SELECT COURSE NAME AND LEVEL", "COURSE IS REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.DroppedDown = true;
                return;
            }

            try
            {
                using (AppDBContext dbContext = new AppDBContext())
                {
                    SubjectClass? subject = dbContext.Subject.FirstOrDefault(s => s.SubjectId == selectSubjectId);

                    if (subject == null)
                    {
                        MessageBox.Show("PLEASE SELECT A SUBJECT RECORD TO UPDATE", "SELECT-TO-UPDATE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }


                    subject.Subject_Code = textBox1.Text;
                    subject.Subject_Name = textBox2.Text;
                    // UPDATE COURSE ID
                    subject.Course_ID = Convert.ToInt32(comboBox1.SelectedValue);

                    dbContext.SaveChanges();

                    TotalSubjects();

                    selectSubjectId = 0;
                }

                LoadSubjects();

                MessageBox.Show("SUBJECT HAS BEEN UPDATED", "UPDATED-SUCCESSFULLY", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //CLEAR CONTROLS 
                textBox1.Clear();
                textBox2.Text = "";
                comboBox1.SelectedIndex = -1;


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        //sub procedure for deleting records
        public void DeletingRecords()
        {
            //check if subject code has been selected
            if (textBox1.Text.Trim() == "")
            {
                MessageBox.Show("PLEASE SELECT A SUBJECT RECORD TO DELETE", "REMOVING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //ASKING THE USER IF THEY'RE SURE TO DELETE
            DialogResult deleting = MessageBox.Show("DO YOU WANT TO DELETE", "ARE YOU SURE?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (deleting == DialogResult.No)
            {
                return;
            }

            try
            {
                using (AppDBContext dbContext = new AppDBContext())
                {
                    SubjectClass? subject = dbContext.Subject.FirstOrDefault(s => s.SubjectId == selectSubjectId);

                    if (subject == null)
                    {
                        MessageBox.Show("PLEASE SELECT A SUBJECT RECORD TO UPDATE", "SELECT-TO-UPDATE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }


                    subject.Subject_Code = textBox1.Text;
                    subject.Subject_Name = textBox2.Text;
                    // UPDATE COURSE ID
                    subject.Course_ID = Convert.ToInt32(comboBox1.SelectedValue);

                    dbContext.Subject.Remove(subject);

                    dbContext.SaveChanges();

                    TotalSubjects();

                    selectSubjectId = 0;
                }

                LoadSubjects();

                MessageBox.Show("SUBJECT HAS BEEN DELETED", "DELETED-SUCCESSFULLY", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //CLEAR CONTROLS 
                textBox1.Clear();
                textBox2.Text = "";
                comboBox1.SelectedIndex = -1;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        //sub procedure to calculate total number of subject
        public void TotalSubjects()
        {
            using (AppDBContext  ctx = new AppDBContext())
            {
                int totalSubjects=ctx .Subject .Count ();

                label6 .Text =totalSubjects .ToString ();
            }
        }

        //SUB PROCEDURE FOR SEARCHING USING LINQ (FILTERING)
        public void SearchingSubject()
        {
            //validating search control
            if (textBox3.Text =="")
            {
                MessageBox.Show ("PLEASE ENTER SUBJECT CODE , NAME OR COURSE TO SEARCH ","SEARCH SUBJECT",MessageBoxButtons.OK, MessageBoxIcon.Warning );
                textBox3.Focus ();
                return;
            }

            try
            {
                using (AppDBContext  dbContext = new AppDBContext())
                {
                    string searchID=textBox3.Text.Trim ();

                   
                    var filteredSearch = dbContext.Subject .Where (p=>p.Subject_Code.Contains  (searchID)||p.Subject_Name.Contains (searchID )).ToList ();

                    //if record was found them it will be displayed on the datagridview 
                    if (filteredSearch .Count >0)
                    {
                        dataGridView1 .DataSource = filteredSearch;
                        MessageBox.Show("THE SUBJECT HAS BEEN FOUN!", "FOUND", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        TotalSubjects();
                    }
                    else //Here it means record wasnt found
                    {
                        dataGridView1.DataSource = null;
                        MessageBox.Show("THE SUBJECT HAS NOT BEEN FOUN!", "NOT FOUND", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                }
            }
            catch (Exception IB)
            {
                MessageBox.Show(IB.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //back to dashboard form 
            MAIN_DASHBOARD frm = new MAIN_DASHBOARD();

            frm.FormClosed += (s, args) => this.Show();

            this.Hide();

            frm.Show();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void SubjectManagement_Load(object sender, EventArgs e)
        {
            //calling sub procedure to load courses into combo box
            LoadCoursesCombobox();

            LoadSubjects();

            TotalSubjects();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddSubject();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //calling updating subject sub procedure
            updatingSubject();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            // FOR RECORDS TO GO BACK TO CONTROLS WHEN UPDATING

            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            selectSubjectId = Convert.ToInt32(row.Cells["SubjectId"].Value);

            textBox1.Text = row.Cells["Subject_Code"].Value?.ToString() ?? "";
            textBox2.Text = row.Cells["Subject_Name"].Value?.ToString() ?? "";

            // SELECT COURSE USING COURSE ID
            comboBox1.SelectedValue = row.Cells["Course_ID"].Value;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //calling deleting sub procedure
            DeletingRecords();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //calling sub procedure to search 
            SearchingSubject ();
        }

        /*THE END!*/
    }
}
