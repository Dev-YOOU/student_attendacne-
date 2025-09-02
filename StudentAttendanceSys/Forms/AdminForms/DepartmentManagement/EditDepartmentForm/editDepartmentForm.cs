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
using StudentAttendanceSys.Utils;

namespace StudentAttendanceSys.Forms.AdminForms.DepartmentManagement.EditDepartmentForm
{
    public partial class editDepartmentForm : Form
    {
        DepartmentService departmentService = new DepartmentService();
        int currentDepartmentId;
        public editDepartmentForm(int departmentId)
        {
            InitializeComponent();

            currentDepartmentId = departmentId;

        }

        private void editDepartmentBtn_Click(object sender, EventArgs e)
        {
            if (ValidationService.CheckIsEmpty(newDepartmentName.Text))
            {

                bool editDepartmentSuccessId = departmentService.editDepartment(currentDepartmentId , newDepartmentName.Text);
                if (editDepartmentSuccessId)
                {
                    MessageBox.Show("تم تعديل القسم بنجاح",
                    "إعلام",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                    );
                    this.Close();

                }
                else
                {
                    MessageBox.Show("حدثت مشكله في تعديل القسم",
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
    }
}
