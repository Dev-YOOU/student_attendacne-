namespace StudentAttendanceSys.Forms.AdminForms.SubjectManagement.EditSubjectForm
{
    partial class editSubjectForm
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
            this.editSubjectBtn = new System.Windows.Forms.Button();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.doctorsComboBoxSelect = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.newSubjectName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.newSubjectCode = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.departmentsCheckedListBoxSelect = new System.Windows.Forms.CheckedListBox();
            this.groupBox5.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // editSubjectBtn
            // 
            this.editSubjectBtn.BackColor = System.Drawing.Color.SlateGray;
            this.editSubjectBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.editSubjectBtn.ForeColor = System.Drawing.Color.White;
            this.editSubjectBtn.Location = new System.Drawing.Point(110, 249);
            this.editSubjectBtn.Name = "editSubjectBtn";
            this.editSubjectBtn.Size = new System.Drawing.Size(258, 42);
            this.editSubjectBtn.TabIndex = 12;
            this.editSubjectBtn.Text = "Edit Subject";
            this.editSubjectBtn.UseVisualStyleBackColor = false;
            this.editSubjectBtn.Click += new System.EventHandler(this.editSubjectBtn_Click);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.doctorsComboBoxSelect);
            this.groupBox5.Location = new System.Drawing.Point(247, 95);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox5.Size = new System.Drawing.Size(233, 148);
            this.groupBox5.TabIndex = 11;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "اختر الدكتور";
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
            this.doctorsComboBoxSelect.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.newSubjectName);
            this.groupBox1.Location = new System.Drawing.Point(222, 35);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox1.Size = new System.Drawing.Size(258, 54);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "أسم المادة";
            // 
            // newSubjectName
            // 
            this.newSubjectName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.newSubjectName.Location = new System.Drawing.Point(3, 23);
            this.newSubjectName.Name = "newSubjectName";
            this.newSubjectName.Size = new System.Drawing.Size(252, 27);
            this.newSubjectName.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.SlateGray;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(-8, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(508, 32);
            this.label2.TabIndex = 13;
            this.label2.Text = "تعديل الماده";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.newSubjectCode);
            this.groupBox2.Location = new System.Drawing.Point(12, 35);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox2.Size = new System.Drawing.Size(204, 54);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "كود المادة";
            // 
            // newSubjectCode
            // 
            this.newSubjectCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.newSubjectCode.Location = new System.Drawing.Point(3, 23);
            this.newSubjectCode.Name = "newSubjectCode";
            this.newSubjectCode.Size = new System.Drawing.Size(198, 27);
            this.newSubjectCode.TabIndex = 0;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.departmentsCheckedListBoxSelect);
            this.groupBox3.Location = new System.Drawing.Point(12, 95);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox3.Size = new System.Drawing.Size(229, 148);
            this.groupBox3.TabIndex = 12;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "الاقسام";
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
            // editSubjectForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(492, 303);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.editSubjectBtn);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "editSubjectForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "editSubjectForm";
            this.groupBox5.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button editSubjectBtn;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox newSubjectName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox doctorsComboBoxSelect;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox newSubjectCode;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.CheckedListBox departmentsCheckedListBoxSelect;
    }
}