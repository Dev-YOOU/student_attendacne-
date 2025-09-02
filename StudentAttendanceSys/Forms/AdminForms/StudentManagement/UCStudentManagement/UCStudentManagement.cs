using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StudentAttendanceSys.DataAccess;
using StudentAttendanceSys.Forms.AdminForms.StudentManagement.AddStudentForm;
using StudentAttendanceSys.Forms.AdminForms.StudentManagement.EditStudentForm;
using StudentAttendanceSys.Models;
using StudentAttendanceSys.Services.Admin;
using StudentAttendanceSys.Utils;


namespace StudentAttendanceSys.Forms.AdminForms.StudentManagement.UCStudentManagement
{
    public partial class UCStudentManagement : UserControl
    {
        DepartmentService department = new DepartmentService();
        StudentService student = new StudentService();

        private string currentSearchText = "";
        private int? currentDepartmentId = null;
        private List<Student> filteredStudents = new List<Student>();
        private List<Department> alldepartments;
        private List<Student> allStudents;
        public UCStudentManagement()
        {
            InitializeComponent();
            /*
             نحتاجها اذا كان التاريخ من بيانات الطالب
             لعمل فلتره عن طريق التاريخ حاليا بحذف الادوات لعدم حاجتها 
            studentdateTimePicker.Format = DateTimePickerFormat.Custom;
            studentdateTimePicker.CustomFormat = "yyyy";
            studentdateTimePicker.ShowUpDown = true;
            */
            ApplyStyle.DataGridViewStyle(StudentDataGridView);
            StudentDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            LoadData();
        }
        public void LoadData()
        {
            allStudents = student.getAllStudents();
            StudentDataGridView.DataSource = allStudents;

            alldepartments = department.getAllDepartment();
            departmentComboBoxSelect.DataSource = alldepartments;
            departmentComboBoxSelect.DisplayMember = "DepartmentName";
            departmentComboBoxSelect.ValueMember = "DepartmentId";
            departmentComboBoxSelect.SelectedIndex = -1;

        }
        private void addNewStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddStudentForm.addStudentForm addStudentForm = new addStudentForm(alldepartments);
            addStudentForm.ShowDialog();
            LoadData();
        }

        private void editCurrentStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (StudentDataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = StudentDataGridView.SelectedRows[0];
                string studentName = selectedRow.Cells["StudentName"].Value.ToString();
                int studentId = Convert.ToInt32(selectedRow.Cells["StudentId"].Value);
                int departmentId = Convert.ToInt32(selectedRow.Cells["DepartmentId"].Value);
                editStudentForm editStudentForm = new editStudentForm(alldepartments, studentName, studentId, departmentId);
                editStudentForm.ShowDialog();
                LoadData();
            }
            else
            {
                MessageBox.Show("يجب تحديد الماده اولاً",
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                        );
            }

        }

        private void deleteCurrentStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            if (StudentDataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = StudentDataGridView.SelectedRows[0];
                string StudentName = selectedRow.Cells["StudentName"].Value.ToString();
                int StudentId = int.Parse(selectedRow.Cells["StudentId"].Value.ToString());
                DialogResult deleteResult = MessageBox.Show("\nهل انت متاكد من حذف الطالب" + "\n" + StudentName + "\n" + "الذي رقمه الجامعي" + "\n" + StudentId,
                    "تنبيه",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2,
                    MessageBoxOptions.RightAlign
                    );
                
                if (deleteResult == DialogResult.Yes)
                {
                    bool deleteStudentSuccess = student.DeleteStudent(StudentId);
                    if (deleteStudentSuccess)
                    {
                        MessageBox.Show("تم حذف الطالب " + "\n" + StudentName,
                        "تم",
                        MessageBoxButtons.OK
                        );
                    }
                    else
                    {
                        MessageBox.Show("حدثة مشكله ولم يتم حذف الطالب",
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                        );
                    }
                }
            }
            else
            {
                MessageBox.Show("يجب تحديد الطالب اولاً",
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                        );
                
            }

            LoadData();
            
        }

        private void StudentSercheBox_TextChanged(object sender, EventArgs e)
        {
            currentSearchText = StudentSercheBox.Text;
            ApplyFilters();
        }

        private void departmentComboBoxSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (departmentComboBoxSelect.SelectedValue != null && int.TryParse(departmentComboBoxSelect.SelectedValue.ToString(), out int deptId))
            {
                currentDepartmentId = deptId;
            }
            else
            {
                currentDepartmentId = null;
            }
            ApplyFilters();
        }

        private void clearFilterBtn_Click(object sender, EventArgs e)
        {
            currentSearchText = "";
            currentDepartmentId = null;

            // مسح نص البحث وقسم الكومبوبوكس في الواجهة
            StudentSercheBox.Text = "";
            departmentComboBoxSelect.SelectedIndex = -1;

            // تحديث عرض البيانات لإظهار الكل
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            IEnumerable<Student> query = allStudents;

            // فلترة حسب الاسم (إذا النص غير فارغ)
            if (currentSearchText != null && currentSearchText.Trim() != "")
            {
                // تحويل نص البحث إلى أحرف صغيرة
                string lowerSearch = currentSearchText.ToLower();

                // تصفية الكورسات بناءً على ما إذا كان اسم الكورس يحتوي على نص البحث
                query = query.Where(c =>
                {
                    // تحويل اسم الكورس إلى أحرف صغيرة
                    string studentNameLower = c.StudentName.ToLower();

                    // التحقق هل الاسم يحتوي على نص البحث
                    bool containsSearch = studentNameLower.Contains(lowerSearch);

                    // إرجاع النتيجة
                    return containsSearch;
                });
            }

            // فلترة حسب القسم (إذا تم تحديد قسم)
            if (currentDepartmentId != null)
            {
                // الحصول على المعرف الفعلي للقسم
                int selectedDepartmentId = currentDepartmentId.Value;

                // تصفية الكورسات بناءً على رقم القسم
                query = query.Where(c =>
                {
                    // التحقق هل معرف القسم للكورس يساوي المعرف المحدد
                    bool isSameDepartment = c.DepartmentId == selectedDepartmentId;

                    // إرجاع النتيجة
                    return isSameDepartment;
                });
            }

            filteredStudents = query.ToList();

            StudentDataGridView.DataSource = null;
            StudentDataGridView.DataSource = filteredStudents;
        }

        private void StudentDataGridView_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            StudentDataGridView.ClearSelection();
            StudentDataGridView.Columns["DepartmentId"].Visible = false;
            ApplyStyle.DataGridViewNamed(StudentDataGridView);
        }

    }
}