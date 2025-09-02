namespace StudentAttendanceSys.Forms.AdminForms.StudentManagement.EditStudentForm
{
    partial class editStudentForm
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
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.editStudentBtn = new System.Windows.Forms.Button();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.newStudentId = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.newStudentName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.newDepartmentComboBoxSelect = new System.Windows.Forms.ComboBox();
            this.groupBox5.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // editStudentBtn
            // 
            this.editStudentBtn.BackColor = System.Drawing.Color.SlateGray;
            this.editStudentBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.editStudentBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.editStudentBtn.ForeColor = System.Drawing.Color.White;
            this.editStudentBtn.Location = new System.Drawing.Point(12, 242);
            this.editStudentBtn.Margin = new System.Windows.Forms.Padding(4);
            this.editStudentBtn.Name = "editStudentBtn";
            this.editStudentBtn.Size = new System.Drawing.Size(249, 46);
            this.editStudentBtn.TabIndex = 9;
            this.editStudentBtn.Text = "Edit Student";
            this.editStudentBtn.UseVisualStyleBackColor = false;
            this.editStudentBtn.Click += new System.EventHandler(this.editStudentBtn_Click);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.newDepartmentComboBoxSelect);
            this.groupBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.Location = new System.Drawing.Point(12, 174);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox5.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox5.Size = new System.Drawing.Size(249, 59);
            this.groupBox5.TabIndex = 8;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "الاقسام";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.newStudentId);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(12, 106);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox3.Size = new System.Drawing.Size(249, 59);
            this.groupBox3.TabIndex = 7;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "الرقم الجامعي";
            // 
            // newStudentId
            // 
            this.newStudentId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.newStudentId.Location = new System.Drawing.Point(4, 24);
            this.newStudentId.Margin = new System.Windows.Forms.Padding(4);
            this.newStudentId.Name = "newStudentId";
            this.newStudentId.Size = new System.Drawing.Size(241, 27);
            this.newStudentId.TabIndex = 4;
            this.newStudentId.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.newStudentId_KeyPress);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.newStudentName);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 38);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox1.Size = new System.Drawing.Size(249, 59);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "الاسم";
            // 
            // newStudentName
            // 
            this.newStudentName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.newStudentName.Location = new System.Drawing.Point(4, 24);
            this.newStudentName.Margin = new System.Windows.Forms.Padding(4);
            this.newStudentName.Name = "newStudentName";
            this.newStudentName.Size = new System.Drawing.Size(241, 27);
            this.newStudentName.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.SlateGray;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(-6, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(285, 32);
            this.label2.TabIndex = 13;
            this.label2.Text = "تعديل طالب";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // newDepartmentComboBoxSelect
            // 
            this.newDepartmentComboBoxSelect.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.newDepartmentComboBoxSelect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.newDepartmentComboBoxSelect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.newDepartmentComboBoxSelect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.newDepartmentComboBoxSelect.FormattingEnabled = true;
            this.newDepartmentComboBoxSelect.Location = new System.Drawing.Point(4, 24);
            this.newDepartmentComboBoxSelect.Name = "newDepartmentComboBoxSelect";
            this.newDepartmentComboBoxSelect.Size = new System.Drawing.Size(241, 28);
            this.newDepartmentComboBoxSelect.TabIndex = 10;
            // 
            // editStudentForm
            // 
            this.AcceptButton = this.editStudentBtn;
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(272, 304);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.editStudentBtn);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "editStudentForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EditStudentForm";
            this.groupBox5.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Button editStudentBtn;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox newStudentId;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox newStudentName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox newDepartmentComboBoxSelect;
    }
}