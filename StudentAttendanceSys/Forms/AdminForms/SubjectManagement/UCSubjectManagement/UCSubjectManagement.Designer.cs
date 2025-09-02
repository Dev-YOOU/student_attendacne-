namespace StudentAttendanceSys.Forms.AdminForms.SubjectManagement.UCSubjectManagement
{
    partial class UCSubjectManagement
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.subjectContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.addNewSubjectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editCurrentSubjectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteCurrentSubjectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.departmentComboBoxSelect = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.SubjectSercheBox = new System.Windows.Forms.TextBox();
            this.SubjectDataGridView = new System.Windows.Forms.DataGridView();
            this.clearFilterBtn = new System.Windows.Forms.Button();
            this.subjectContextMenuStrip.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SubjectDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // subjectContextMenuStrip
            // 
            this.subjectContextMenuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.subjectContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addNewSubjectToolStripMenuItem,
            this.editCurrentSubjectToolStripMenuItem,
            this.deleteCurrentSubjectToolStripMenuItem});
            this.subjectContextMenuStrip.Name = "studentContextMenuStrip";
            this.subjectContextMenuStrip.Size = new System.Drawing.Size(232, 82);
            // 
            // addNewSubjectToolStripMenuItem
            // 
            this.addNewSubjectToolStripMenuItem.Image = global::StudentAttendanceSys.Properties.Resources.plus;
            this.addNewSubjectToolStripMenuItem.Name = "addNewSubjectToolStripMenuItem";
            this.addNewSubjectToolStripMenuItem.Size = new System.Drawing.Size(231, 26);
            this.addNewSubjectToolStripMenuItem.Text = "Add New Subject";
            this.addNewSubjectToolStripMenuItem.Click += new System.EventHandler(this.addNewSubjectToolStripMenuItem_Click);
            // 
            // editCurrentSubjectToolStripMenuItem
            // 
            this.editCurrentSubjectToolStripMenuItem.Image = global::StudentAttendanceSys.Properties.Resources.edit;
            this.editCurrentSubjectToolStripMenuItem.Name = "editCurrentSubjectToolStripMenuItem";
            this.editCurrentSubjectToolStripMenuItem.Size = new System.Drawing.Size(231, 26);
            this.editCurrentSubjectToolStripMenuItem.Text = "Edit Current Subject";
            this.editCurrentSubjectToolStripMenuItem.Click += new System.EventHandler(this.editCurrentSubjectToolStripMenuItem_Click);
            // 
            // deleteCurrentSubjectToolStripMenuItem
            // 
            this.deleteCurrentSubjectToolStripMenuItem.Image = global::StudentAttendanceSys.Properties.Resources.remove;
            this.deleteCurrentSubjectToolStripMenuItem.Name = "deleteCurrentSubjectToolStripMenuItem";
            this.deleteCurrentSubjectToolStripMenuItem.Size = new System.Drawing.Size(231, 26);
            this.deleteCurrentSubjectToolStripMenuItem.Text = "Delete Current Subject";
            this.deleteCurrentSubjectToolStripMenuItem.Click += new System.EventHandler(this.deleteCurrentSubjectToolStripMenuItem_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.Controls.Add(this.departmentComboBoxSelect);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(125, 42);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox1.Size = new System.Drawing.Size(270, 59);
            this.groupBox1.TabIndex = 13;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "فلتره حسب القسم";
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
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.SlateGray;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(792, 32);
            this.label2.TabIndex = 10;
            this.label2.Text = "إدارة الــمــواد";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.SubjectSercheBox);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(398, 42);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox2.Size = new System.Drawing.Size(391, 59);
            this.groupBox2.TabIndex = 12;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "بحث بأسم المادة";
            // 
            // SubjectSercheBox
            // 
            this.SubjectSercheBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SubjectSercheBox.Location = new System.Drawing.Point(3, 23);
            this.SubjectSercheBox.Name = "SubjectSercheBox";
            this.SubjectSercheBox.Size = new System.Drawing.Size(385, 27);
            this.SubjectSercheBox.TabIndex = 3;
            this.SubjectSercheBox.TextChanged += new System.EventHandler(this.SubjectSercheBox_TextChanged);
            // 
            // SubjectDataGridView
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.SubjectDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.SubjectDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.SubjectDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.SubjectDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.SubjectDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.SubjectDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.SubjectDataGridView.ContextMenuStrip = this.subjectContextMenuStrip;
            this.SubjectDataGridView.EnableHeadersVisualStyles = false;
            this.SubjectDataGridView.Location = new System.Drawing.Point(0, 107);
            this.SubjectDataGridView.MultiSelect = false;
            this.SubjectDataGridView.Name = "SubjectDataGridView";
            this.SubjectDataGridView.RowHeadersWidth = 51;
            this.SubjectDataGridView.RowTemplate.Height = 24;
            this.SubjectDataGridView.Size = new System.Drawing.Size(792, 318);
            this.SubjectDataGridView.TabIndex = 11;
            this.SubjectDataGridView.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.SubjectDataGridView_DataBindingComplete);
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
            this.clearFilterBtn.TabIndex = 14;
            this.clearFilterBtn.Text = "ازالة الفلتر";
            this.clearFilterBtn.UseVisualStyleBackColor = false;
            this.clearFilterBtn.Click += new System.EventHandler(this.clearFilterBtn_Click);
            // 
            // UCSubjectManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.SubjectDataGridView);
            this.Controls.Add(this.clearFilterBtn);
            this.Name = "UCSubjectManagement";
            this.Size = new System.Drawing.Size(792, 425);
            this.subjectContextMenuStrip.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SubjectDataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ContextMenuStrip subjectContextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem addNewSubjectToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editCurrentSubjectToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteCurrentSubjectToolStripMenuItem;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox departmentComboBoxSelect;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox SubjectSercheBox;
        private System.Windows.Forms.DataGridView SubjectDataGridView;
        private System.Windows.Forms.Button clearFilterBtn;
    }
}
