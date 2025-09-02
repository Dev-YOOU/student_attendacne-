namespace StudentAttendanceSys.Forms.AdminForms.FacultyManagement.AddFacultyForm
{
    partial class addFacultyForm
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
            this.addFasultyBtn = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.inputedEmail = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.inputedUserName = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.inputedFullName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.inputedPassword = new System.Windows.Forms.TextBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.inputedPhoneNumber = new System.Windows.Forms.TextBox();
            this.groupBox4.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.SuspendLayout();
            // 
            // addFasultyBtn
            // 
            this.addFasultyBtn.BackColor = System.Drawing.Color.SlateGray;
            this.addFasultyBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addFasultyBtn.ForeColor = System.Drawing.Color.White;
            this.addFasultyBtn.Location = new System.Drawing.Point(133, 241);
            this.addFasultyBtn.Name = "addFasultyBtn";
            this.addFasultyBtn.Size = new System.Drawing.Size(249, 46);
            this.addFasultyBtn.TabIndex = 9;
            this.addFasultyBtn.Text = "Add Fasulty";
            this.addFasultyBtn.UseVisualStyleBackColor = false;
            this.addFasultyBtn.Click += new System.EventHandler(this.addFasultyBtn_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.inputedEmail);
            this.groupBox4.Location = new System.Drawing.Point(12, 95);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox4.Size = new System.Drawing.Size(249, 59);
            this.groupBox4.TabIndex = 5;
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
            this.groupBox2.Location = new System.Drawing.Point(12, 30);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox2.Size = new System.Drawing.Size(249, 59);
            this.groupBox2.TabIndex = 6;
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
            this.groupBox1.Location = new System.Drawing.Point(267, 30);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox1.Size = new System.Drawing.Size(249, 59);
            this.groupBox1.TabIndex = 4;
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
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.SlateGray;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(-8, -5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(544, 32);
            this.label2.TabIndex = 13;
            this.label2.Text = "إضافة دكتور";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.inputedPassword);
            this.groupBox3.Location = new System.Drawing.Point(267, 95);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox3.Size = new System.Drawing.Size(249, 59);
            this.groupBox3.TabIndex = 7;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "كلمة المرور";
            // 
            // inputedPassword
            // 
            this.inputedPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.inputedPassword.Location = new System.Drawing.Point(3, 23);
            this.inputedPassword.Name = "inputedPassword";
            this.inputedPassword.Size = new System.Drawing.Size(243, 27);
            this.inputedPassword.TabIndex = 1;
            this.inputedPassword.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.basswordAndPhoneNumber_KeyPress);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.inputedPhoneNumber);
            this.groupBox5.Location = new System.Drawing.Point(133, 160);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox5.Size = new System.Drawing.Size(249, 59);
            this.groupBox5.TabIndex = 6;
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
            // addFacultyForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(528, 299);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.addFasultyBtn);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "addFacultyForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "addFacultyForm";
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button addFasultyBtn;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox inputedEmail;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox inputedUserName;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox inputedFullName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox inputedPassword;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TextBox inputedPhoneNumber;
    }
}