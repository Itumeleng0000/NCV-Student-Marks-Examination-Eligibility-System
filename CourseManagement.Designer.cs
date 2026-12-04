namespace NCV_STUDENT_MARKS_AND_EXAMINATION_ELIGIBILITY_MANAGEMENT_SYSTEM
{
    partial class CourseManagement
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            groupBox1 = new GroupBox();
            comboBox1 = new ComboBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            textBox3 = new TextBox();
            dataGridView1 = new DataGridView();
            label5 = new Label();
            button5 = new Button();
            label6 = new Label();
            label7 = new Label();
            button6 = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.Blue;
            label1.Font = new Font("Consolas", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(976, 84);
            label1.TabIndex = 0;
            label1.Text = "🎓 COURSE MANAGEMENT\r\n      Add,Update,Search and Delete";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("Consolas", 15.75F);
            groupBox1.Location = new Point(12, 98);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(546, 223);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Course Details";
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Consolas", 15.75F);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(178, 159);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(304, 32);
            comboBox1.TabIndex = 5;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Consolas", 15.75F);
            textBox2.Location = new Point(178, 91);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(304, 32);
            textBox2.TabIndex = 4;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Consolas", 15.75F);
            textBox1.Location = new Point(178, 27);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(304, 32);
            textBox1.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Consolas", 15.75F);
            label4.Location = new Point(26, 167);
            label4.Name = "label4";
            label4.Size = new Size(154, 24);
            label4.TabIndex = 2;
            label4.Text = "Course Level";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Consolas", 15.75F);
            label3.Location = new Point(26, 99);
            label3.Name = "label3";
            label3.Size = new Size(142, 24);
            label3.TabIndex = 1;
            label3.Text = "Course Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Consolas", 15.75F);
            label2.Location = new Point(26, 35);
            label2.Name = "label2";
            label2.Size = new Size(142, 24);
            label2.TabIndex = 0;
            label2.Text = "Course Code";
            // 
            // button1
            // 
            button1.Font = new Font("Consolas", 15.75F);
            button1.Location = new Point(730, 98);
            button1.Name = "button1";
            button1.Size = new Size(258, 41);
            button1.TabIndex = 2;
            button1.Text = "➕ Add Course";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Consolas", 15.75F);
            button2.Location = new Point(730, 163);
            button2.Name = "button2";
            button2.Size = new Size(258, 41);
            button2.TabIndex = 3;
            button2.Text = "📝  Update Course";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Consolas", 15.75F);
            button3.Location = new Point(730, 221);
            button3.Name = "button3";
            button3.Size = new Size(258, 41);
            button3.TabIndex = 4;
            button3.Text = "❌ Delete Course";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Font = new Font("Consolas", 15.75F);
            button4.Location = new Point(730, 328);
            button4.Name = "button4";
            button4.Size = new Size(258, 41);
            button4.TabIndex = 5;
            button4.Text = "🔎 Search Course";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // textBox3
            // 
            textBox3.BackColor = Color.White;
            textBox3.Font = new Font("Consolas", 15.75F);
            textBox3.ForeColor = Color.Black;
            textBox3.Location = new Point(337, 337);
            textBox3.Name = "textBox3";
            textBox3.PlaceholderText = "Enter Course Code Or Name...";
            textBox3.Size = new Size(370, 32);
            textBox3.TabIndex = 6;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 375);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(976, 182);
            dataGridView1.TabIndex = 7;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label5
            // 
            label5.BackColor = Color.Blue;
            label5.Font = new Font("Consolas", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(12, 334);
            label5.Name = "label5";
            label5.Size = new Size(132, 37);
            label5.TabIndex = 8;
            label5.Text = "Search";
            // 
            // button5
            // 
            button5.Font = new Font("Consolas", 15.75F);
            button5.Location = new Point(730, 280);
            button5.Name = "button5";
            button5.Size = new Size(258, 41);
            button5.TabIndex = 9;
            button5.Text = "♻ CLEAR";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Consolas", 15.75F);
            label6.Location = new Point(12, 576);
            label6.Name = "label6";
            label6.Size = new Size(406, 24);
            label6.TabIndex = 6;
            label6.Text = "Total Number Of Courses Available";
            // 
            // label7
            // 
            label7.BorderStyle = BorderStyle.FixedSingle;
            label7.Font = new Font("Consolas", 15.75F);
            label7.Location = new Point(424, 576);
            label7.Name = "label7";
            label7.Size = new Size(115, 24);
            label7.TabIndex = 10;
            // 
            // button6
            // 
            button6.Font = new Font("Consolas", 15.75F);
            button6.Location = new Point(730, 568);
            button6.Name = "button6";
            button6.Size = new Size(258, 69);
            button6.TabIndex = 11;
            button6.Text = "DASHBOARD";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // CourseManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(224, 224, 224);
            ClientSize = new Size(1012, 649);
            Controls.Add(button6);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(button5);
            Controls.Add(label5);
            Controls.Add(dataGridView1);
            Controls.Add(textBox3);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "CourseManagement";
            Text = "CourseManagement";
            Load += CourseManagement_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private ComboBox comboBox1;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label label4;
        private Label label3;
        private Label label2;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private TextBox textBox3;
        private DataGridView dataGridView1;
        private Label label5;
        private Button button5;
        private Label label6;
        private Label label7;
        private Button button6;
    }
}