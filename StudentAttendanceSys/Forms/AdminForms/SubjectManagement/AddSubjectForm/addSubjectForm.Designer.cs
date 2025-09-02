namespace StudentAttendanceSys.Forms.AdminForms.SubjectManagement.AddSubjectForm
{
    partial class addSubjectForm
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
            this.addSubjectBtn = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.SubjectName = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.doctorsComboBoxSelect = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.SubjectCode = new System.Windows.Forms.TextBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.departmentsCheckedListBoxSelect = new System.Windows.Forms.CheckedListBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // addSubjectBtn
            // 
            this.addSubjectBtn.BackColor = System.Drawing.Color.SlateGray;
            this.addSubjectBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addSubjectBtn.ForeColor = System.Drawing.Color.White;
            this.addSubjectBtn.Location = new System.Drawing.Point(110, 249);
            this.addSubjectBtn.Name = "addSubjectBtn";
            this.addSubjectBtn.Size = new System.Drawing.Size(258, 42);
            this.addSubjectBtn.TabIndex = 9;
            this.addSubjectBtn.Text = "Add Student";
            this.addSubjectBtn.UseVisualStyleBackColor = false;
            this.addSubjectBtn.Click += new System.EventHandler(this.addSubjectBtn_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.SubjectName);
            this.groupBox1.Location = new System.Drawing.Point(222, 35);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox1.Size = new System.Drawing.Size(258, 54);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "أسم المادة";
            // 
            // SubjectName
            // 
            this.SubjectName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SubjectName.Location = new System.Drawing.Point(3, 23);
            this.SubjectName.Name = "SubjectName";
            this.SubjectName.Size = new System.Drawing.Size(252, 27);
            this.SubjectName.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.doctorsComboBoxSelect);
            this.groupBox2.Location = new System.Drawing.Point(247, 95);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox2.Size = new System.Drawing.Size(233, 148);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "اختر الدكتور";
            // 
            // doctorsComboBoxSelect
            // 
            this.doctorsComboBoxSelect.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.doctorsComboBoxSelect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.doctorsComboBoxSelect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.doctorsComboBoxSelect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.doctorsComboBoxSelect.FormattingEnabled = true;
            this.doctorsComboBoxSelect.Location = new System.Drawing.Point(3, 23);
            this.doctorsComboBoxSelect.Name = "doctorsComboBoxSelect";
            this.doctorsComboBoxSelect.Size = new System.Drawing.Size(227, 28);
            this.doctorsComboBoxSelect.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.SlateGray;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(-8, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(508, 32);
            this.label2.TabIndex = 14;
            this.label2.Text = "إضافة مادة";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.SubjectCode);
            this.groupBox3.Location = new System.Drawing.Point(12, 35);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox3.Size = new System.Drawing.Size(204, 54);
            this.groupBox3.TabIndex = 15;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "كود المادة";
            // 
            // SubjectCode
            // 
            this.SubjectCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SubjectCode.Location = new System.Drawing.Point(3, 23);
            this.SubjectCode.Name = "SubjectCode";
            this.SubjectCode.Size = new System.Drawing.Size(198, 27);
            this.SubjectCode.TabIndex = 0;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.departmentsCheckedListBoxSelect);
            this.groupBox4.Location = new System.Drawing.Point(12, 95);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox4.Size = new System.Drawing.Size(229, 148);
            this.groupBox4.TabIndex = 16;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "الاقسام";
            // 
            // departmentsCheckedListBoxSelect
            // 
            this.departmentsCheckedListBoxSelect.CheckOnClick = true;
            this.departmentsCheckedListBoxSelect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.departmentsCheckedListBoxSelect.FormattingEnabled = true;
            this.departmentsCheckedListBoxSelect.Location = new System.Drawing.Point(3, 23);
            this.departmentsCheckedListBoxSelect.Name = "departmentsCheckedListBoxSelect";
            this.departmentsCheckedListBoxSelect.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.departmentsCheckedListBoxSelect.Size = new System.Drawing.Size(223, 122);
            this.departmentsCheckedListBoxSelect.TabIndex = 1;
            // 
            // addSubjectForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(492, 303);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.addSubjectBtn);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "addSubjectForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "addSubjectForm";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button addSubjectBtn;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox SubjectName;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox doctorsComboBoxSelect;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox SubjectCode;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.CheckedListBox departmentsCheckedListBoxSelect;
    }
}