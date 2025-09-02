namespace StudentAttendanceSys.Forms.FacultyForm.AttendanceForm
{
    partial class Attendance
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
            this.fp_Students = new System.Windows.Forms.FlowLayoutPanel();
            this.lbl_courseName = new System.Windows.Forms.Label();
            this.lbl_courseCode = new System.Windows.Forms.Label();
            this.lbl_studnetCount = new System.Windows.Forms.Label();
            this.lbl_departments = new System.Windows.Forms.Label();
            this.lbl_Date = new System.Windows.Forms.Label();
            this.lbl_header = new System.Windows.Forms.Label();
            this.Btn_addLec = new System.Windows.Forms.Button();
            this.Btn_exit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // fp_Students
            // 
            this.fp_Students.AutoScroll = true;
            this.fp_Students.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.fp_Students.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.fp_Students.Location = new System.Drawing.Point(16, 133);
            this.fp_Students.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.fp_Students.Name = "fp_Students";
            this.fp_Students.Size = new System.Drawing.Size(997, 514);
            this.fp_Students.TabIndex = 0;
            // 
            // lbl_courseName
            // 
            this.lbl_courseName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_courseName.AutoSize = true;
            this.lbl_courseName.Location = new System.Drawing.Point(817, 55);
            this.lbl_courseName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_courseName.Name = "lbl_courseName";
            this.lbl_courseName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbl_courseName.Size = new System.Drawing.Size(67, 16);
            this.lbl_courseName.TabIndex = 0;
            this.lbl_courseName.Text = "اسم الكورس";
            this.lbl_courseName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_courseCode
            // 
            this.lbl_courseCode.AutoSize = true;
            this.lbl_courseCode.Location = new System.Drawing.Point(853, 82);
            this.lbl_courseCode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_courseCode.Name = "lbl_courseCode";
            this.lbl_courseCode.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbl_courseCode.Size = new System.Drawing.Size(69, 16);
            this.lbl_courseCode.TabIndex = 0;
            this.lbl_courseCode.Text = "كود الكورس";
            this.lbl_courseCode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_studnetCount
            // 
            this.lbl_studnetCount.AutoSize = true;
            this.lbl_studnetCount.Location = new System.Drawing.Point(77, 82);
            this.lbl_studnetCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_studnetCount.Name = "lbl_studnetCount";
            this.lbl_studnetCount.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbl_studnetCount.Size = new System.Drawing.Size(60, 16);
            this.lbl_studnetCount.TabIndex = 0;
            this.lbl_studnetCount.Text = "عدد الطلاب ";
            this.lbl_studnetCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_departments
            // 
            this.lbl_departments.AutoSize = true;
            this.lbl_departments.Location = new System.Drawing.Point(80, 55);
            this.lbl_departments.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_departments.Name = "lbl_departments";
            this.lbl_departments.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbl_departments.Size = new System.Drawing.Size(42, 16);
            this.lbl_departments.TabIndex = 0;
            this.lbl_departments.Text = "الاقسام";
            this.lbl_departments.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Date
            // 
            this.lbl_Date.AutoSize = true;
            this.lbl_Date.Location = new System.Drawing.Point(52, 672);
            this.lbl_Date.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Date.Name = "lbl_Date";
            this.lbl_Date.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbl_Date.Size = new System.Drawing.Size(85, 16);
            this.lbl_Date.TabIndex = 0;
            this.lbl_Date.Text = "تاريخ المحاضرة";
            this.lbl_Date.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_header
            // 
            this.lbl_header.BackColor = System.Drawing.Color.SlateGray;
            this.lbl_header.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbl_header.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbl_header.ForeColor = System.Drawing.Color.White;
            this.lbl_header.Location = new System.Drawing.Point(0, 0);
            this.lbl_header.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_header.Name = "lbl_header";
            this.lbl_header.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbl_header.Size = new System.Drawing.Size(1029, 39);
            this.lbl_header.TabIndex = 2;
            this.lbl_header.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Btn_addLec
            // 
            this.Btn_addLec.BackColor = System.Drawing.Color.SlateGray;
            this.Btn_addLec.FlatAppearance.BorderColor = System.Drawing.Color.SlateGray;
            this.Btn_addLec.FlatAppearance.BorderSize = 5;
            this.Btn_addLec.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_addLec.ForeColor = System.Drawing.Color.White;
            this.Btn_addLec.Location = new System.Drawing.Point(792, 655);
            this.Btn_addLec.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Btn_addLec.Name = "Btn_addLec";
            this.Btn_addLec.Size = new System.Drawing.Size(200, 53);
            this.Btn_addLec.TabIndex = 5;
            this.Btn_addLec.Text = "حفظ المحاضرة";
            this.Btn_addLec.UseVisualStyleBackColor = false;
            this.Btn_addLec.Click += new System.EventHandler(this.Btn_addLec_Click);
            // 
            // Btn_exit
            // 
            this.Btn_exit.BackColor = System.Drawing.Color.Transparent;
            this.Btn_exit.FlatAppearance.BorderColor = System.Drawing.Color.SlateGray;
            this.Btn_exit.FlatAppearance.BorderSize = 5;
            this.Btn_exit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_exit.Location = new System.Drawing.Point(572, 655);
            this.Btn_exit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Btn_exit.Name = "Btn_exit";
            this.Btn_exit.Size = new System.Drawing.Size(200, 53);
            this.Btn_exit.TabIndex = 5;
            this.Btn_exit.Text = "الغاء المحاضرة";
            this.Btn_exit.UseVisualStyleBackColor = false;
            this.Btn_exit.Click += new System.EventHandler(this.Btn_exit_Click);
            // 
            // Attendance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1029, 719);
            this.Controls.Add(this.Btn_exit);
            this.Controls.Add(this.Btn_addLec);
            this.Controls.Add(this.lbl_header);
            this.Controls.Add(this.lbl_Date);
            this.Controls.Add(this.lbl_departments);
            this.Controls.Add(this.lbl_studnetCount);
            this.Controls.Add(this.lbl_courseCode);
            this.Controls.Add(this.lbl_courseName);
            this.Controls.Add(this.fp_Students);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Attendance";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AttendanceForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel fp_Students;
        private System.Windows.Forms.Label lbl_courseName;
        private System.Windows.Forms.Label lbl_courseCode;
        private System.Windows.Forms.Label lbl_studnetCount;
        private System.Windows.Forms.Label lbl_departments;
        private System.Windows.Forms.Label lbl_Date;
        private System.Windows.Forms.Label lbl_header;
        private System.Windows.Forms.Button Btn_addLec;
        private System.Windows.Forms.Button Btn_exit;
    }
}