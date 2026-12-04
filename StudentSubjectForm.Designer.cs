namespace NCV_STUDENT_MARKS_AND_EXAMINATION_ELIGIBILITY_MANAGEMENT_SYSTEM
{
    partial class StudentSubjectForm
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
            button2 = new Button();
            button1 = new Button();
            label2 = new Label();
            label3 = new Label();
            comboBox2 = new ComboBox();
            comboBox1 = new ComboBox();
            groupBox2 = new GroupBox();
            dataGridView1 = new DataGridView();
            label4 = new Label();
            textBox1 = new TextBox();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.Blue;
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.Font = new Font("Malgun Gothic", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(2, 0);
            label1.Name = "label1";
            label1.Size = new Size(1272, 112);
            label1.TabIndex = 0;
            label1.Text = "🎓 Student Subject Registration";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(comboBox2);
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Font = new Font("Consolas", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(2, 126);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1260, 132);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Registration Details";
            // 
            // button2
            // 
            button2.BackColor = Color.Gray;
            button2.Font = new Font("Consolas", 18F, FontStyle.Bold);
            button2.ForeColor = Color.Black;
            button2.Location = new Point(1076, 80);
            button2.Name = "button2";
            button2.Size = new Size(178, 41);
            button2.TabIndex = 5;
            button2.Text = "♻ &Clear";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Blue;
            button1.Font = new Font("Consolas", 18F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(1076, 21);
            button1.Name = "button1";
            button1.Size = new Size(178, 41);
            button1.TabIndex = 4;
            button1.Text = "💾 Register";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 37);
            label2.Name = "label2";
            label2.Size = new Size(187, 22);
            label2.TabIndex = 2;
            label2.Text = "👨‍🎓  Select Student";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 90);
            label3.Name = "label3";
            label3.Size = new Size(181, 22);
            label3.TabIndex = 3;
            label3.Text = "📖 Select Subject";
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(207, 82);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(788, 30);
            comboBox2.TabIndex = 1;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(207, 29);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(788, 30);
            comboBox1.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridView1);
            groupBox2.Font = new Font("Consolas", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(2, 264);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1266, 301);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Registered Students";
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(10, 22);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1250, 255);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Consolas", 14.25F);
            label4.Location = new Point(12, 610);
            label4.Name = "label4";
            label4.Size = new Size(101, 22);
            label4.TabIndex = 6;
            label4.Text = "🔎 Search";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Consolas", 14.25F);
            textBox1.Location = new Point(119, 598);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Search Student Or Subject";
            textBox1.Size = new Size(283, 30);
            textBox1.TabIndex = 7;
            // 
            // button3
            // 
            button3.BackColor = Color.Blue;
            button3.Font = new Font("Consolas", 18F, FontStyle.Bold);
            button3.ForeColor = Color.White;
            button3.Location = new Point(16, 634);
            button3.Name = "button3";
            button3.Size = new Size(386, 43);
            button3.TabIndex = 8;
            button3.Text = "🔎 Search";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.Blue;
            button4.Font = new Font("Consolas", 18F, FontStyle.Bold);
            button4.ForeColor = Color.White;
            button4.Location = new Point(793, 619);
            button4.Name = "button4";
            button4.Size = new Size(157, 54);
            button4.TabIndex = 9;
            button4.Text = "📑 Update";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.Red;
            button5.Font = new Font("Consolas", 18F, FontStyle.Bold);
            button5.ForeColor = Color.White;
            button5.Location = new Point(964, 619);
            button5.Name = "button5";
            button5.Size = new Size(156, 54);
            button5.TabIndex = 10;
            button5.Text = "🚮 Delete";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.Gray;
            button6.Font = new Font("Consolas", 18F, FontStyle.Bold);
            button6.ForeColor = Color.Black;
            button6.Location = new Point(1136, 620);
            button6.Name = "button6";
            button6.Size = new Size(138, 54);
            button6.TabIndex = 11;
            button6.Text = "DashBoard";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // StudentSubjectForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1280, 685);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(textBox1);
            Controls.Add(label4);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "StudentSubjectForm";
            Text = "StudentSubjectForm";
            Load += StudentSubjectForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private Button button1;
        private Label label2;
        private Label label3;
        private ComboBox comboBox2;
        private ComboBox comboBox1;
        private Button button2;
        private GroupBox groupBox2;
        private DataGridView dataGridView1;
        private Label label4;
        private TextBox textBox1;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
    }
}