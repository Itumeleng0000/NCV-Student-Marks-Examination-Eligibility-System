namespace NCV_STUDENT_MARKS_AND_EXAMINATION_ELIGIBILITY_MANAGEMENT_SYSTEM
{
    partial class SubjectManagement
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
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            comboBox1 = new ComboBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            groupBox2 = new GroupBox();
            button4 = new Button();
            textBox3 = new TextBox();
            dataGridView1 = new DataGridView();
            button5 = new Button();
            label5 = new Label();
            label6 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.Blue;
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.Font = new Font("Lucida Console", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(0, -1);
            label1.Name = "label1";
            label1.Size = new Size(1073, 67);
            label1.TabIndex = 0;
            label1.Text = "🎓 SUBJECT MANAGEMENT";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button3);
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("Consolas", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(0, 78);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1073, 171);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "SUBJECT DETAILS";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // button3
            // 
            button3.BackColor = Color.Red;
            button3.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            button3.ForeColor = Color.White;
            button3.Location = new Point(802, 101);
            button3.Name = "button3";
            button3.Size = new Size(218, 40);
            button3.TabIndex = 8;
            button3.Text = "🚮 Delete Subject";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Blue;
            button2.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(540, 101);
            button2.Name = "button2";
            button2.Size = new Size(205, 40);
            button2.TabIndex = 7;
            button2.Text = "📝 Update Subject";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Lime;
            button1.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(282, 101);
            button1.Name = "button1";
            button1.Size = new Size(194, 40);
            button1.TabIndex = 6;
            button1.Text = "➕ Add Subject";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(572, 51);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(490, 30);
            comboBox1.TabIndex = 5;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(303, 51);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "Enter subject name";
            textBox2.Size = new Size(227, 30);
            textBox2.TabIndex = 4;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(35, 53);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Enter subject code";
            textBox1.Size = new Size(235, 30);
            textBox1.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(303, 27);
            label4.Name = "label4";
            label4.Size = new Size(130, 22);
            label4.TabIndex = 2;
            label4.Text = "Subject Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(35, 27);
            label3.Name = "label3";
            label3.Size = new Size(130, 22);
            label3.TabIndex = 1;
            label3.Text = "Subject Code";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(572, 26);
            label2.Name = "label2";
            label2.Size = new Size(70, 22);
            label2.TabIndex = 0;
            label2.Text = "Course";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(button4);
            groupBox2.Controls.Add(textBox3);
            groupBox2.Font = new Font("Consolas", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(0, 255);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1073, 85);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Search Subject";
            // 
            // button4
            // 
            button4.BackColor = Color.Blue;
            button4.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            button4.ForeColor = Color.White;
            button4.Location = new Point(704, 28);
            button4.Name = "button4";
            button4.Size = new Size(205, 40);
            button4.TabIndex = 9;
            button4.Text = "🔎 Search Subject";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(12, 34);
            textBox3.Name = "textBox3";
            textBox3.PlaceholderText = "Enter subject code or name";
            textBox3.Size = new Size(668, 30);
            textBox3.TabIndex = 9;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 346);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1073, 182);
            dataGridView1.TabIndex = 3;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // button5
            // 
            button5.BackColor = Color.Fuchsia;
            button5.Font = new Font("Consolas", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button5.ForeColor = Color.White;
            button5.Location = new Point(870, 534);
            button5.Name = "button5";
            button5.Size = new Size(203, 40);
            button5.TabIndex = 10;
            button5.Text = "DashBoard";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Consolas", 14.25F, FontStyle.Bold);
            label5.Location = new Point(12, 546);
            label5.Name = "label5";
            label5.Size = new Size(250, 22);
            label5.TabIndex = 9;
            label5.Text = "Total Number Of Subjects";
            // 
            // label6
            // 
            label6.BorderStyle = BorderStyle.FixedSingle;
            label6.Font = new Font("Consolas", 14.25F, FontStyle.Bold);
            label6.Location = new Point(268, 534);
            label6.Name = "label6";
            label6.Size = new Size(96, 33);
            label6.TabIndex = 10;
            // 
            // SubjectManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1074, 580);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(button5);
            Controls.Add(dataGridView1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "SubjectManagement";
            Text = "SubjectManagement";
            Load += SubjectManagement_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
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
        private Button button3;
        private Button button2;
        private Button button1;
        private GroupBox groupBox2;
        private Button button4;
        private TextBox textBox3;
        private DataGridView dataGridView1;
        private Button button5;
        private Label label5;
        private Label label6;
    }
}