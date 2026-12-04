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
    public partial class CourseManagement : Form
    {

        //used when updating 
        int selectedCourseId = 0;
        public CourseManagement()
        {
            InitializeComponent();

            LOADCOURSES();
        }

        public void LOADCOURSES()
        {
            using (AppDBContext dbContext = new AppDBContext())
            {
                dataGridView1.DataSource = dbContext.Courses.ToList();
            }
        }

        //sub procedure to add courses
        public void AddCourses()
        {
            /*validation of inputs*/

            //for course_code
            if (textBox1.Text.Trim() == "")
            {
                MessageBox.Show("PLEASE ENTER COURSE_CODE", "CODE IS REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }
            if (!textBox1.Text.All(c => char.IsLetterOrDigit(c) || c == ' '))
            {
                MessageBox.Show("PLEASE ENTER CORRECT COURSE_CODE", "CODE IS REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            //for course name
            if (textBox2.Text.Trim() == "")
            {
                MessageBox.Show("PLEASE ENTER COURSE_NAME", "NAME IS REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return;
            }
            if (!textBox2.Text.All(c => char.IsLetter(c) || c == ' '))
            {
                MessageBox.Show("PLEASE ENTER CORRECT COURSE_NAME", "NAME IS REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return;
            }

            //for course level
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("PLEASE CHOOSE COURSE LEVEL", "LEVEL IS REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.DroppedDown = true;
                return;
            }

            try
            {
                CourseClass courses = new CourseClass();


                using (AppDBContext dbContext = new AppDBContext())
                {
                    string courseCode = textBox1.Text.Trim();

                    // CHECK IF COURSE CODE ALREADY EXISTS
                    bool codeExists = dbContext.Courses.Any(c => c.Course_Code == courseCode);

                    if (codeExists)
                    {
                        MessageBox.Show("THIS COURSE CODE ALREADY EXISTS. PLEASE ENTER A DIFFERENT CODE", "DUPLICATE COURSE CODE", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                        textBox1.Focus();
                        return;
                    }


                    courses.Course_Code = textBox1.Text;
                    courses.Course_Name = textBox2.Text;
                    courses.Course_Level = comboBox1.Text;

                    dbContext.Courses.Add(courses);

                    dbContext.SaveChanges();

                    TotalCourses();

                    LOADCOURSES();
                }

                MessageBox.Show("COURSE HAS BEEN ADDED SUCCESSFULLY!", "ADDED", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //clear of controls
                textBox1.Clear();
                textBox2.Text = "";
                comboBox1.SelectedIndex = -1;

                textBox1.Focus();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        //sub procedure to update courses
        public void UpdateCourses()
        {

            if (selectedCourseId == 0)
            {
                MessageBox.Show("PLEASE SELECT A COURSE TO UPDATE", "SELECT COURSE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            /*validation of inputs*/

            //for course_code
            if (textBox1.Text.Trim() == "")
            {
                MessageBox.Show("PLEASE ENTER COURSE_CODE", "CODE IS REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }
            if (!textBox1.Text.All(c => char.IsLetterOrDigit(c) || c == ' '))
            {
                MessageBox.Show("PLEASE ENTER CORRECT COURSE_CODE", "CODE IS REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            //for course name
            if (textBox2.Text.Trim() == "")
            {
                MessageBox.Show("PLEASE ENTER COURSE_NAME", "NAME IS REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return;
            }
            if (!textBox2.Text.All(c => char.IsLetter(c) || c == ' '))
            {
                MessageBox.Show("PLEASE ENTER CORRECT COURSE_NAME", "NAME IS REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return;
            }

            //for course level
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("PLEASE CHOOSE COURSE LEVEL", "LEVEL IS REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.DroppedDown = true;
                return;
            }

            try
            {
                using (AppDBContext ctx = new AppDBContext())
                {
                    CourseClass? courses = ctx.Courses.FirstOrDefault(c => c.Course_ID == selectedCourseId);


                    string courseCode = textBox1.Text.Trim();

                    // CHECK IF COURSE CODE ALREADY EXISTS
                    bool codeExists = ctx.Courses.Any(c => c.Course_Code == courseCode);

                    if (codeExists)
                    {
                        MessageBox.Show("THIS COURSE CODE ALREADY EXISTS. PLEASE ENTER A DIFFERENT CODE", "DUPLICATE COURSE CODE", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                        textBox1.Focus();
                        return;
                    }

                    if (courses == null)
                    {
                        MessageBox.Show("PLEASE SELECT A COURSE TO UPDATE");
                        return;
                    }

                    courses.Course_Code = textBox1.Text;
                    courses.Course_Name = textBox2.Text;
                    courses.Course_Level = comboBox1.Text;

                    ctx.SaveChanges();

                    TotalCourses();

                }

                LOADCOURSES();

                MessageBox.Show("COURSE HAS BEEN UPDATE SUCCESSFULLY!", "UPDATE", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //CLEAR CONTOLS AND SET FOCUS 

                textBox1.Clear();
                textBox2.Text = "";
                comboBox1.SelectedIndex = -1;

                textBox1.Focus();

            }
            catch (Exception ib) //😂😂 ib is my initials (itumeleng brendon)
            {
                MessageBox.Show(ib.Message);
            }


        }

        //sub procedure to clear controls
        public void Clearing()
        {
            textBox1.Clear();
            textBox2.Text = "";
            comboBox1.SelectedIndex = -1;
            textBox3.Text = "";
        }

        //sub procedure to search for course
        public void Searching()
        {
            //we gonna search using LINQ (FILTER)

            //validate textbox for searching
            if (textBox3.Text.Trim() == "")
            {
                MessageBox.Show("ENTER COURSE_CODE OR COURSE_NAME OR COURSE_LEVEL TO SEARCH FOR COURSE", "ENTER TO SEARCH", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return;
            }

            try
            {
                using (AppDBContext db = new AppDBContext())
                {
                    string searchItem = textBox3.Text.Trim();

                    var filterCourse = db.Courses.Where(s => s.Course_Code.Contains(searchItem) || s.Course_Name.Contains(searchItem) || s.Course_Level.Contains(searchItem)).ToList();

                    //CHECK IF THE RECORD WAS FOUND
                    if (filterCourse.Count > 0)
                    {
                        dataGridView1.DataSource = filterCourse;
                        MessageBox.Show(filterCourse.Count + " THE RECORD WAS FOUND SUCCESSFULLY!", "FOUND", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        dataGridView1.DataSource = null;
                        MessageBox.Show(filterCourse.Count + " THE RECORD WAS NOT FOUND!", " NOT FOUND", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

            }
            catch (Exception ib) //😂😂 ib is my initials (itumeleng brendon)
            {
                MessageBox.Show(ib.Message);
            }

        }

        //sub prodecure to delete courses
        public void Deleting()
        {
            /*validation*/
            //check if course code isnt empty
            if (textBox1.Text.Trim() == "")
            {
                MessageBox.Show("PLEASE SELECT A COURSE TO DELETE", "DELETING ISNT GUARANTEED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            //ASKING FOR CONFIMATION 
            DialogResult deleteRecord = MessageBox.Show("DO YOU WANT TO DELETE THIS COURSE", "ARE YOU SURE?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (deleteRecord == DialogResult.No)
            {
                return;
            }

            try
            {
                using (AppDBContext ctx = new AppDBContext())
                {
                    //find the student record by student number
                    CourseClass? course = ctx.Courses.FirstOrDefault(s => s.Course_Code == textBox1.Text);
                    if (course == null)
                    {
                        MessageBox.Show("PLEASE SELECT A STUDENT RECORD TO DELETE", "SELECT-TO-DELETE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    ctx.Courses.Remove(course);
                    ctx.SaveChanges();
                    TotalCourses();

                }
                LOADCOURSES();

                MessageBox.Show("COURSE HAS BEEN DELETED SUCCESSFULLY", "DELETE", MessageBoxButtons.OK, MessageBoxIcon.Information);


                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                comboBox1.SelectedIndex = -1;


            }
            catch (Exception ib) //😂😂 ib is my initials (itumeleng brendon)
            {
                MessageBox.Show(ib.Message);
            }

        }

        //sub procedur to calculate number of courses
        public void TotalCourses()
        {
            using (AppDBContext ctx = new AppDBContext())
            {
                int totalCourses = ctx.Courses.Count();

                label7.Text = totalCourses.ToString();
            }
        }

        private void CourseManagement_Load(object sender, EventArgs e)
        {
            //calling sql table to appear in datagridview
            LOADCOURSES();

            //populating nvc levels into the combo box
            comboBox1.Items.Add("NCV LEVEL 2");
            comboBox1.Items.Add("NCV LEVEL 3");
            comboBox1.Items.Add("NCV LEVEL 4");

            //calling total courses
            TotalCourses();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //calling the add course sub procedure
            AddCourses();


        }

        private void button2_Click(object sender, EventArgs e)
        {
            //calling the update course sub procedure
            UpdateCourses();

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            selectedCourseId = Convert.ToInt32(row.Cells["Course_ID"].Value);

            textBox1.Text = row.Cells["Course_Code"].Value?.ToString() ?? "";
            textBox2.Text = row.Cells["Course_Name"].Value?.ToString() ?? "";
            comboBox1.Text = row.Cells["Course_Level"].Value?.ToString() ?? "";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //calling clearing sub procedure
            Clearing();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //calling the search sub procedure
            Searching();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //calling the deleting sub procedure
            Deleting();

        }

        private void button6_Click(object sender, EventArgs e)
        {
            // Going back to dashboard form
            MAIN_DASHBOARD form = new MAIN_DASHBOARD();
            form.Show();

            // Hiding Course Management form
            this.Hide();
        }

        /*the end*/
    }
}
