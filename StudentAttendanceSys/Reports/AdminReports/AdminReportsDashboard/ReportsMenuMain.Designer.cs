namespace StudentAttendanceSys.Reports.AdminReports.AdminReportsDashboard
{
    partial class ReportsMenuMain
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
            this.label2 = new System.Windows.Forms.Label();
            this.fullStudentReport = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.SlateGray;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(792, 32);
            this.label2.TabIndex = 12;
            this.label2.Text = "الـتقـاريـر";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // fullStudentReport
            // 
            this.fullStudentReport.BackColor = System.Drawing.Color.SlateGray;
            this.fullStudentReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.fullStudentReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fullStudentReport.ForeColor = System.Drawing.Color.White;
            this.fullStudentReport.Location = new System.Drawing.Point(259, 186);
            this.fullStudentReport.Name = "fullStudentReport";
            this.fullStudentReport.Size = new System.Drawing.Size(279, 42);
            this.fullStudentReport.TabIndex = 13;
            this.fullStudentReport.Text = "عرض تقرير لجميع طلاب الكليه";
            this.fullStudentReport.UseVisualStyleBackColor = false;
            this.fullStudentReport.Click += new System.EventHandler(this.fullStudentReport_Click);
            // 
            // ReportsMenuMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.fullStudentReport);
            this.Controls.Add(this.label2);
            this.Name = "ReportsMenuMain";
            this.Size = new System.Drawing.Size(792, 425);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button fullStudentReport;
    }
}
