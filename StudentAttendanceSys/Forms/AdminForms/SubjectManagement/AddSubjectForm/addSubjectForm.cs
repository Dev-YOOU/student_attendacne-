using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StudentAttendanceSys.Services.Admin;
using StudentAttendanceSys.Models;

namespace StudentAttendanceSys.Forms.AdminForms.SubjectManagement.AddSubjectForm
{
    public partial class addSubjectForm : Form
    {
        CoursesService coursesService = new CoursesService();
        UsersService users = new UsersService();
        DepartmentService departmentService = new DepartmentService();

        private List<Department> allDepartments;
        private List<Users> allUsers;
        public addSubjectForm()
        {
            InitializeComponent();

            allUsers = users.getAllDoctors();
            doctorsComboBoxSelect.DataSource = allUsers;
            doctorsComboBoxSelect.DisplayMember = "UserFullName"; // ما يظهر للمستخدم
            doctorsComboBoxSelect.ValueMember = "UserId";     // القيمة الحقيقية المخفية


            allDepartments = departmentService.getAllDepartment();
            departmentsCheckedListBoxSelect.DataSource = allDepartments;
            departmentsCheckedListBoxSelect.DisplayMember = "DepartmentName"; // ما يظهر للمستخدم
            departmentsCheckedListBoxSelect.ValueMember = "DepartmentId";     // القيمة الحقيقية المخفية

        }

        private void addSubjectBtn_Click(object sender, EventArgs e)
        {
            string CourseName = SubjectName.Text;
            string CourseCode = SubjectCode.Text;
            int doctorId = (int)doctorsComboBoxSelect.SelectedValue;

            List<int> selectedDepartmentIds = new List<int>();
            foreach (Department selected in departmentsCheckedListBoxSelect.CheckedItems)
            {
                Department dept = (Department)selected;
                selectedDepartmentIds.Add(dept.DepartmentId);
            }

            if (!String.IsNullOrEmpty(CourseName.Trim()) && doctorsComboBoxSelect.SelectedIndex != -1 && !String.IsNullOrEmpty(CourseCode.Trim()))
            {
                int newCourseId = coursesService.AddCourse(CourseName, CourseCode, doctorId);
                if (newCourseId != -1)
                {
                    bool addCourseDepartmentsSuccess = departmentService.AddCourseDepartments(newCourseId, selectedDepartmentIds);
                    if (addCourseDepartmentsSuccess)
                    {
                        MessageBox.Show("تم إضافة الماده بنجاح",
                            "إعلام",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                            );
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("حدث مشكله في اضافة الماده او ربطها با قسم",
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                    );
                }
            }
            else
            {
                MessageBox.Show("يجب ملئ حقل اسم الماده و كود الماده و اختيار الدكتور",
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                        );
            }
        }
    }
}
