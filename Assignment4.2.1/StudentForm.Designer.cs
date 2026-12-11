namespace Assignment4._2._1
{
    partial class StudentForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tableLayoutPanel1 = new TableLayoutPanel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            LabelStudentID = new Label();
            this.txtStudentID = new TextBox();
            LabelStudentName = new Label();
            this.txtStudentName = new TextBox();
            LabelGPA = new Label();
            txtGPA = new TextBox();
            dataGridView1 = new DataGridView();
            studentBindingSource = new BindingSource(components);
            studentIdDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            studentNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            gPADataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            tableLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)studentBindingSource).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40.5F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 59.5F));
            tableLayoutPanel1.Controls.Add(flowLayoutPanel1, 0, 0);
            tableLayoutPanel1.Controls.Add(dataGridView1, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 88F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12F));
            tableLayoutPanel1.Size = new Size(800, 450);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoSize = true;
            flowLayoutPanel1.BorderStyle = BorderStyle.FixedSingle;
            flowLayoutPanel1.Controls.Add(LabelStudentID);
            flowLayoutPanel1.Controls.Add(this.txtStudentID);
            flowLayoutPanel1.Controls.Add(LabelStudentName);
            flowLayoutPanel1.Controls.Add(this.txtStudentName);
            flowLayoutPanel1.Controls.Add(LabelGPA);
            flowLayoutPanel1.Controls.Add(txtGPA);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Location = new Point(3, 3);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(318, 390);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // LabelStudentID
            // 
            LabelStudentID.AutoSize = true;
            LabelStudentID.Location = new Point(3, 0);
            LabelStudentID.Name = "LabelStudentID";
            LabelStudentID.Size = new Size(59, 15);
            LabelStudentID.TabIndex = 0;
            LabelStudentID.Text = "StudentID";
            // 
            // txtStudentID
            // 
            this.txtStudentID.Location = new Point(3, 18);
            this.txtStudentID.Name = "txtStudentID";
            this.txtStudentID.Size = new Size(392, 23);
            this.txtStudentID.TabIndex = 1;
            // 
            // LabelStudentName
            // 
            LabelStudentName.AutoSize = true;
            LabelStudentName.Location = new Point(3, 44);
            LabelStudentName.Name = "LabelStudentName";
            LabelStudentName.Size = new Size(83, 15);
            LabelStudentName.TabIndex = 2;
            LabelStudentName.Text = "Student Name";
            // 
            // txtStudentName
            // 
            this.txtStudentName.Location = new Point(3, 62);
            this.txtStudentName.Name = "txtStudentName";
            this.txtStudentName.Size = new Size(394, 23);
            this.txtStudentName.TabIndex = 3;
            // 
            // LabelGPA
            // 
            LabelGPA.AutoSize = true;
            LabelGPA.Location = new Point(3, 88);
            LabelGPA.Name = "LabelGPA";
            LabelGPA.Size = new Size(29, 15);
            LabelGPA.TabIndex = 4;
            LabelGPA.Text = "GPA";
            // 
            // txtGPA
            // 
            txtGPA.Location = new Point(3, 106);
            txtGPA.Name = "txtGPA";
            txtGPA.Size = new Size(393, 23);
            txtGPA.TabIndex = 5;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { studentIdDataGridViewTextBoxColumn, studentNameDataGridViewTextBoxColumn, gPADataGridViewTextBoxColumn });
            dataGridView1.DataSource = studentBindingSource;
            dataGridView1.Location = new Point(327, 3);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(470, 390);
            dataGridView1.TabIndex = 1;
            // 
            // studentBindingSource
            // 
            studentBindingSource.DataSource = typeof(Student);
            // 
            // studentIdDataGridViewTextBoxColumn
            // 
            studentIdDataGridViewTextBoxColumn.DataPropertyName = "StudentId";
            studentIdDataGridViewTextBoxColumn.HeaderText = "StudentId";
            studentIdDataGridViewTextBoxColumn.Name = "studentIdDataGridViewTextBoxColumn";
            // 
            // studentNameDataGridViewTextBoxColumn
            // 
            studentNameDataGridViewTextBoxColumn.DataPropertyName = "StudentName";
            studentNameDataGridViewTextBoxColumn.HeaderText = "StudentName";
            studentNameDataGridViewTextBoxColumn.Name = "studentNameDataGridViewTextBoxColumn";
            // 
            // gPADataGridViewTextBoxColumn
            // 
            gPADataGridViewTextBoxColumn.DataPropertyName = "GPA";
            gPADataGridViewTextBoxColumn.HeaderText = "GPA";
            gPADataGridViewTextBoxColumn.Name = "gPADataGridViewTextBoxColumn";
            // 
            // StudentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tableLayoutPanel1);
            Name = "StudentForm";
            Text = "Student";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)studentBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label LabelStudentID;
        private TextBox textBox1;
        private Label LabelStudentName;
        private TextBox textBox2;
        private Label LabelGPA;
        private TextBox txtGPA;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn studentIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn studentNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn gPADataGridViewTextBoxColumn;
        private BindingSource studentBindingSource;
    }
}
