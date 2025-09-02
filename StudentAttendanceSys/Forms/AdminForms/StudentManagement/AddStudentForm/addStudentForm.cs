using StudentAttendanceSys.Services.Admin;
using StudentAttendanceSys.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StudentAttendanceSys.Utils;

namespace StudentAttendanceSys.Forms.AdminForms.StudentManagement.AddStudentForm
{
    public partial class addStudentForm : Form
    {
        StudentService studentService = new StudentService();
        public addStudentForm(List<Department> alldepartments)
        {
            InitializeComponent();

            departmentComboBoxSelect.DataSource = alldepartments;
            departmentComboBoxSelect.DisplayMember = "DepartmentName";
            departmentComboBoxSelect.ValueMember = "DepartmentId";
            departmentComboBoxSelect.SelectedIndex = -1;

        }

        private void addStudentBtn_Click(object sender, EventArgs e)
        {
            if(studentName.Text != "" && studentId.Text != "" && departmentComboBoxSelect.SelectedIndex != -1)
            {
                string name = studentName.Text;
                int id = int.Parse(studentId.Text);
                int departmentId = (int)departmentComboBoxSelect.SelectedValue;

                bool addStudentSuccess = studentService.addStudent(name, id, departmentId);
                if (addStudentSuccess)
                {
                    MessageBox.Show("تم إضافة الطالب بنجاح",
                    "إعلام",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                    );
                    this.Close();
                }
                else
                {
                    MessageBox.Show("حدثت مشكله في اضافة الطالب",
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

        private void studentId_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValidationService.AllowOnlyDigits(e);
        }
    }
}
