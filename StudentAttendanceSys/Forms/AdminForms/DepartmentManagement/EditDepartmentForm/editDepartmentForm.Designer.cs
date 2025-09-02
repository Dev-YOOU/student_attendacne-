namespace StudentAttendanceSys.Forms.AdminForms.DepartmentManagement.EditDepartmentForm
{
    partial class editDepartmentForm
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
            this.editDepartmentBtn = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.newDepartmentName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // editDepartmentBtn
            // 
            this.editDepartmentBtn.BackColor = System.Drawing.Color.SlateGray;
            this.editDepartmentBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.editDepartmentBtn.ForeColor = System.Drawing.Color.White;
            this.editDepartmentBtn.Location = new System.Drawing.Point(12, 123);
            this.editDepartmentBtn.Name = "editDepartmentBtn";
            this.editDepartmentBtn.Size = new System.Drawing.Size(249, 46);
            this.editDepartmentBtn.TabIndex = 13;
            this.editDepartmentBtn.Text = "تعديل القسم";
            this.editDepartmentBtn.UseVisualStyleBackColor = false;
            this.editDepartmentBtn.Click += new System.EventHandler(this.editDepartmentBtn_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.newDepartmentName);
            this.groupBox1.Location = new System.Drawing.Point(12, 43);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox1.Size = new System.Drawing.Size(249, 59);
            this.groupBox1.TabIndex = 12;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "أسم القسم";
            // 
            // newDepartmentName
            // 
            this.newDepartmentName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.newDepartmentName.Location = new System.Drawing.Point(3, 23);
            this.newDepartmentName.Name = "newDepartmentName";
            this.newDepartmentName.Size = new System.Drawing.Size(243, 27);
            this.newDepartmentName.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.SlateGray;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(-9, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(291, 32);
            this.label2.TabIndex = 15;
            this.label2.Text = "تعديل قسم";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // editDepartmentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(273, 184);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.editDepartmentBtn);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "editDepartmentForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "editDepartmentForm";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button editDepartmentBtn;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox newDepartmentName;
        private System.Windows.Forms.Label label2;
    }
}