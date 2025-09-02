namespace StudentAttendanceSys.Forms.AdminForms.AdminDashboard
{
    partial class AdminDashboardForm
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
            this.sideMenu = new System.Windows.Forms.Panel();
            this.aboutUC = new System.Windows.Forms.Button();
            this.exit = new System.Windows.Forms.Button();
            this.studentMUCBtn = new System.Windows.Forms.Button();
            this.reportUCBtn = new System.Windows.Forms.Button();
            this.subjectMUCBtn = new System.Windows.Forms.Button();
            this.departmentMUCBtn = new System.Windows.Forms.Button();
            this.facultyMUCBtn = new System.Windows.Forms.Button();
            this.panelContainer = new System.Windows.Forms.Panel();
            this.adminStatusStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.userNamrToolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.sideMenu.SuspendLayout();
            this.adminStatusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // sideMenu
            // 
            this.sideMenu.BackColor = System.Drawing.Color.WhiteSmoke;
            this.sideMenu.Controls.Add(this.aboutUC);
            this.sideMenu.Controls.Add(this.exit);
            this.sideMenu.Controls.Add(this.studentMUCBtn);
            this.sideMenu.Controls.Add(this.reportUCBtn);
            this.sideMenu.Controls.Add(this.subjectMUCBtn);
            this.sideMenu.Controls.Add(this.departmentMUCBtn);
            this.sideMenu.Controls.Add(this.facultyMUCBtn);
            this.sideMenu.Dock = System.Windows.Forms.DockStyle.Right;
            this.sideMenu.Location = new System.Drawing.Point(792, 0);
            this.sideMenu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.sideMenu.Name = "sideMenu";
            this.sideMenu.Size = new System.Drawing.Size(189, 453);
            this.sideMenu.TabIndex = 0;
            // 
            // aboutUC
            // 
            this.aboutUC.BackColor = System.Drawing.Color.SlateGray;
            this.aboutUC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.aboutUC.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.aboutUC.ForeColor = System.Drawing.Color.White;
            this.aboutUC.Image = global::StudentAttendanceSys.Properties.Resources.info_button;
            this.aboutUC.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.aboutUC.Location = new System.Drawing.Point(0, 338);
            this.aboutUC.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.aboutUC.Name = "aboutUC";
            this.aboutUC.Padding = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.aboutUC.Size = new System.Drawing.Size(195, 50);
            this.aboutUC.TabIndex = 0;
            this.aboutUC.Text = "حول";
            this.aboutUC.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.aboutUC.UseVisualStyleBackColor = false;
            this.aboutUC.Click += new System.EventHandler(this.aboutUC_Click);
            this.aboutUC.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_Click);
            // 
            // exit
            // 
            this.exit.BackColor = System.Drawing.Color.SlateGray;
            this.exit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.exit.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exit.ForeColor = System.Drawing.Color.White;
            this.exit.Image = global::StudentAttendanceSys.Properties.Resources.logout;
            this.exit.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.exit.Location = new System.Drawing.Point(0, 404);
            this.exit.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.exit.Name = "exit";
            this.exit.Padding = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.exit.Size = new System.Drawing.Size(195, 50);
            this.exit.TabIndex = 6;
            this.exit.Text = "خروج";
            this.exit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.exit.UseVisualStyleBackColor = false;
            this.exit.Click += new System.EventHandler(this.exit_Click);
            // 
            // studentMUCBtn
            // 
            this.studentMUCBtn.BackColor = System.Drawing.Color.SlateGray;
            this.studentMUCBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.studentMUCBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.studentMUCBtn.ForeColor = System.Drawing.Color.White;
            this.studentMUCBtn.Image = global::StudentAttendanceSys.Properties.Resources.Students_management;
            this.studentMUCBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.studentMUCBtn.Location = new System.Drawing.Point(0, -1);
            this.studentMUCBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.studentMUCBtn.Name = "studentMUCBtn";
            this.studentMUCBtn.Padding = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.studentMUCBtn.Size = new System.Drawing.Size(195, 50);
            this.studentMUCBtn.TabIndex = 1;
            this.studentMUCBtn.Text = "إدارة الطلاب";
            this.studentMUCBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.studentMUCBtn.UseVisualStyleBackColor = false;
            this.studentMUCBtn.Click += new System.EventHandler(this.studentMUCBtn_Click);
            this.studentMUCBtn.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_Click);
            // 
            // reportUCBtn
            // 
            this.reportUCBtn.BackColor = System.Drawing.Color.SlateGray;
            this.reportUCBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.reportUCBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reportUCBtn.ForeColor = System.Drawing.Color.White;
            this.reportUCBtn.Image = global::StudentAttendanceSys.Properties.Resources.report;
            this.reportUCBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.reportUCBtn.Location = new System.Drawing.Point(0, 244);
            this.reportUCBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.reportUCBtn.Name = "reportUCBtn";
            this.reportUCBtn.Padding = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.reportUCBtn.Size = new System.Drawing.Size(195, 50);
            this.reportUCBtn.TabIndex = 5;
            this.reportUCBtn.Text = "التقارير";
            this.reportUCBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.reportUCBtn.UseVisualStyleBackColor = false;
            this.reportUCBtn.Click += new System.EventHandler(this.reportUCBtn_Click);
            this.reportUCBtn.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_Click);
            // 
            // subjectMUCBtn
            // 
            this.subjectMUCBtn.BackColor = System.Drawing.Color.SlateGray;
            this.subjectMUCBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.subjectMUCBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.subjectMUCBtn.ForeColor = System.Drawing.Color.White;
            this.subjectMUCBtn.Image = global::StudentAttendanceSys.Properties.Resources.subject_management;
            this.subjectMUCBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.subjectMUCBtn.Location = new System.Drawing.Point(0, 62);
            this.subjectMUCBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.subjectMUCBtn.Name = "subjectMUCBtn";
            this.subjectMUCBtn.Padding = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.subjectMUCBtn.Size = new System.Drawing.Size(195, 50);
            this.subjectMUCBtn.TabIndex = 2;
            this.subjectMUCBtn.Text = "إدارة المواد";
            this.subjectMUCBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.subjectMUCBtn.UseVisualStyleBackColor = false;
            this.subjectMUCBtn.Click += new System.EventHandler(this.subjectMUCBtn_Click);
            this.subjectMUCBtn.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_Click);
            // 
            // departmentMUCBtn
            // 
            this.departmentMUCBtn.BackColor = System.Drawing.Color.SlateGray;
            this.departmentMUCBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.departmentMUCBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.departmentMUCBtn.ForeColor = System.Drawing.Color.White;
            this.departmentMUCBtn.Image = global::StudentAttendanceSys.Properties.Resources.Department_management;
            this.departmentMUCBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.departmentMUCBtn.Location = new System.Drawing.Point(0, 183);
            this.departmentMUCBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.departmentMUCBtn.Name = "departmentMUCBtn";
            this.departmentMUCBtn.Padding = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.departmentMUCBtn.Size = new System.Drawing.Size(195, 50);
            this.departmentMUCBtn.TabIndex = 4;
            this.departmentMUCBtn.Text = "إدارة الاقسام";
            this.departmentMUCBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.departmentMUCBtn.UseVisualStyleBackColor = false;
            this.departmentMUCBtn.Click += new System.EventHandler(this.departmentMUCBtn_Click);
            this.departmentMUCBtn.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_Click);
            // 
            // facultyMUCBtn
            // 
            this.facultyMUCBtn.BackColor = System.Drawing.Color.SlateGray;
            this.facultyMUCBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.facultyMUCBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.facultyMUCBtn.ForeColor = System.Drawing.Color.White;
            this.facultyMUCBtn.Image = global::StudentAttendanceSys.Properties.Resources.Faulty_management;
            this.facultyMUCBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.facultyMUCBtn.Location = new System.Drawing.Point(0, 122);
            this.facultyMUCBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.facultyMUCBtn.Name = "facultyMUCBtn";
            this.facultyMUCBtn.Padding = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.facultyMUCBtn.Size = new System.Drawing.Size(195, 50);
            this.facultyMUCBtn.TabIndex = 3;
            this.facultyMUCBtn.Text = "إدارة هيئة التدريس";
            this.facultyMUCBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.facultyMUCBtn.UseVisualStyleBackColor = false;
            this.facultyMUCBtn.Click += new System.EventHandler(this.facultyMUCBtn_Click);
            this.facultyMUCBtn.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_Click);
            // 
            // panelContainer
            // 
            this.panelContainer.BackColor = System.Drawing.Color.White;
            this.panelContainer.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelContainer.Location = new System.Drawing.Point(0, 0);
            this.panelContainer.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panelContainer.Name = "panelContainer";
            this.panelContainer.Size = new System.Drawing.Size(792, 425);
            this.panelContainer.TabIndex = 1;
            // 
            // adminStatusStrip
            // 
            this.adminStatusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.adminStatusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.userNamrToolStripStatusLabel});
            this.adminStatusStrip.Location = new System.Drawing.Point(0, 427);
            this.adminStatusStrip.Name = "adminStatusStrip";
            this.adminStatusStrip.Padding = new System.Windows.Forms.Padding(13, 0, 1, 0);
            this.adminStatusStrip.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.adminStatusStrip.Size = new System.Drawing.Size(792, 26);
            this.adminStatusStrip.TabIndex = 2;
            this.adminStatusStrip.Text = "adminStatusStrip";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(115, 20);
            this.toolStripStatusLabel1.Text = "أسم المستخدم / ";
            // 
            // userNamrToolStripStatusLabel
            // 
            this.userNamrToolStripStatusLabel.Name = "userNamrToolStripStatusLabel";
            this.userNamrToolStripStatusLabel.Size = new System.Drawing.Size(0, 20);
            // 
            // AdminDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(981, 453);
            this.Controls.Add(this.adminStatusStrip);
            this.Controls.Add(this.panelContainer);
            this.Controls.Add(this.sideMenu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.Name = "AdminDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AdminDashboardForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AdminDashboardForm_FormClosing);
            this.sideMenu.ResumeLayout(false);
            this.adminStatusStrip.ResumeLayout(false);
            this.adminStatusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel sideMenu;
        private System.Windows.Forms.Button aboutUC;
        private System.Windows.Forms.Button exit;
        private System.Windows.Forms.Button studentMUCBtn;
        private System.Windows.Forms.Button reportUCBtn;
        private System.Windows.Forms.Button subjectMUCBtn;
        private System.Windows.Forms.Button departmentMUCBtn;
        private System.Windows.Forms.Button facultyMUCBtn;
        private System.Windows.Forms.Panel panelContainer;
        private System.Windows.Forms.StatusStrip adminStatusStrip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel userNamrToolStripStatusLabel;
    }
}