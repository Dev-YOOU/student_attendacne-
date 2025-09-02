namespace StudentAttendanceSys.Forms.AdminForms.FacultyManagement.UCFaclutyManagement
{
    partial class UCFacultyManagement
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
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.facultySercheBox = new System.Windows.Forms.TextBox();
            this.facultyDataGridView = new System.Windows.Forms.DataGridView();
            this.fasultyContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.addNewStudentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editCurrentStudentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteCurrentStudentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.facultyDataGridView)).BeginInit();
            this.fasultyContextMenuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.facultySercheBox);
            this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(3, 42);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox4.Size = new System.Drawing.Size(786, 59);
            this.groupBox4.TabIndex = 5;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "بحث بالاسم";
            // 
            // facultySercheBox
            // 
            this.facultySercheBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.facultySercheBox.Location = new System.Drawing.Point(3, 23);
            this.facultySercheBox.Name = "facultySercheBox";
            this.facultySercheBox.Size = new System.Drawing.Size(780, 27);
            this.facultySercheBox.TabIndex = 3;
            this.facultySercheBox.TextChanged += new System.EventHandler(this.facultySercheBox_TextChanged);
            // 
            // facultyDataGridView
            // 
            this.facultyDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.facultyDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.facultyDataGridView.ContextMenuStrip = this.fasultyContextMenuStrip;
            this.facultyDataGridView.Location = new System.Drawing.Point(0, 107);
            this.facultyDataGridView.Name = "facultyDataGridView";
            this.facultyDataGridView.RowHeadersWidth = 51;
            this.facultyDataGridView.RowTemplate.Height = 24;
            this.facultyDataGridView.Size = new System.Drawing.Size(792, 318);
            this.facultyDataGridView.TabIndex = 7;
            this.facultyDataGridView.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.facultyDataGridView_DataBindingComplete);
            // 
            // fasultyContextMenuStrip
            // 
            this.fasultyContextMenuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.fasultyContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addNewStudentToolStripMenuItem,
            this.editCurrentStudentToolStripMenuItem,
            this.deleteCurrentStudentToolStripMenuItem});
            this.fasultyContextMenuStrip.Name = "studentContextMenuStrip";
            this.fasultyContextMenuStrip.Size = new System.Drawing.Size(227, 82);
            // 
            // addNewStudentToolStripMenuItem
            // 
            this.addNewStudentToolStripMenuItem.Image = global::StudentAttendanceSys.Properties.Resources.add;
            this.addNewStudentToolStripMenuItem.Name = "addNewStudentToolStripMenuItem";
            this.addNewStudentToolStripMenuItem.Size = new System.Drawing.Size(226, 26);
            this.addNewStudentToolStripMenuItem.Text = "Add New Fasulty";
            this.addNewStudentToolStripMenuItem.Click += new System.EventHandler(this.addNewStudentToolStripMenuItem_Click);
            // 
            // editCurrentStudentToolStripMenuItem
            // 
            this.editCurrentStudentToolStripMenuItem.Image = global::StudentAttendanceSys.Properties.Resources.edit;
            this.editCurrentStudentToolStripMenuItem.Name = "editCurrentStudentToolStripMenuItem";
            this.editCurrentStudentToolStripMenuItem.Size = new System.Drawing.Size(226, 26);
            this.editCurrentStudentToolStripMenuItem.Text = "Edit Current Fasulty";
            this.editCurrentStudentToolStripMenuItem.Click += new System.EventHandler(this.editCurrentStudentToolStripMenuItem_Click);
            // 
            // deleteCurrentStudentToolStripMenuItem
            // 
            this.deleteCurrentStudentToolStripMenuItem.Image = global::StudentAttendanceSys.Properties.Resources.remove;
            this.deleteCurrentStudentToolStripMenuItem.Name = "deleteCurrentStudentToolStripMenuItem";
            this.deleteCurrentStudentToolStripMenuItem.Size = new System.Drawing.Size(226, 26);
            this.deleteCurrentStudentToolStripMenuItem.Text = "Delete Current Fasulty";
            this.deleteCurrentStudentToolStripMenuItem.Click += new System.EventHandler(this.deleteCurrentStudentToolStripMenuItem_Click);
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
            this.label2.Text = "إدارة هيئة التدريس";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // UCFacultyManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.label2);
            this.Controls.Add(this.facultyDataGridView);
            this.Controls.Add(this.groupBox4);
            this.Name = "UCFacultyManagement";
            this.Size = new System.Drawing.Size(792, 425);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.facultyDataGridView)).EndInit();
            this.fasultyContextMenuStrip.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox facultySercheBox;
        private System.Windows.Forms.DataGridView facultyDataGridView;
        private System.Windows.Forms.ContextMenuStrip fasultyContextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem addNewStudentToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editCurrentStudentToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteCurrentStudentToolStripMenuItem;
        private System.Windows.Forms.Label label2;
    }
}
