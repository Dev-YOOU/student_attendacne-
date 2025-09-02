namespace StudentAttendanceSys.Forms.AdminForms.StudentManagement.UCStudentManagement
{
    partial class UCStudentManagement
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
            this.components = new System.ComponentModel.Container();
            this.StudentDataGridView = new System.Windows.Forms.DataGridView();
            this.studentContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.addNewStudentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editCurrentStudentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteCurrentStudentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.StudentSercheBox = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.departmentComboBoxSelect = new System.Windows.Forms.ComboBox();
            this.clearFilterBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.StudentDataGridView)).BeginInit();
            this.studentContextMenuStrip.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // StudentDataGridView
            // 
            this.StudentDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.StudentDataGridView.ContextMenuStrip = this.studentContextMenuStrip;
            this.StudentDataGridView.Location = new System.Drawing.Point(0, 107);
            this.StudentDataGridView.Name = "StudentDataGridView";
            this.StudentDataGridView.RowHeadersWidth = 51;
            this.StudentDataGridView.RowTemplate.Height = 24;
            this.StudentDataGridView.Size = new System.Drawing.Size(792, 318);
            this.StudentDataGridView.TabIndex = 1;
            this.StudentDataGridView.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.StudentDataGridView_DataBindingComplete);
            // 
            // studentContextMenuStrip
            // 
            this.studentContextMenuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.studentContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addNewStudentToolStripMenuItem,
            this.editCurrentStudentToolStripMenuItem,
            this.deleteCurrentStudentToolStripMenuItem});
            this.studentContextMenuStrip.Name = "studentContextMenuStrip";
            this.studentContextMenuStrip.Size = new System.Drawing.Size(234, 82);
            // 
            // addNewStudentToolStripMenuItem
            // 
            this.addNewStudentToolStripMenuItem.Image = global::StudentAttendanceSys.Properties.Resources.add;
            this.addNewStudentToolStripMenuItem.Name = "addNewStudentToolStripMenuItem";
            this.addNewStudentToolStripMenuItem.Size = new System.Drawing.Size(233, 26);
            this.addNewStudentToolStripMenuItem.Text = "Add New Student";
            this.addNewStudentToolStripMenuItem.Click += new System.EventHandler(this.addNewStudentToolStripMenuItem_Click);
            // 
            // editCurrentStudentToolStripMenuItem
            // 
            this.editCurrentStudentToolStripMenuItem.Image = global::StudentAttendanceSys.Properties.Resources.edit;
            this.editCurrentStudentToolStripMenuItem.Name = "editCurrentStudentToolStripMenuItem";
            this.editCurrentStudentToolStripMenuItem.Size = new System.Drawing.Size(233, 26);
            this.editCurrentStudentToolStripMenuItem.Text = "Edit Current Student";
            this.editCurrentStudentToolStripMenuItem.Click += new System.EventHandler(this.editCurrentStudentToolStripMenuItem_Click);
            // 
            // deleteCurrentStudentToolStripMenuItem
            // 
            this.deleteCurrentStudentToolStripMenuItem.Image = global::StudentAttendanceSys.Properties.Resources.remove;
            this.deleteCurrentStudentToolStripMenuItem.Name = "deleteCurrentStudentToolStripMenuItem";
            this.deleteCurrentStudentToolStripMenuItem.Size = new System.Drawing.Size(233, 26);
            this.deleteCurrentStudentToolStripMenuItem.Text = "Delete Current Student";
            this.deleteCurrentStudentToolStripMenuItem.Click += new System.EventHandler(this.deleteCurrentStudentToolStripMenuItem_Click);
            // 
            // StudentSercheBox
            // 
            this.StudentSercheBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.StudentSercheBox.Location = new System.Drawing.Point(3, 23);
            this.StudentSercheBox.Name = "StudentSercheBox";
            this.StudentSercheBox.Size = new System.Drawing.Size(385, 27);
            this.StudentSercheBox.TabIndex = 3;
            this.StudentSercheBox.TextChanged += new System.EventHandler(this.StudentSercheBox_TextChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.StudentSercheBox);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(398, 42);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox1.Size = new System.Drawing.Size(391, 59);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "بحث بالاسم او الرقم التعريفي";
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.SlateGray;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(792, 32);
            this.label2.TabIndex = 11;
            this.label2.Text = "إدارة الـطـلاب";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.White;
            this.groupBox2.Controls.Add(this.departmentComboBoxSelect);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(125, 42);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox2.Size = new System.Drawing.Size(270, 59);
            this.groupBox2.TabIndex = 15;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "فلتره حسب القسم";
            // 
            // departmentComboBoxSelect
            // 
            this.departmentComboBoxSelect.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.departmentComboBoxSelect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.departmentComboBoxSelect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.departmentComboBoxSelect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.departmentComboBoxSelect.FormattingEnabled = true;
            this.departmentComboBoxSelect.Location = new System.Drawing.Point(3, 23);
            this.departmentComboBoxSelect.Name = "departmentComboBoxSelect";
            this.departmentComboBoxSelect.Size = new System.Drawing.Size(264, 28);
            this.departmentComboBoxSelect.TabIndex = 9;
            this.departmentComboBoxSelect.SelectedIndexChanged += new System.EventHandler(this.departmentComboBoxSelect_SelectedIndexChanged);
            // 
            // clearFilterBtn
            // 
            this.clearFilterBtn.BackColor = System.Drawing.Color.SlateGray;
            this.clearFilterBtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.clearFilterBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.clearFilterBtn.ForeColor = System.Drawing.Color.White;
            this.clearFilterBtn.Location = new System.Drawing.Point(4, 52);
            this.clearFilterBtn.Name = "clearFilterBtn";
            this.clearFilterBtn.Size = new System.Drawing.Size(118, 49);
            this.clearFilterBtn.TabIndex = 16;
            this.clearFilterBtn.Text = "ازالة الفلتر";
            this.clearFilterBtn.UseVisualStyleBackColor = false;
            this.clearFilterBtn.Click += new System.EventHandler(this.clearFilterBtn_Click);
            // 
            // UCStudentManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.clearFilterBtn);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.StudentDataGridView);
            this.Name = "UCStudentManagement";
            this.Size = new System.Drawing.Size(792, 425);
            ((System.ComponentModel.ISupportInitialize)(this.StudentDataGridView)).EndInit();
            this.studentContextMenuStrip.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView StudentDataGridView;
        private System.Windows.Forms.TextBox StudentSercheBox;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ContextMenuStrip studentContextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem addNewStudentToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editCurrentStudentToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteCurrentStudentToolStripMenuItem;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox departmentComboBoxSelect;
        private System.Windows.Forms.Button clearFilterBtn;
    }
}
