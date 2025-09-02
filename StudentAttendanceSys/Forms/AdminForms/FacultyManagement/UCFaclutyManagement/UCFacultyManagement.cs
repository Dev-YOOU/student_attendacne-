using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StudentAttendanceSys.Forms.AdminForms.FacultyManagement.AddFacultyForm;
using StudentAttendanceSys.Forms.AdminForms.FacultyManagement.EditFacultyForm;
using StudentAttendanceSys.Models;
using StudentAttendanceSys.Services.Admin;
using StudentAttendanceSys.Utils;

namespace StudentAttendanceSys.Forms.AdminForms.FacultyManagement.UCFaclutyManagement
{
    public partial class UCFacultyManagement : UserControl
    {
        UsersService usersService = new UsersService();

        private string currentSearchText = "";
        private List<Users> filteredStudents = new List<Users>();
        private List<Users> allUsers;

        public UCFacultyManagement()
        {
            InitializeComponent();

            ApplyStyle.DataGridViewStyle(facultyDataGridView);
            LoadData();
        }

        public void LoadData()
        {
            allUsers = usersService.getAllDoctors();

            //صفر ID تقوم بعمل استبعاد للدكتور الوهمي الذي يملك ال 
            allUsers = allUsers.Where(u => u.UserId != 0).ToList();

            facultyDataGridView.DataSource = allUsers;
        }
        private void addNewStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            addFacultyForm addFacultyForm = new addFacultyForm();
            addFacultyForm.ShowDialog();
            LoadData();
        }

        private void editCurrentStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (facultyDataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = facultyDataGridView.SelectedRows[0];
                int UserId = Convert.ToInt32(selectedRow.Cells["UserId"].Value);
                string UserName = selectedRow.Cells["UserName"].Value.ToString();
                string UserFullName = selectedRow.Cells["UserFullName"].Value.ToString();
                string UserTelphone = selectedRow.Cells["UserTelphone"].Value.ToString();
                string UserEmail = selectedRow.Cells["UserEmail"].Value.ToString();
                editFacultyForm editStudentForm = new editFacultyForm(UserId, UserName, UserFullName, UserTelphone, UserEmail);
                editStudentForm.ShowDialog();
                LoadData();
            }
            else
            {
                MessageBox.Show("يجب تحديد الدكتور اولاً",
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                        );
            }
        }

        private void deleteCurrentStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (facultyDataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = facultyDataGridView.SelectedRows[0];
                string UserFullName = selectedRow.Cells["UserFullName"].Value.ToString();
                int UserId = int.Parse(selectedRow.Cells["UserId"].Value.ToString());
                DialogResult deleteResult = MessageBox.Show("\nهل انت متاكد من حذف الدكتور" + "\n" + UserFullName + "\n" + "الذي معرفه الجامعي" + "\n" + UserId,
                    "تنبيه",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2,
                    MessageBoxOptions.RightAlign
                    );

                if (deleteResult == DialogResult.Yes)
                {
                    bool deleteDoctorSuccess = usersService.DeleteDoctor(UserId);
                    if (deleteDoctorSuccess)
                    {
                        MessageBox.Show("تم حذف الدكتور " + "\n" + UserFullName,
                        "تم",
                        MessageBoxButtons.OK
                        );
                    }
                    else
                    {
                        MessageBox.Show("حدثة مشكله ولم يتم حذف الدكتور",
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                        );
                    }
                }
            }
            else
            {
                MessageBox.Show("يجب تحديد الدكتور اولاً",
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                        );

            }

            LoadData();
        }

        private void facultyDataGridView_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            facultyDataGridView.ClearSelection();
            facultyDataGridView.Columns["UserType"].Visible = false;
            ApplyStyle.DataGridViewNamed(facultyDataGridView);
        }
        private void facultySercheBox_TextChanged(object sender, EventArgs e)
        {
            currentSearchText = facultySercheBox.Text;
            ApplyFilters();
        }
       

        private void ApplyFilters()
        {
            IEnumerable<Users> query = allUsers;

            // فلترة حسب الاسم (إذا النص غير فارغ)
            if (currentSearchText != null && currentSearchText.Trim() != "")
            {
                // تحويل نص البحث إلى أحرف صغيرة
                string lowerSearch = currentSearchText.ToLower();

                // تصفية الكورسات بناءً على ما إذا كان اسم الكورس يحتوي على نص البحث
                query = query.Where(c =>
                {
                    // تحويل اسم الكورس إلى أحرف صغيرة
                    string usersNameLower = c.UserFullName.ToLower();

                    // التحقق هل الاسم يحتوي على نص البحث
                    bool containsSearch = usersNameLower.Contains(lowerSearch);

                    // إرجاع النتيجة
                    return containsSearch;
                });
            }

            filteredStudents = query.ToList();

            facultyDataGridView.DataSource = null;
            facultyDataGridView.DataSource = filteredStudents;
        }

    }
}
