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
using StudentAttendanceSys.Forms.AdminForms.AdminDashboard;

//حاليا التعديل مكتمل ولاكن ينقصه بعض التحسينات

namespace StudentAttendanceSys.Forms.AdminForms.SubjectManagement.EditSubjectForm
{
    public partial class editSubjectForm : Form
    {
        CoursesService coursesService = new CoursesService();
        DepartmentService departmentService = new DepartmentService();
        UsersService usersService = new UsersService();
        //DepartmentService department = new DepartmentService();

        private List<Users> allUsers;
        private List<Department> alldepartments;
        private List<Department> departmentsByCourseId;
        private int currentCourseId;
        private string currentCourseName;

        public editSubjectForm(string subjectName, string subjectCode, int doctorId, int courseId)
        {
            InitializeComponent();

            currentCourseId = courseId;
            currentCourseName = subjectName;
            newSubjectName.Text = currentCourseName;
            newSubjectCode.Text = subjectCode;


            allUsers = usersService.getAllDoctors();
            doctorsComboBoxSelect.DataSource = allUsers;
            doctorsComboBoxSelect.DisplayMember = "UserFullName"; // ما يظهر للمستخدم
            doctorsComboBoxSelect.ValueMember = "UserId";     // القيمة الحقيقية المخفية
            doctorsComboBoxSelect.SelectedValue = doctorId;


            alldepartments = departmentService.getAllDepartment();
            departmentsCheckedListBoxSelect.DataSource = alldepartments;
            departmentsCheckedListBoxSelect.DisplayMember = "departmentName"; // ما يظهر للمستخدم
            departmentsCheckedListBoxSelect.ValueMember = "departmentId";     // القيمة الحقيقية المخفية


            departmentsByCourseId = departmentService.getAllDepartmentsByCourseId(courseId);
            for (int i = 0; i < alldepartments.Count; i++)
            {
                for (int j = 0; j < departmentsByCourseId.Count; j++)
                {
                    if (alldepartments[i].DepartmentId == departmentsByCourseId[j].DepartmentId)
                    {
                        departmentsCheckedListBoxSelect.SetItemChecked(i, true);
                    }
                }
            }

        }

        private void editSubjectBtn_Click(object sender, EventArgs e)
        {
            string newCourseName = newSubjectName.Text;
            string newCourseCode = newSubjectCode.Text;
            int newdoctorId = (int)doctorsComboBoxSelect.SelectedValue;

            List<int> selectedDepartmentIds = new List<int>();
            foreach (Department selected in departmentsCheckedListBoxSelect.CheckedItems)
            {
                Department dept = (Department)selected;
                selectedDepartmentIds.Add(dept.DepartmentId);
            }

            if (!String.IsNullOrEmpty(newCourseName.Trim()) && !String.IsNullOrEmpty(newCourseName.Trim()))
            {
                bool updateNameCodeAndDoctorSuccess = coursesService.UpdateCourse(currentCourseId, newCourseName, newCourseCode, newdoctorId);
                bool updateCourseDepartmentsSuccess = departmentService.UpdateCourseDepartments(currentCourseId, selectedDepartmentIds);
                if (updateNameCodeAndDoctorSuccess && updateCourseDepartmentsSuccess)
                    {
                        MessageBox.Show("تم تحديث بيانات الماده بنجاح",
                            "إعلام",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                            );
                        this.Close();

                }
                    else
                    {
                        MessageBox.Show("حدث خطأ في تعديل البيانات",
                            "خطأ",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                            );
                    }
            }
            else
            {
                MessageBox.Show("يجب ملئ حقل اسم الماده",
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                        );
            }
            



        }
    }
}
