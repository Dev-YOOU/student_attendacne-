namespace StudentAttendanceSys.Forms.AdminForms.FacultyManagement.EditFacultyForm
{
    partial class editFacultyForm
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
            this.editFasultyBtn = new System.Windows.Forms.Button();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.inputedPhoneNumber = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.inputedEmail = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.inputedUserName = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.inputedFullName = new System.Windows.Forms.TextBox();
            this.groupBox5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // editFasultyBtn
            // 
            this.editFasultyBtn.BackColor = System.Drawing.Color.SlateGray;
            this.editFasultyBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.editFasultyBtn.ForeColor = System.Drawing.Color.White;
            this.editFasultyBtn.Location = new System.Drawing.Point(143, 179);
            this.editFasultyBtn.Name = "editFasultyBtn";
            this.editFasultyBtn.Size = new System.Drawing.Size(249, 46);
            this.editFasultyBtn.TabIndex = 14;
            this.editFasultyBtn.Text = "Edit Fasulty";
            this.editFasultyBtn.UseVisualStyleBackColor = false;
            this.editFasultyBtn.Click += new System.EventHandler(this.editFasultyBtn_Click);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.inputedPhoneNumber);
            this.groupBox5.Location = new System.Drawing.Point(267, 98);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox5.Size = new System.Drawing.Size(249, 59);
            this.groupBox5.TabIndex = 20;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "رقم الهاتف";
            // 
            // inputedPhoneNumber
            // 
            this.inputedPhoneNumber.Dock = System.Windows.Forms.DockStyle.Fill;
            this.inputedPhoneNumber.Location = new System.Drawing.Point(3, 23);
            this.inputedPhoneNumber.Name = "inputedPhoneNumber";
            this.inputedPhoneNumber.Size = new System.Drawing.Size(243, 27);
            this.inputedPhoneNumber.TabIndex = 2;
            this.inputedPhoneNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.basswordAndPhoneNumber_KeyPress);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.SlateGray;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(-8, -2);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(544, 32);
            this.label2.TabIndex = 23;
            this.label2.Text = "تعديل دكتور";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.inputedEmail);
            this.groupBox4.Location = new System.Drawing.Point(12, 98);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox4.Size = new System.Drawing.Size(249, 59);
            this.groupBox4.TabIndex = 19;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "البريد الألكتروني";
            // 
            // inputedEmail
            // 
            this.inputedEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.inputedEmail.Location = new System.Drawing.Point(3, 23);
            this.inputedEmail.Name = "inputedEmail";
            this.inputedEmail.Size = new System.Drawing.Size(243, 27);
            this.inputedEmail.TabIndex = 2;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.inputedUserName);
            this.groupBox2.Location = new System.Drawing.Point(12, 33);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox2.Size = new System.Drawing.Size(249, 59);
            this.groupBox2.TabIndex = 21;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "أسم المستخدم";
            // 
            // inputedUserName
            // 
            this.inputedUserName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.inputedUserName.Location = new System.Drawing.Point(3, 23);
            this.inputedUserName.Name = "inputedUserName";
            this.inputedUserName.Size = new System.Drawing.Size(243, 27);
            this.inputedUserName.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.inputedFullName);
            this.groupBox1.Location = new System.Drawing.Point(267, 33);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox1.Size = new System.Drawing.Size(249, 59);
            this.groupBox1.TabIndex = 18;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "الاسم الكامل";
            // 
            // inputedFullName
            // 
            this.inputedFullName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.inputedFullName.Location = new System.Drawing.Point(3, 23);
            this.inputedFullName.Name = "inputedFullName";
            this.inputedFullName.Size = new System.Drawing.Size(243, 27);
            this.inputedFullName.TabIndex = 0;
            // 
            // editFacultyForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(528, 237);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.editFasultyBtn);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "editFacultyForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "editFacultyForm";
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button editFasultyBtn;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TextBox inputedPhoneNumber;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox inputedEmail;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox inputedUserName;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox inputedFullName;
    }
}