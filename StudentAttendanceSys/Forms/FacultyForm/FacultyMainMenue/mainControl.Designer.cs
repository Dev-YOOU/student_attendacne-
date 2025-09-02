namespace StudentAttendanceSys.Forms.FacultyForm.FacultyMainMenue
{
    partial class mainControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pf_courses = new System.Windows.Forms.FlowLayoutPanel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lbl_departments = new System.Windows.Forms.Label();
            this.lbl_studnetCount = new System.Windows.Forms.Label();
            this.lbl_courseCode = new System.Windows.Forms.Label();
            this.lbl_courseName = new System.Windows.Forms.Label();
            this.lbl_courseID = new System.Windows.Forms.Label();
            this.lectures_dataview = new System.Windows.Forms.DataGridView();
            this.lectureIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lectureNumberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lectureInfoBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.label3 = new System.Windows.Forms.Label();
            this.Btn_addLec = new System.Windows.Forms.Button();
            this.lectureInfoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lectures_dataview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lectureInfoBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lectureInfoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.Location = new System.Drawing.Point(368, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(432, 460);
            this.panel1.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.SlateGray;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(0, 287);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(429, 32);
            this.label2.TabIndex = 0;
            this.label2.Text = "تفاصيل الكورس";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.pf_courses);
            this.groupBox1.Location = new System.Drawing.Point(368, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(432, 286);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.SlateGray;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(3, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(426, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "المقررات";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pf_courses
            // 
            this.pf_courses.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pf_courses.Location = new System.Drawing.Point(3, 44);
            this.pf_courses.Name = "pf_courses";
            this.pf_courses.Size = new System.Drawing.Size(426, 239);
            this.pf_courses.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lbl_departments);
            this.groupBox2.Controls.Add(this.lbl_studnetCount);
            this.groupBox2.Controls.Add(this.lbl_courseCode);
            this.groupBox2.Controls.Add(this.lbl_courseName);
            this.groupBox2.Controls.Add(this.lbl_courseID);
            this.groupBox2.Location = new System.Drawing.Point(371, 322);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(426, 125);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            // 
            // lbl_departments
            // 
            this.lbl_departments.AutoSize = true;
            this.lbl_departments.Location = new System.Drawing.Point(52, 27);
            this.lbl_departments.Name = "lbl_departments";
            this.lbl_departments.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbl_departments.Size = new System.Drawing.Size(46, 13);
            this.lbl_departments.TabIndex = 0;
            this.lbl_departments.Text = "الاقسام :";
            this.lbl_departments.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_studnetCount
            // 
            this.lbl_studnetCount.AutoSize = true;
            this.lbl_studnetCount.Location = new System.Drawing.Point(52, 54);
            this.lbl_studnetCount.Name = "lbl_studnetCount";
            this.lbl_studnetCount.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbl_studnetCount.Size = new System.Drawing.Size(61, 13);
            this.lbl_studnetCount.TabIndex = 0;
            this.lbl_studnetCount.Text = "عدد الطلاب :";
            // 
            // lbl_courseCode
            // 
            this.lbl_courseCode.AutoSize = true;
            this.lbl_courseCode.Location = new System.Drawing.Point(215, 54);
            this.lbl_courseCode.Name = "lbl_courseCode";
            this.lbl_courseCode.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbl_courseCode.Size = new System.Drawing.Size(61, 13);
            this.lbl_courseCode.TabIndex = 0;
            this.lbl_courseCode.Text = "كود الكورس";
            // 
            // lbl_courseName
            // 
            this.lbl_courseName.AutoSize = true;
            this.lbl_courseName.Location = new System.Drawing.Point(251, 27);
            this.lbl_courseName.Name = "lbl_courseName";
            this.lbl_courseName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbl_courseName.Size = new System.Drawing.Size(63, 13);
            this.lbl_courseName.TabIndex = 0;
            this.lbl_courseName.Text = "اسم الكورس:";
            this.lbl_courseName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_courseID
            // 
            this.lbl_courseID.AutoSize = true;
            this.lbl_courseID.Location = new System.Drawing.Point(324, 54);
            this.lbl_courseID.Name = "lbl_courseID";
            this.lbl_courseID.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbl_courseID.Size = new System.Drawing.Size(62, 13);
            this.lbl_courseID.TabIndex = 0;
            this.lbl_courseID.Text = "رقم الكورس:";
            // 
            // lectures_dataview
            // 
            this.lectures_dataview.AutoGenerateColumns = false;
            this.lectures_dataview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.lectures_dataview.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.lectureIDDataGridViewTextBoxColumn,
            this.lectureNumberDataGridViewTextBoxColumn,
            this.dateDataGridViewTextBoxColumn});
            this.lectures_dataview.DataSource = this.lectureInfoBindingSource1;
            this.lectures_dataview.Location = new System.Drawing.Point(14, 46);
            this.lectures_dataview.Name = "lectures_dataview";
            this.lectures_dataview.Size = new System.Drawing.Size(348, 341);
            this.lectures_dataview.TabIndex = 3;
            // 
            // lectureIDDataGridViewTextBoxColumn
            // 
            this.lectureIDDataGridViewTextBoxColumn.DataPropertyName = "LectureID";
            this.lectureIDDataGridViewTextBoxColumn.HeaderText = "معرف المحاضرة";
            this.lectureIDDataGridViewTextBoxColumn.Name = "lectureIDDataGridViewTextBoxColumn";
            // 
            // lectureNumberDataGridViewTextBoxColumn
            // 
            this.lectureNumberDataGridViewTextBoxColumn.DataPropertyName = "LectureNumber";
            this.lectureNumberDataGridViewTextBoxColumn.HeaderText = "رقم المحاضرة";
            this.lectureNumberDataGridViewTextBoxColumn.Name = "lectureNumberDataGridViewTextBoxColumn";
            // 
            // dateDataGridViewTextBoxColumn
            // 
            this.dateDataGridViewTextBoxColumn.DataPropertyName = "Date";
            this.dateDataGridViewTextBoxColumn.HeaderText = "التاريخ";
            this.dateDataGridViewTextBoxColumn.Name = "dateDataGridViewTextBoxColumn";
            // 
            // lectureInfoBindingSource1
            // 
            this.lectureInfoBindingSource1.DataSource = typeof(StudentAttendanceSys.Models.LectureInfo);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.SlateGray;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(15, 10);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(348, 32);
            this.label3.TabIndex = 0;
            this.label3.Text = "تفاصيل الكورس";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Btn_addLec
            // 
            this.Btn_addLec.BackColor = System.Drawing.Color.Transparent;
            this.Btn_addLec.FlatAppearance.BorderColor = System.Drawing.Color.SlateGray;
            this.Btn_addLec.FlatAppearance.BorderSize = 5;
            this.Btn_addLec.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_addLec.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Btn_addLec.Location = new System.Drawing.Point(14, 390);
            this.Btn_addLec.Name = "Btn_addLec";
            this.Btn_addLec.Size = new System.Drawing.Size(348, 43);
            this.Btn_addLec.TabIndex = 4;
            this.Btn_addLec.Text = "اضافة محاضرة";
            this.Btn_addLec.UseVisualStyleBackColor = false;
            this.Btn_addLec.Click += new System.EventHandler(this.Btn_addLec_Click);
            // 
            // lectureInfoBindingSource
            // 
            this.lectureInfoBindingSource.DataSource = typeof(StudentAttendanceSys.Models.LectureInfo);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = global::StudentAttendanceSys.Properties.Resources.square_plus_regular;
            this.pictureBox1.Location = new System.Drawing.Point(227, 397);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(25, 28);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // mainControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.Btn_addLec);
            this.Controls.Add(this.lectures_dataview);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.panel1);
            this.Name = "mainControl";
            this.Size = new System.Drawing.Size(800, 460);
            this.panel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lectures_dataview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lectureInfoBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lectureInfoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.FlowLayoutPanel pf_courses;
        private System.Windows.Forms.DataGridView lectures_dataview;
        private System.Windows.Forms.Label lbl_courseID;
        private System.Windows.Forms.Label lbl_departments;
        private System.Windows.Forms.Label lbl_studnetCount;
        private System.Windows.Forms.Label lbl_courseCode;
        private System.Windows.Forms.Label lbl_courseName;
        private System.Windows.Forms.Button Btn_addLec;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.BindingSource lectureInfoBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn lectureIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn lectureNumberDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dateDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource lectureInfoBindingSource1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
