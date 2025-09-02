namespace StudentAttendanceSys.Forms.FacultyForm.FacultyMainMenue
{
    partial class CourseList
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
            this.CourseName = new System.Windows.Forms.Label();
            this.DepartmentName = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // CourseName
            // 
            this.CourseName.AutoSize = true;
            this.CourseName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CourseName.Location = new System.Drawing.Point(14, 20);
            this.CourseName.Name = "CourseName";
            this.CourseName.Size = new System.Drawing.Size(78, 13);
            this.CourseName.TabIndex = 0;
            this.CourseName.Text = "CourseName";
            // 
            // DepartmentName
            // 
            this.DepartmentName.AutoSize = true;
            this.DepartmentName.Location = new System.Drawing.Point(7, 46);
            this.DepartmentName.Name = "DepartmentName";
            this.DepartmentName.Size = new System.Drawing.Size(90, 13);
            this.DepartmentName.TabIndex = 0;
            this.DepartmentName.Text = "DepartmentName";
            // 
            // CourseList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.Controls.Add(this.DepartmentName);
            this.Controls.Add(this.CourseName);
            this.MaximumSize = new System.Drawing.Size(200, 100);
            this.MinimumSize = new System.Drawing.Size(100, 100);
            this.Name = "CourseList";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Size = new System.Drawing.Size(100, 100);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label CourseName;
        private System.Windows.Forms.Label DepartmentName;
    }
}
