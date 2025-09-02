using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StudentAttendanceSys.Forms.AdminForms.SubjectManagement.AddSubjectForm;
using StudentAttendanceSys.Forms.AdminForms.SubjectManagement.EditSubjectForm;
using StudentAttendanceSys.Models;
using StudentAttendanceSys.Services.Admin;
using StudentAttendanceSys.Utils;

//افكر اعدل البيانات التي تظهر للمستخدم بحيث تكون
//اسم القسم  | اسم الدكتور |  كود الماده  | اسم الماده
namespace StudentAttendanceSys.Forms.AdminForms.SubjectManagement.UCSubjectManagement
{
    public partial class UCSubjectManagement : UserControl
    {
        CoursesService courses = new CoursesService();
        DepartmentService department = new DepartmentService();

        private string currentSearchText = "";
        private int? currentDepartmentId = null;
        private List<Course> filteredCourses = new List<Course>();
        private List<Course> allcourses;
        private List<Department> alldepartment;


        public UCSubjectManagement()
        {
            InitializeComponent();
            ApplyStyle.DataGridViewStyle(SubjectDataGridView);
            LoadData();
        }

        public void LoadData()
        {
            allcourses = courses.getAllCourses();
            SubjectDataGridView.DataSource = allcourses;

            alldepartment = department.getAllDepartment();
            departmentComboBoxSelect.DataSource = alldepartment;
            departmentComboBoxSelect.DisplayMember = "DepartmentName";
            departmentComboBoxSelect.ValueMember = "DepartmentId";
            departmentComboBoxSelect.SelectedIndex = -1;
        }
        private void addNewSubjectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            addSubjectForm addSubjectForm = new addSubjectForm();
            addSubjectForm.ShowDialog();
            LoadData();
        }

        private void editCurrentSubjectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (SubjectDataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = SubjectDataGridView.SelectedRows[0];
                string subjectName = selectedRow.Cells["CourseName"].Value.ToString();
                string subjectCode = selectedRow.Cells["CourseCode"].Value.ToString();
                int doctorId = Convert.ToInt32(selectedRow.Cells["DoctorId"].Value);
                int courseId = Convert.ToInt32(selectedRow.Cells["CourseId"].Value);
                editSubjectForm editSubjectForm = new editSubjectForm(subjectName, subjectCode, doctorId, courseId);
                editSubjectForm.ShowDialog();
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

        private void deleteCurrentSubjectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (SubjectDataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = SubjectDataGridView.SelectedRows[0];
                string subjectName = selectedRow.Cells["CourseName"].Value.ToString();
                int subjectId = int.Parse(selectedRow.Cells["CourseId"].Value.ToString());
                DialogResult deleteResult = MessageBox.Show("\nهل انت متاكد من حذف مادة" + "\n" + subjectName,
                    "تنبيه",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2,
                    MessageBoxOptions.RightAlign
                    );

                if (deleteResult == DialogResult.Yes)
                {
                    bool deleteCourseSuccess = courses.DeleteCourse(subjectId);
                    if (deleteCourseSuccess)
                    {
                        MessageBox.Show("تم حذف مادة " + "\n" + subjectName, 
                        "تم",
                        MessageBoxButtons.OK
                        );
                    }
                    else
                    {
                        MessageBox.Show("حدثة مشكله ولم يتم حذف المادة",
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                        );
                    }
                }
            }
            else
            {
                MessageBox.Show("يجب تحديد الماده اولاً",
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                        );
            }

            LoadData();
        }

        private void SubjectSercheBox_TextChanged(object sender, EventArgs e)
        {
            currentSearchText = SubjectSercheBox.Text;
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
            SubjectSercheBox.Text = "";
            departmentComboBoxSelect.SelectedIndex = -1;

            // تحديث عرض البيانات لإظهار الكل
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            IEnumerable<Course> query = allcourses;

            // فلترة حسب الاسم (إذا النص غير فارغ)
            if (currentSearchText != null && currentSearchText.Trim() != "")
            {
                // تحويل نص البحث إلى أحرف صغيرة
                string lowerSearch = currentSearchText.ToLower();

                // تصفية الكورسات بناءً على ما إذا كان اسم الكورس يحتوي على نص البحث
                query = query.Where(c =>
                {
                    // تحويل اسم الكورس إلى أحرف صغيرة
                    string courseNameLower = c.CourseName.ToLower();

                    // التحقق هل الاسم يحتوي على نص البحث
                    bool containsSearch = courseNameLower.Contains(lowerSearch);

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

            filteredCourses = query.ToList();

            SubjectDataGridView.DataSource = null;
            SubjectDataGridView.DataSource = filteredCourses;
        }

        private void SubjectDataGridView_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            SubjectDataGridView.ClearSelection();
            SubjectDataGridView.Columns["DepartmentId"].Visible = false;
            SubjectDataGridView.Columns["DoctorId"].Visible = false;
            ApplyStyle.DataGridViewNamed(SubjectDataGridView);
        }
    }
}
