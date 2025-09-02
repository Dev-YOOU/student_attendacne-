namespace StudentAttendanceSys.Forms.AdminForms.DepartmentManagement.UCDepartmentManagement
{
    partial class UCDepartmentManagement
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
            this.departmentSercheBox = new System.Windows.Forms.TextBox();
            this.departmentDataGridView = new System.Windows.Forms.DataGridView();
            this.departmentContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.addNewDepartmentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editCurrentDepartmentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteCurrentDepartmentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.departmentDataGridView)).BeginInit();
            this.departmentContextMenuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.departmentSercheBox);
            this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(3, 42);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox4.Size = new System.Drawing.Size(786, 59);
            this.groupBox4.TabIndex = 8;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "بحث بأسم القسم";
            // 
            // departmentSercheBox
            // 
            this.departmentSercheBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.departmentSercheBox.Location = new System.Drawing.Point(3, 23);
            this.departmentSercheBox.Name = "departmentSercheBox";
            this.departmentSercheBox.Size = new System.Drawing.Size(780, 27);
            this.departmentSercheBox.TabIndex = 3;
            this.departmentSercheBox.TextChanged += new System.EventHandler(this.departmentSercheBox_TextChanged);
            // 
            // departmentDataGridView
            // 
            this.departmentDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.departmentDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.departmentDataGridView.ContextMenuStrip = this.departmentContextMenuStrip;
            this.departmentDataGridView.Location = new System.Drawing.Point(0, 107);
            this.departmentDataGridView.Name = "departmentDataGridView";
            this.departmentDataGridView.RowHeadersWidth = 51;
            this.departmentDataGridView.RowTemplate.Height = 24;
            this.departmentDataGridView.Size = new System.Drawing.Size(792, 318);
            this.departmentDataGridView.TabIndex = 9;
            this.departmentDataGridView.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.departmentDataGridView_DataBindingComplete);
            // 
            // departmentContextMenuStrip
            // 
            this.departmentContextMenuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.departmentContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addNewDepartmentToolStripMenuItem,
            this.editCurrentDepartmentToolStripMenuItem,
            this.deleteCurrentDepartmentToolStripMenuItem});
            this.departmentContextMenuStrip.Name = "departmentContextMenuStrip";
            this.departmentContextMenuStrip.Size = new System.Drawing.Size(215, 110);
            // 
            // addNewDepartmentToolStripMenuItem
            // 
            this.addNewDepartmentToolStripMenuItem.Image = global::StudentAttendanceSys.Properties.Resources.add;
            this.addNewDepartmentToolStripMenuItem.Name = "addNewDepartmentToolStripMenuItem";
            this.addNewDepartmentToolStripMenuItem.Size = new System.Drawing.Size(214, 26);
            this.addNewDepartmentToolStripMenuItem.Text = "إضافة قسم جديد";
            this.addNewDepartmentToolStripMenuItem.Click += new System.EventHandler(this.addNewDepartmentToolStripMenuItem_Click);
            // 
            // editCurrentDepartmentToolStripMenuItem
            // 
            this.editCurrentDepartmentToolStripMenuItem.Image = global::StudentAttendanceSys.Properties.Resources.edit;
            this.editCurrentDepartmentToolStripMenuItem.Name = "editCurrentDepartmentToolStripMenuItem";
            this.editCurrentDepartmentToolStripMenuItem.Size = new System.Drawing.Size(214, 26);
            this.editCurrentDepartmentToolStripMenuItem.Text = "تعديل القسم المحدد";
            this.editCurrentDepartmentToolStripMenuItem.Click += new System.EventHandler(this.editCurrentDepartmentToolStripMenuItem_Click);
            // 
            // deleteCurrentDepartmentToolStripMenuItem
            // 
            this.deleteCurrentDepartmentToolStripMenuItem.Image = global::StudentAttendanceSys.Properties.Resources.remove;
            this.deleteCurrentDepartmentToolStripMenuItem.Name = "deleteCurrentDepartmentToolStripMenuItem";
            this.deleteCurrentDepartmentToolStripMenuItem.Size = new System.Drawing.Size(214, 26);
            this.deleteCurrentDepartmentToolStripMenuItem.Text = "حذف القسم المحدد";
            this.deleteCurrentDepartmentToolStripMenuItem.Click += new System.EventHandler(this.deleteCurrentDepartmentToolStripMenuItem_Click);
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
            this.label2.Text = "إدارة الأقـسـام";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // UCDepartmentManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.label2);
            this.Controls.Add(this.departmentDataGridView);
            this.Controls.Add(this.groupBox4);
            this.Name = "UCDepartmentManagement";
            this.Size = new System.Drawing.Size(792, 425);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.departmentDataGridView)).EndInit();
            this.departmentContextMenuStrip.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox departmentSercheBox;
        private System.Windows.Forms.DataGridView departmentDataGridView;
        private System.Windows.Forms.ContextMenuStrip departmentContextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem addNewDepartmentToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editCurrentDepartmentToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteCurrentDepartmentToolStripMenuItem;
        private System.Windows.Forms.Label label2;
    }
}
