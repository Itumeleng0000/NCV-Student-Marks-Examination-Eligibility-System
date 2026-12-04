namespace NCV_STUDENT_MARKS_AND_EXAMINATION_ELIGIBILITY_MANAGEMENT_SYSTEM
{
    public partial class Form1 : Form
    {

        int selectedStudentId = 0;
        public Form1()
        {
            InitializeComponent();

            LoadData();
        }

        //FOR TABLE IN SQL SERVER DATABASE TO APPEND TO DATAGRIDVIEW
        public void LoadData()
        {
            using (AppDBContext context = new AppDBContext())
            {

                dataGridView1.DataSource = context.STUDENTS.ToList();
            }
        }

        //SUB PROCEDURE TO ADD STUDENT RECORDS 
        public void AddStudentRecord()
        {
            /*VALIDATION OF INPUTS*/

            //FOR STUDENT NUMBER WHICH IS UNIQUE AND IS ID-NUMBER OF STUDENT
            if (textBox1.Text.Trim() == "")
            {
                MessageBox.Show("STUDENT NUMBER IS REQUIRED", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus();
                return;
            }
            if (textBox1.Text.Length != 13)
            {
                MessageBox.Show("STUDENT NUMBER MUST BE 13 DIGITS", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus();
                return;
            }
            if (!textBox1.Text.All(char.IsDigit))
            {
                MessageBox.Show("STUDENT NUMBER MUST CONTAIN ONLY DIGITS", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus();
                return;
            }

            //FOR STUDENT NAME
            if (textBox2.Text.Trim() == "")
            {
                MessageBox.Show("STUDENT NAME IS REQUIRED", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox2.Focus();
                return;
            }
            if (!textBox2.Text.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
            {
                MessageBox.Show("STUDENT NAME MUST CONTAIN ONLY LETTERS", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox2.Focus();
                return;
            }

            //FOR STUDENT SURNAME
            if (textBox3.Text.Trim() == "")
            {
                MessageBox.Show("STUDENT SURNAME IS REQUIRED", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox3.Focus();
                return;
            }
            if (!textBox3.Text.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
            {
                MessageBox.Show("STUDENT SURNAME MUST CONTAIN ONLY LETTERS", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox3.Focus();
                return;
            }

            //FOR STUDENT GENDER
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("STUDENT GENDER IS REQUIRED", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                comboBox1.DroppedDown = true;
                return;
            }

            //FOR STUDENT DATE OF BIRTH
            if (dateTimePicker1.Value.Date > DateTime.Today)
            {
                MessageBox.Show("STUDENT DATE OF BIRTH IS CANT BE GREATER THAN TODAY'S DATE", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dateTimePicker1.Focus();
                return;
            }

            //FOR STUDENT CONTACT NUMBER
            if (textBox4.Text.Trim() == "")
            {
                MessageBox.Show("STUDENT CONTACT NUMBER IS REQUIRED", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox4.Focus();
                return;
            }
            if (!textBox4.Text.All(char.IsDigit))
            {
                MessageBox.Show("STUDENT CONTACT NUMBER MUST CONTAIN ONLY DIGITS", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox4.Focus();
                return;
            }
            if (textBox4.Text.Length != 10)
            {
                MessageBox.Show("STUDENT CONTACT NUMBER MUST BE 10 DIGITS", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox4.Focus();
                return;
            }


            try
            {
                STUDENT student = new STUDENT();

                using (AppDBContext context = new AppDBContext())
                {
                    student.STUDENT_NUMBER = textBox1.Text;
                    student.STUDENT_NAME = textBox2.Text;
                    student.STUDENT_SURNAME = textBox3.Text;
                    student.STUDENT_GENDER = comboBox1.SelectedIndex == 0 ? "MALE" : "FEMALE";
                    student.DATE_OF_BIRTH = dateTimePicker1.Value.Date;
                    student.STUDENT_CONTACT_NUMBER = textBox4.Text;

                    context.STUDENTS.Add(student);
                    context.SaveChanges();

                    CalculateNumberOfStudents();
                }

                LoadData();

                MessageBox.Show("STUDENT RECORD ADDED SUCCESSFULLY", "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //CLEARING TEXTBOXES AND COMBOBOX AFTER ADDING RECORD
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                comboBox1.SelectedIndex = -1;
                dateTimePicker1.Value = DateTime.Today;
                textBox4.Clear();



            }
            catch (FormatException)
            {
                MessageBox.Show("INVALID INPUT MAKE SURE YOU ENTER A VALID STUDENT NUMBER , PHONE NUMBER , DATE OF BIRTH", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR: " + ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        //SUB PROCEDURE TO UPDATE STUDENT RECORDS
        public void UpdateStudentRecord()
        {

            if (selectedStudentId == 0)
            {
                MessageBox.Show("PLEASE CLICK OR SELECT A STUDENT TO UPDATE", "SELECT STUDENT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            /*VALIDATION OF INPUTS*/

            //FOR STUDENT NUMBER WHICH IS UNIQUE AND IS ID-NUMBER OF STUDENT
            if (textBox1.Text.Trim() == "")
            {
                MessageBox.Show("STUDENT NUMBER IS REQUIRED", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus();
                return;
            }
            if (textBox1.Text.Length != 13)
            {
                MessageBox.Show("STUDENT NUMBER MUST BE 13 DIGITS", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus();
                return;
            }
            if (!textBox1.Text.All(char.IsDigit))
            {
                MessageBox.Show("STUDENT NUMBER MUST CONTAIN ONLY DIGITS", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus();
                return;
            }

            //FOR STUDENT NAME
            if (textBox2.Text.Trim() == "")
            {
                MessageBox.Show("STUDENT NAME IS REQUIRED", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox2.Focus();
                return;
            }
            if (!textBox2.Text.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
            {
                MessageBox.Show("STUDENT NAME MUST CONTAIN ONLY LETTERS", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox2.Focus();
                return;
            }

            //FOR STUDENT SURNAME
            if (textBox3.Text.Trim() == "")
            {
                MessageBox.Show("STUDENT SURNAME IS REQUIRED", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox3.Focus();
                return;
            }
            if (!textBox3.Text.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
            {
                MessageBox.Show("STUDENT SURNAME MUST CONTAIN ONLY LETTERS", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox3.Focus();
                return;
            }

            //FOR STUDENT GENDER
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("STUDENT GENDER IS REQUIRED", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                comboBox1.DroppedDown = true;
                return;
            }

            //FOR STUDENT DATE OF BIRTH
            if (dateTimePicker1.Value.Date > DateTime.Today)
            {
                MessageBox.Show("STUDENT DATE OF BIRTH IS CANT BE GREATER THAN TODAY'S DATE", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dateTimePicker1.Focus();
                return;
            }

            //FOR STUDENT CONTACT NUMBER
            if (textBox4.Text.Trim() == "")
            {
                MessageBox.Show("STUDENT CONTACT NUMBER IS REQUIRED", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox4.Focus();
                return;
            }
            if (!textBox4.Text.All(char.IsDigit))
            {
                MessageBox.Show("STUDENT CONTACT NUMBER MUST CONTAIN ONLY DIGITS", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox4.Focus();
                return;
            }
            if (textBox4.Text.Length != 10)
            {
                MessageBox.Show("STUDENT CONTACT NUMBER MUST BE 10 DIGITS", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox4.Focus();
                return;
            }

            try
            {
                using (AppDBContext ctx = new AppDBContext())
                {
                    //find the student record by student number
                    STUDENT? student = ctx.STUDENTS.FirstOrDefault(s => s.STUDENT_ID == selectedStudentId);

                    if (student == null)
                    {
                        MessageBox.Show("PLEASE SELECT A STUDENT RECORD TO UPDATE", "SELECT-TO-UPDATE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    student.STUDENT_NUMBER = textBox1.Text;
                    student.STUDENT_NAME = textBox2.Text;
                    student.STUDENT_SURNAME = textBox3.Text;
                    student.STUDENT_GENDER = comboBox1.SelectedItem?.ToString() ?? string.Empty;
                    student.DATE_OF_BIRTH = dateTimePicker1.Value;
                    student.STUDENT_CONTACT_NUMBER = textBox4.Text;

                    ctx.SaveChanges();

                    selectedStudentId = 0;

                }

                LoadData();

                MessageBox.Show("STUDENT RECORD UPDATED SUCCESSFULLY", "UPDATE", MessageBoxButtons.OK, MessageBoxIcon.Information);

                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                comboBox1.SelectedIndex = -1;
                dateTimePicker1.Value = DateTime.Today;
                textBox4.Clear();

            }


            catch (FormatException)
            {
                MessageBox.Show("INVALID INPUT MAKE SURE YOU ENTER A VALID STUDENT NUMBER , PHONE NUMBER , DATE OF BIRTH", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR: " + ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        //SUB PROCEDURE TO DELETE STUDENT RECORDS
        public void DELETINGRECORDS()
        {
            if (selectedStudentId == 0)
            {
                MessageBox.Show("PLEASE CLICK OR SELECT A STUDENT TO DELETE", "SELECT STUDENT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //ASK USER IF THEY ARE SURE TO DELETE RECORD
            DialogResult result = MessageBox.Show("ARE YOU SURE YOU WANT TO DELETE THIS STUDENT RECORD?", "CONFIRM DELETE", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                return;
            }

            try
            {
                using (AppDBContext ctx = new AppDBContext())
                {
                    //find the student record by student number
                    STUDENT? student = ctx.STUDENTS.FirstOrDefault(s => s.STUDENT_ID == selectedStudentId);
                    if (student == null)
                    {
                        MessageBox.Show("PLEASE SELECT A STUDENT RECORD TO DELETE", "SELECT-TO-DELETE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    ctx.STUDENTS.Remove(student);
                    ctx.SaveChanges();
                    selectedStudentId = 0;

                    CalculateNumberOfStudents();
                }
                LoadData();

                MessageBox.Show("STUDENT RECORD DELETED SUCCESSFULLY", "DELETE", MessageBoxButtons.OK, MessageBoxIcon.Information);


                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                comboBox1.SelectedIndex = -1;
                dateTimePicker1.Value = DateTime.Today;
                textBox4.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR: " + ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //SUB PROCEUSURE TO SEARCH STUDENT RECORDS USING LINQ (FILTERING)
        public void SEARCHINGRECORDS()
        {
            //CHECK IF SEARCH TEXTBOX IS EMPTY
            if (string.IsNullOrWhiteSpace(textBox5.Text))
            {
                MessageBox.Show("PLEASE ENTER STUDENT NUMBER, NAME OR CONTACT NUMBER TO SEARCH", "SEARCHING", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                textBox5.Focus();
                return;
            }

            try
            {
                using (AppDBContext context = new AppDBContext())
                {
                    string searchTerm = textBox5.Text.Trim();

                    var filteredStudents = context.STUDENTS
                        .Where(s => s.STUDENT_NUMBER.Contains(searchTerm) ||
                                    s.STUDENT_NAME.Contains(searchTerm) ||
                                    s.STUDENT_SURNAME.Contains(searchTerm) ||
                                    s.STUDENT_CONTACT_NUMBER.Contains(searchTerm))
                        .ToList(); //HERE WE SEARCH USING STUEDENT NUMBER, NAME, SURNAME OR CONTACT NUMBER

                    //CHECK IF RECORD WAS FOUND
                    if (filteredStudents.Count > 0)
                    {
                        dataGridView1.DataSource = filteredStudents;

                        MessageBox.Show(filteredStudents.Count + " STUDENT RECORD(S) FOUND SUCCESSFULLY", "SEARCH SUCCESSFUL", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        CalculateNumberOfStudents();
                    }
                    else
                    {
                        dataGridView1.DataSource = null;

                        MessageBox.Show("NO STUDENT RECORD FOUND. PLEASE CHECK YOUR SEARCH DETAILS", "RECORD NOT FOUND", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        CalculateNumberOfStudents();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR WHILE SEARCHING FOR STUDENT: " + ex.Message, "SEARCH ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //SUB PROCEDURE TO CLEAR CONTROLS
        public void CLEARCONTROLS()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            comboBox1.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Today;
            textBox4.Clear();
            textBox5.Clear();
        }

        //SUB PROCEDURE TO CALCULATE NUMBER OF STUDENTS
        public void CalculateNumberOfStudents()
        {
            try
            {
                using (AppDBContext context = new AppDBContext())
                {
                    int studentCount = context.STUDENTS.Count();
                    label10.Text = studentCount.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR WHILE CALCULATING NUMBER OF STUDENTS: " + ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();

            //TO POPULATE COMBOBOX WITH STUDENT GENDERS
            comboBox1.Items.Add("MALE");
            comboBox1.Items.Add("FEMALE");

            //ITS USED FOR UPDATING RECORDS WHEN CLICKING ON DATAGRIDVIEW ROW
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            CalculateNumberOfStudents();


        }

        private void button1_Click(object sender, EventArgs e)
        {
            //CALLING SUB PROCEDURE TO ADD STUDENT RECORDS
            AddStudentRecord();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //CALLING SUB PROCEDURE TO UPDATE STUDENT RECORDS
            UpdateStudentRecord();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //FOR INFORMATION TO BE DISPLAYED IN TEXTBOXES AND COMBOBOX WHEN CLICKING ON DATAGRIDVIEW ROW FOR UPDATING RECORDS
            //  if (e.RowIndex >= 0)
            //  {
            //       textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["STUDENT_NUMBER"].Value?.ToString();
            //       textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["STUDENT_NAME"].Value?.ToString();
            //      textBox3.Text = dataGridView1.Rows[e.RowIndex].Cells["STUDENT_SURNAME"].Value?.ToString();
            //       comboBox1.SelectedItem = dataGridView1.Rows[e.RowIndex].Cells["STUDENT_GENDER"].Value?.ToString();
            //        dateTimePicker1.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells["DATE_OF_BIRTH"].Value);
            //        textBox4.Text = dataGridView1.Rows[e.RowIndex].Cells["STUDENT_CONTACT_NUMBER"].Value?.ToString();
            //    }


        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            // GET THE SELECTED STUDENT ID
            selectedStudentId = Convert.ToInt32(row.Cells["STUDENT_ID"].Value);

            textBox1.Text = row.Cells["STUDENT_NUMBER"].Value?.ToString() ?? "";
            textBox2.Text = row.Cells["STUDENT_NAME"].Value?.ToString() ?? "";
            textBox3.Text = row.Cells["STUDENT_SURNAME"].Value?.ToString() ?? "";
            comboBox1.SelectedItem = row.Cells["STUDENT_GENDER"].Value?.ToString();
            dateTimePicker1.Value = Convert.ToDateTime(row.Cells["DATE_OF_BIRTH"].Value);
            textBox4.Text = row.Cells["STUDENT_CONTACT_NUMBER"].Value?.ToString() ?? "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DELETINGRECORDS();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            //CALLING SUB PROCEDURE TO SEARCH STUDENT RECORDS
            SEARCHINGRECORDS();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //CALLING SUB PROCEDURE TO CLEAR CONTROLS
            CLEARCONTROLS();

        }

        private void button6_Click(object sender, EventArgs e)
        {
            // Opening Course Management form
            MAIN_DASHBOARD frm = new MAIN_DASHBOARD();
            frm.Show();

            // Hiding Student Registration form
            this.Hide();
        }
    }
}
