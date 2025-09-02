namespace StudentAttendanceSys.Forms.FacultyForm.AttendanceForm
{
    partial class studentList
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
            this.lbl_studentID = new System.Windows.Forms.Label();
            this.lbl_studentName = new System.Windows.Forms.Label();
            this.lbl_studentDepartment = new System.Windows.Forms.Label();
            this.Present = new System.Windows.Forms.RadioButton();
            this.Apsend = new System.Windows.Forms.RadioButton();
            this.Note = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbl_studentID
            // 
            this.lbl_studentID.AutoSize = true;
            this.lbl_studentID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_studentID.ForeColor = System.Drawing.Color.White;
            this.lbl_studentID.Location = new System.Drawing.Point(655, 39);
            this.lbl_studentID.Name = "lbl_studentID";
            this.lbl_studentID.Size = new System.Drawing.Size(64, 13);
            this.lbl_studentID.TabIndex = 0;
            this.lbl_studentID.Text = "رقم الطالب";
            // 
            // lbl_studentName
            // 
            this.lbl_studentName.AutoSize = true;
            this.lbl_studentName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_studentName.ForeColor = System.Drawing.Color.White;
            this.lbl_studentName.Location = new System.Drawing.Point(557, 39);
            this.lbl_studentName.Name = "lbl_studentName";
            this.lbl_studentName.Size = new System.Drawing.Size(69, 13);
            this.lbl_studentName.TabIndex = 0;
            this.lbl_studentName.Text = "اسم الطالب ";
            // 
            // lbl_studentDepartment
            // 
            this.lbl_studentDepartment.AutoSize = true;
            this.lbl_studentDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_studentDepartment.ForeColor = System.Drawing.Color.White;
            this.lbl_studentDepartment.Location = new System.Drawing.Point(275, 39);
            this.lbl_studentDepartment.Name = "lbl_studentDepartment";
            this.lbl_studentDepartment.Size = new System.Drawing.Size(37, 13);
            this.lbl_studentDepartment.TabIndex = 0;
            this.lbl_studentDepartment.Text = "القسم";
            // 
            // Present
            // 
            this.Present.AutoSize = true;
            this.Present.CheckAlign = System.Drawing.ContentAlignment.TopCenter;
            this.Present.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Present.ForeColor = System.Drawing.Color.White;
            this.Present.Location = new System.Drawing.Point(177, 30);
            this.Present.Name = "Present";
            this.Present.Size = new System.Drawing.Size(40, 30);
            this.Present.TabIndex = 1;
            this.Present.TabStop = true;
            this.Present.Text = "حاضر";
            this.Present.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.Present.UseVisualStyleBackColor = true;
            // 
            // Apsend
            // 
            this.Apsend.AutoSize = true;
            this.Apsend.CheckAlign = System.Drawing.ContentAlignment.TopCenter;
            this.Apsend.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Apsend.ForeColor = System.Drawing.Color.White;
            this.Apsend.Location = new System.Drawing.Point(219, 30);
            this.Apsend.Name = "Apsend";
            this.Apsend.Size = new System.Drawing.Size(38, 30);
            this.Apsend.TabIndex = 1;
            this.Apsend.TabStop = true;
            this.Apsend.Text = "غائب";
            this.Apsend.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.Apsend.UseVisualStyleBackColor = true;
            // 
            // Note
            // 
            this.Note.Location = new System.Drawing.Point(18, 32);
            this.Note.Name = "Note";
            this.Note.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Note.Size = new System.Drawing.Size(127, 20);
            this.Note.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(63, 60);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 13);
            this.label4.TabIndex = 0;
            this.label4.Text = "ملاحظات";
            // 
            // studentList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SlateGray;
            this.Controls.Add(this.Note);
            this.Controls.Add(this.Apsend);
            this.Controls.Add(this.Present);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lbl_studentDepartment);
            this.Controls.Add(this.lbl_studentName);
            this.Controls.Add(this.lbl_studentID);
            this.Name = "studentList";
            this.Size = new System.Drawing.Size(735, 101);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_studentID;
        private System.Windows.Forms.Label lbl_studentName;
        private System.Windows.Forms.Label lbl_studentDepartment;
        private System.Windows.Forms.RadioButton Present;
        private System.Windows.Forms.RadioButton Apsend;
        private System.Windows.Forms.TextBox Note;
        private System.Windows.Forms.Label label4;
    }
}
