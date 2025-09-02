namespace StudentAttendanceSys.Forms.FacultyForm.FacultyMainMenue
{
    partial class FacultyMainMenueForm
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
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.UserName = new System.Windows.Forms.ToolStripStatusLabel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_signOut = new System.Windows.Forms.Button();
            this.btn_Report = new System.Windows.Forms.Button();
            this.btn_atendance = new System.Windows.Forms.Button();
            this.container = new System.Windows.Forms.Panel();
            this.statusStrip1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.UserName});
            this.statusStrip1.Location = new System.Drawing.Point(0, 460);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.statusStrip1.Size = new System.Drawing.Size(984, 22);
            this.statusStrip1.TabIndex = 14;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(89, 17);
            this.toolStripStatusLabel1.Text = "أسم المستخدم / ";
            // 
            // UserName
            // 
            this.UserName.Name = "UserName";
            this.UserName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.UserName.Size = new System.Drawing.Size(0, 17);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.Controls.Add(this.btn_signOut);
            this.panel1.Controls.Add(this.btn_Report);
            this.panel1.Controls.Add(this.btn_atendance);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.Location = new System.Drawing.Point(800, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(184, 460);
            this.panel1.TabIndex = 15;
            // 
            // btn_signOut
            // 
            this.btn_signOut.BackColor = System.Drawing.Color.SlateGray;
            this.btn_signOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_signOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_signOut.ForeColor = System.Drawing.Color.White;
            this.btn_signOut.Image = global::StudentAttendanceSys.Properties.Resources.logout;
            this.btn_signOut.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_signOut.Location = new System.Drawing.Point(0, 394);
            this.btn_signOut.Name = "btn_signOut";
            this.btn_signOut.Size = new System.Drawing.Size(184, 50);
            this.btn_signOut.TabIndex = 2;
            this.btn_signOut.Text = "تسجيل الخروج";
            this.btn_signOut.UseVisualStyleBackColor = false;
            this.btn_signOut.Click += new System.EventHandler(this.btn_signOut_Click);
            // 
            // btn_Report
            // 
            this.btn_Report.BackColor = System.Drawing.Color.SlateGray;
            this.btn_Report.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Report.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Report.ForeColor = System.Drawing.Color.White;
            this.btn_Report.Image = global::StudentAttendanceSys.Properties.Resources.report;
            this.btn_Report.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_Report.Location = new System.Drawing.Point(0, 56);
            this.btn_Report.Name = "btn_Report";
            this.btn_Report.Size = new System.Drawing.Size(184, 50);
            this.btn_Report.TabIndex = 1;
            this.btn_Report.Text = "التقارير";
            this.btn_Report.UseVisualStyleBackColor = false;
            // 
            // btn_atendance
            // 
            this.btn_atendance.BackColor = System.Drawing.Color.SlateGray;
            this.btn_atendance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_atendance.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_atendance.ForeColor = System.Drawing.Color.White;
            this.btn_atendance.Image = global::StudentAttendanceSys.Properties.Resources.subject_management;
            this.btn_atendance.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_atendance.Location = new System.Drawing.Point(0, 0);
            this.btn_atendance.Name = "btn_atendance";
            this.btn_atendance.Size = new System.Drawing.Size(184, 50);
            this.btn_atendance.TabIndex = 0;
            this.btn_atendance.Text = "المقررات";
            this.btn_atendance.UseVisualStyleBackColor = false;
            this.btn_atendance.Click += new System.EventHandler(this.btn_atendance_Click);
            // 
            // container
            // 
            this.container.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.container.Dock = System.Windows.Forms.DockStyle.Fill;
            this.container.Location = new System.Drawing.Point(0, 0);
            this.container.Name = "container";
            this.container.Size = new System.Drawing.Size(800, 460);
            this.container.TabIndex = 16;
            // 
            // FacultyMainMenueForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 482);
            this.Controls.Add(this.container);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.statusStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.Name = "FacultyMainMenueForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FacultyMainMenue";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FacultyMainMenueForm_FormClosing);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel UserName;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_signOut;
        private System.Windows.Forms.Button btn_Report;
        private System.Windows.Forms.Button btn_atendance;
        private System.Windows.Forms.Panel container;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
    }
}