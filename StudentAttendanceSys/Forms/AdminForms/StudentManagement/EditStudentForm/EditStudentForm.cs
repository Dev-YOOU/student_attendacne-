using StudentAttendanceSys.Models;
using StudentAttendanceSys.Services.Admin;
using StudentAttendanceSys.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentAttendanceSys.Forms.AdminForms.StudentManagement.EditStudentForm
{
    public partial class editStudentForm : Form
    {
        StudentService studentService = new StudentService();

        int currentStudentId;
        public editStudentForm(List<Department> alldepartments,string studentName, int studentId, int departmentId)
        {
            InitializeComponent();

            newStudentName.Text = studentName;
            newStudentId.Text = studentId.ToString();
            currentStudentId = studentId;

            newDepartmentComboBoxSelect.DataSource = alldepartments;
            newDepartmentComboBoxSelect.DisplayMember = "DepartmentName";
            newDepartmentComboBoxSelect.ValueMember = "DepartmentId";
            newDepartmentComboBoxSelect.SelectedValue = departmentId;
        }

        private void editStudentBtn_Click(object sender, EventArgs e)
        {
            if (newStudentName.Text != "" && newStudentId.Text != "" && newDepartmentComboBoxSelect.SelectedIndex != -1)
            {
                string name = newStudentName.Text;
                int id = int.Parse(newStudentId.Text);
                int departmentId = (int)newDepartmentComboBoxSelect.SelectedValue;

                bool addStudentSuccess = studentService.UpdateStudent(name, id, departmentId, currentStudentId);
                if (addStudentSuccess)
                {
                    MessageBox.Show("تم تعديل الطالب بنجاح",
                    "إعلام",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                    );
                    this.Close();
                }
                else
                {
                    MessageBox.Show("حدثت مشكله في تعديل الطالب",
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                    );
                }
            }
            else
            {
                MessageBox.Show("يجب ملئ جميع الحقول", "Erorr", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void newStudentId_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValidationService.AllowOnlyDigits(e);
        }
    }
}
